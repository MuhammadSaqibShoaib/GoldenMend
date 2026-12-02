using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GoldenMend.EditorTools
{
    /// <summary>
    /// Player settings and the Android build.
    /// Golden Mend > Build Android APK, or in batch mode with
    /// -executeMethod GoldenMend.EditorTools.AndroidBuild.BuildApk
    /// </summary>
    public static class AndroidBuild
    {
        public const string Studio = "Tensei Games";
        public const string Product = "Golden Mend";
        public const string PackageId = "com.tenseigames.goldenmend";
        public const string ClassicPackageId = "com.tenseigames.goldenmend.classic";
        const string ClassicOutputPath = "Builds/Android/GoldenMend-Classic.apk";
        public const string IconPath = "Assets/_Game/Content/Icon/AppIcon.png";
        public const string StudioLogoPath = "Assets/_Game/Content/Branding/NavmeshStudio.png";
        const string OutputPath = "Builds/Android/GoldenMend.apk";

        [MenuItem("Golden Mend/Apply Player Settings")]
        public static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = Studio;
            PlayerSettings.productName = Product;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, PackageId);
            if (string.IsNullOrEmpty(PlayerSettings.bundleVersion) || PlayerSettings.bundleVersion == "1.0") PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = Math.Max(1, PlayerSettings.Android.bundleVersionCode);

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            ApplySplashScreen();

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon != null)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(IconPath);
                if (importer.textureType != TextureImporterType.Default || importer.mipmapEnabled)
                {
                    importer.textureType = TextureImporterType.Default;
                    importer.mipmapEnabled = false;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                }
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            }
            else
            {
                Debug.LogWarning($"Golden Mend: no app icon at {IconPath}; using the default icon.");
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The launch splash: the Navmesh Studio logo alone on white, fading in with a gentle zoom. Unity 6 lets any
        /// plan turn the "Made with Unity" logo off, so it is.
        /// </summary>
        static void ApplySplashScreen()
        {
            var importer = AssetImporter.GetAtPath(StudioLogoPath) as TextureImporter;
            // Unity sizes splash logos from the sprite's size in units; at 300 pixels per unit the full lockup, wordmark
            // included, fits a phone in portrait with room to spare.
            const float LogoPixelsPerUnit = 300f;
            if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.mipmapEnabled
                || !Mathf.Approximately(importer.spritePixelsPerUnit, LogoPixelsPerUnit)))
            {
                importer.spritePixelsPerUnit = LogoPixelsPerUnit;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(StudioLogoPath);

            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.drawMode = PlayerSettings.SplashScreen.DrawMode.AllSequential;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Dolly;
            PlayerSettings.SplashScreen.backgroundColor = Color.white;
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.logos = logo != null
                ? new[] { PlayerSettings.SplashScreenLogo.Create(2f, logo) }
                : new PlayerSettings.SplashScreenLogo[0];
            if (logo == null) Debug.LogWarning($"Golden Mend: no studio logo at {StudioLogoPath}; the splash is blank.");
        }

        /// <summary>
        /// The Classic build: generated glazes instead of paintings, installed as a separate app
        /// ("Golden Mend Classic") so both can sit on one phone. Restores the main settings and scene afterwards.
        /// </summary>
        [MenuItem("Golden Mend/Build Android APK (Classic glaze)")]
        public static void BuildClassicApk()
        {
            try
            {
                GameSceneBuilder.Build(withPaintings: false);
                ApplyPlayerSettings();
                PlayerSettings.productName = Product + " Classic";
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ClassicPackageId);
                Build(ClassicOutputPath);
            }
            finally
            {
                GameSceneBuilder.Build(withPaintings: true);
                ApplyPlayerSettings();
            }
        }

        /// <summary>A development build for device testing: enables the gm_qa test switches (see GameFlow.QaFlag).</summary>
        public static void BuildDevApk()
        {
            developmentBuild = true;
            try { BuildApk(); }
            finally { developmentBuild = false; }
        }

        static bool developmentBuild;

        [MenuItem("Golden Mend/Build Android APK")]
        public static void BuildApk()
        {
            GameSceneBuilder.Build(withPaintings: true);
            ApplyPlayerSettings();
            AnalyticsSetup.Prepare();
            Build(OutputPath);
        }

        const string ReleasePath = "Builds/Android/GoldenMend.aab";

        /// <summary>Google Play's target API requirement for new apps and updates (Android 16).</summary>
        const int PlayTargetApi = 36;

        /// <summary>
        /// The Google Play release: an Android App Bundle signed with your upload key, a new version code, public native
        /// symbols for Play Console crash reports, and checks that no test switch is left on. The key never enters the
        /// project: it is read from environment variables and cleared from the player settings after the build.
        ///   GM_KEYSTORE        path to the upload keystore (.jks), kept outside the repository
        ///   GM_KEYSTORE_PASS   keystore password
        ///   GM_KEY_ALIAS       key alias (default "upload")
        ///   GM_KEY_PASS        key password (default: the keystore password)
        /// </summary>
        [MenuItem("Golden Mend/Build Release AAB (Google Play)")]
        public static void BuildReleaseAab()
        {
            string keystore = Environment.GetEnvironmentVariable("GM_KEYSTORE");
            string storePass = Environment.GetEnvironmentVariable("GM_KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("GM_KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("GM_KEY_PASS");
            if (string.IsNullOrEmpty(alias)) alias = "upload";
            if (string.IsNullOrEmpty(keyPass)) keyPass = storePass;

            if (string.IsNullOrEmpty(keystore) || !File.Exists(keystore) || string.IsNullOrEmpty(storePass))
            {
                Fail("Golden Mend: release build needs GM_KEYSTORE (an existing .jks file) and GM_KEYSTORE_PASS.");
                return;
            }
            if (Flow.AdIds.TestSuite)
            {
                Fail("Golden Mend: AdIds.TestSuite is on. Turn it off before a release build.");
                return;
            }

            GameSceneBuilder.Build(withPaintings: true);
            ApplyPlayerSettings();
            AnalyticsSetup.Prepare();
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)PlayTargetApi;
            PlayerSettings.Android.bundleVersionCode += 1;
            AssetDatabase.SaveAssets();

            try
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystore;
                PlayerSettings.Android.keystorePass = storePass;
                PlayerSettings.Android.keyaliasName = alias;
                PlayerSettings.Android.keyaliasPass = keyPass;
                EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Public;
                Debug.Log($"Golden Mend: release {PlayerSettings.bundleVersion} (version code {PlayerSettings.Android.bundleVersionCode}), target API {PlayTargetApi}");
                Build(ReleasePath, appBundle: true);
            }
            finally
            {
                PlayerSettings.Android.useCustomKeystore = false;
                PlayerSettings.Android.keystoreName = "";
                PlayerSettings.Android.keystorePass = "";
                PlayerSettings.Android.keyaliasName = "";
                PlayerSettings.Android.keyaliasPass = "";
                EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Disabled;
                AssetDatabase.SaveAssets();
            }
        }

        static void Fail(string message)
        {
            Debug.LogError(message);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }

        static void Build(string outputPath, bool appBundle = false)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = appBundle;
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            var options = new BuildPlayerOptions
            {
                scenes = new[] { GameSceneBuilder.ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = developmentBuild ? BuildOptions.Development : BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"Golden Mend: Android build {summary.result}, {summary.totalErrors} errors, at {outputPath}");
            if (Application.isBatchMode && summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
