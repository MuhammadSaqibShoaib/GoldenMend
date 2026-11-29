using System.Collections.Generic;
using GoldenMend.Core;
using GoldenMend.Data;
using GoldenMend.Meta;
using GoldenMend.Presentation;
using GoldenMend.Presentation.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GoldenMend.Flow
{
    public enum FlowState
    {
        Home,
        Museum,
        Playing,
        Paused,
        LevelComplete,
        WorkbenchFull,
    }

    /// <summary>
    /// The app's state machine: Home → Play → Level complete / Workbench full → next level or back home, with the
    /// museum, pause and settings around it. Owns no visuals; it tells screens what to show and services what changed.
    /// </summary>
    public sealed class GameFlow : MonoBehaviour
    {
        const string FirstLevelTip = "Tap a bright shard. It locks in when it touches the gold-framed piece.";
        const string FirstCrackedTip = "Cracked shards lock in only once two of their neighbours are placed.";

        BoardPresenter board;
        UiRoot ui;
        FeedbackService feedback;
        ProgressService progress;
        EconomyService economy;
        SettingsService settings;
        IRewardedAds ads;
        IInterstitialAds interstitials;
        LevelPlayAds levelPlay;
        AdConsent consent;
        InterstitialPacing pacing;
        string country = "";
        ConsentPopup consentPopup;
        DailyGift gift;
        DailyGiftPopup giftPopup;
        bool startupDone;
        bool giftPostponed;
        LevelAnalytics analytics;

        HomeScreen home;
        MuseumScreen museum;
        VesselDetails details;
        GameplayHud hud;
        PausePopup pause;
        SettingsPopup settingsPopup;
        WinSheet win;
        FailPopup fail;
        LevelBanner banner;
        HelpOffer offer;

        int current = -1;
        bool settingsFromPause;

        /// <summary>Continues per attempt: one rescue, then the player retries. Endless slots would erase the puzzle.</summary>
        const int MaxContinues = 1;

        public FlowState State { get; private set; }
        public int CurrentLevel => current;
        public BoardPresenter Board => board;
        public ProgressService Progress => progress;
        public EconomyService Economy => economy;

        public void Init(BoardPresenter board, UiRoot ui, FeedbackService feedback, ProgressService progress, EconomyService economy, SettingsService settings,
            IRewardedAds ads = null, IAnalyticsSink analytics = null, LevelPlayAds levelPlay = null, AdConsent consent = null, DailyGift gift = null)
        {
            this.gift = gift;
            this.levelPlay = levelPlay;
            this.ads = levelPlay != null ? levelPlay : ads ?? new NoRewardedAds();
            interstitials = levelPlay != null ? (IInterstitialAds)levelPlay : new NoInterstitialAds();
            this.consent = consent;
            pacing = new InterstitialPacing(Time.realtimeSinceStartup);
            if (levelPlay != null)
            {
                levelPlay.RewardedShown += () => pacing.RewardedShown(Time.realtimeSinceStartup);
                levelPlay.InterstitialShown += () => this.analytics.InterstitialShown(current);
            }
            this.analytics = new LevelAnalytics(analytics);
            this.board = board;
            this.ui = ui;
            this.feedback = feedback;
            this.progress = progress;
            this.economy = economy;
            this.settings = settings;

            home = new HomeScreen(ui) { Play = PlayFromHome, OpenGift = OpenGiftFromHome, OpenMuseum = ShowMuseum, OpenSettings = () => OpenSettings(false) };
            museum = new MuseumScreen(ui) { Back = ShowHome, PlayLevel = StartLevel, OpenDetails = ShowDetails };
            details = new VesselDetails(ui) { Close = () => details.Hide() };
            hud = new GameplayHud(ui) { Pause = Pause, Hint = OnHint, Pull = OfferPull };
            hud.SetPullPrice(EconomyService.PullCost);
            offer = new HelpOffer(ui) { Close = CloseOffer };
            pause = new PausePopup(ui) { Resume = Resume, Restart = () => StartLevel(current), Settings = () => OpenSettings(true), Home = ShowHome };
            settingsPopup = new SettingsPopup(ui)
            {
                Done = CloseSettings,
                SoundChanged = on => settings.Sound = on,
                HapticsChanged = on => settings.Haptics = on,
                MusicChanged = on => settings.Music = on,
                PersonalizedAdsChanged = SetPersonalizedAds,
            };
            win = new WinSheet(ui) { Next = NextAfterWin, Home = ShowHome };
            fail = new FailPopup(ui) { Continue = ContinueRun, ContinueWithAd = ContinueWithAd, Retry = () => StartLevel(current), Home = ShowHome };
            consentPopup = new ConsentPopup(ui) { Chosen = OnConsentChosen };
            giftPopup = new DailyGiftPopup(ui, System.Array.ConvertAll(DailyGift.Rewards, r => r.Coins), System.Array.ConvertAll(DailyGift.Rewards, r => r.Hints)) { Claim = () => ClaimGift(false), ClaimDouble = ClaimGiftWithAd, Close = PostponeGift };
            banner = new LevelBanner(ui);

            board.StatusShown += OnStatusShown;
            board.ShardTapped += _ =>
            {
                hud.HideTip();
                RefreshHelpers();
            };
            board.Idle += hud.NudgeHint;
            economy.HintsChanged += hud.SetHints;
            settings.Changed += ApplySettings;
            ApplySettings();
        }

        /// <summary>Levels are built on first use and cached by the catalog; nothing builds the whole list up front.</summary>
        static BuiltLevel Level(int index) => LevelCatalog.Build(index);

        public void ShowHome()
        {
            analytics.LevelLeft();
            Time.timeScale = 1f;
            board.Unload();
            HideAll();
            home.Bind(economy.Coins, Level(progress.NextLevel), progress.NextLevel, progress.CompletedCount, progress.LevelCount, progress.AllComplete);
            home.Show();
            State = FlowState.Home;
            RefreshGiftButton();
            OfferGift();
        }

        void PlayFromHome()
        {
            if (progress.AllComplete) ShowMuseum();
            else StartLevel(progress.NextLevel);
        }

        public void ShowMuseum()
        {
            HideAll();
            museum.Bind(LevelCatalog.Count, Level, progress.IsUnlocked, progress.IsCompleted, progress.StarsFor, progress.NextLevel);
            museum.Show();
            State = FlowState.Museum;
        }

        public void ShowDetails(int index)
        {
            if (!progress.IsUnlocked(index)) return;
            var r = progress.RecordFor(index);
            var record = r == null ? new VesselRecord(0, 0, -1, -1f, -1, -1f)
                : new VesselRecord(r.Clears, r.Stars, r.BestPeak, r.BestSeconds, r.CleanPeak, r.CleanSeconds);
            details.Bind(Level(index), record);
            details.Play = () => StartLevel(index);
            details.Show();
        }

        public void StartLevel(int index)
        {
            if (!progress.IsUnlocked(index)) return;
            Time.timeScale = 1f;
            current = index;
            HideAll();

            var level = Level(index);
            analytics.LevelStarted(index, level.Spec.Difficulty.ToString());
            board.Load(level);
            hud.Bind(index, level.Spec);
            RefreshHelpers();
            hud.Show();
            State = FlowState.Playing;

            if (index == 0 && !progress.IsCompleted(0))
            {
                hud.ShowTip(FirstLevelTip);
            }
            else if (IntroducesCracks(index) && !progress.IsCompleted(index))
            {
                hud.ShowTip(FirstCrackedTip);
            }
            else
            {
                banner.Show(VesselArt.DisplayName(level.Spec), BannerDetail(index, level.Spec), difficulty: level.Spec.Difficulty);
            }
        }

        /// <summary>The first level with cracked shards gets a one-line tip instead of the intro banner.</summary>
        static bool IntroducesCracks(int index) =>
            LevelCatalog.Spec(index).CrackedCount > 0 && (index == 0 || LevelCatalog.Spec(index - 1).CrackedCount == 0);

        static string BannerDetail(int index, LevelSpec spec)
        {
            string tier = spec.VeryHard ? "Very hard" : "Hard";
            if (spec.LockedBenchSlots > 0) return $"{tier}  ·  one bench slot opens after 3 repairs";
            string lead = $"Level {index + 1}  ·  {VesselArt.Byline(spec)}";
            return spec.Hard ? $"{lead}  ·  {tier.ToLowerInvariant()}" : lead;
        }

        static Difficulty NextDifficulty(int index) =>
            index + 1 < LevelCatalog.Count ? LevelCatalog.Spec(index + 1).Difficulty : Difficulty.Normal;

        void RefreshHelpers()
        {
            hud.SetHints(economy.Hints);
            hud.SetPullAvailable(board.CanPull);
        }

        // A hint comes from the stock; when it is empty the offer sells one (coins or an ad) and uses it at once.
        void OnHint()
        {
            if (State != FlowState.Playing || board.HintActive) return;
            if (economy.Hints > 0)
            {
                if (board.ShowHint() && economy.TryUseHint()) analytics.HintUsed(current);
                return;
            }

            offer.Bind("Need a hint?", "Shows the piece that fits right now,\neven if it is buried.", "Get hint", EconomyService.HintCost, economy.Coins, ads.IsReady);
            offer.Buy = () =>
            {
                if (!economy.TryBuyHint()) return;
                analytics.HintBought(EconomyService.HintCost);
                CloseOffer();
                if (board.ShowHint() && economy.TryUseHint()) analytics.HintUsed(current);
            };
            offer.WatchAd = () => ads.Show(watched =>
            {
                CloseOffer();
                if (!watched) return;
                economy.GrantHints(1);
                analytics.HintFromAd();
                if (board.ShowHint() && economy.TryUseHint()) analytics.HintUsed(current);
            });
            OpenOffer();
        }

        // The pull booster always asks first: it costs more than a hint and lifts a piece out for the player.
        void OfferPull()
        {
            if (State != FlowState.Playing || !board.CanPull) return;
            offer.Bind("Pull a piece", "Lifts a buried piece that fits\nstraight into the vessel.", "Pull it", EconomyService.PullCost, economy.Coins, ads.IsReady, ui.Theme.IconPull);
            offer.Buy = () =>
            {
                if (!economy.TrySpend(EconomyService.PullCost)) return;
                CloseOffer();
                if (!board.Pull()) economy.Grant(EconomyService.PullCost);
                else analytics.PullBought(current, EconomyService.PullCost);
                RefreshHelpers();
            };
            offer.WatchAd = () => ads.Show(watched =>
            {
                CloseOffer();
                if (watched && board.Pull()) analytics.PullFromAd(current);
                RefreshHelpers();
            });
            OpenOffer();
        }

        // Android's back button arrives as Escape.
        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Back();
        }

        /// <summary>The back button: closes the topmost popup, or steps out of the current screen. See <see cref="BackNavigation"/>.</summary>
        public void Back()
        {
            if (consentPopup.Visible) return; // the choice has to be made; nothing behind it to go back to
            if (giftPopup.Visible)
            {
                PostponeGift();
                return;
            }
            switch (BackNavigation.For(State, details.Visible, settingsPopup.Visible, offer.Visible))
            {
                case BackAction.CloseDetails: details.Hide(); break;
                case BackAction.CloseSettings: CloseSettings(); break;
                case BackAction.CloseOffer: CloseOffer(); break;
                case BackAction.Pause: Pause(); break;
                case BackAction.Resume: Resume(); break;
                case BackAction.GoHome: ShowHome(); break;
                case BackAction.LeaveApp: LeaveApp(); break;
            }
        }

        /// <summary>Sends the app to the background, the way Android's own home screens handle back.</summary>
        static void LeaveApp()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                activity.Call<bool>("moveTaskToBack", true);
            }
#endif
        }

        void OpenOffer()
        {
            board.AcceptPointerInput = false;
            offer.Show();
        }

        void CloseOffer()
        {
            offer.Hide();
            board.AcceptPointerInput = true;
        }

        void Pause()
        {
            if (State != FlowState.Playing) return;
            Time.timeScale = 0f;
            banner.Hide();
            pause.Show();
            State = FlowState.Paused;
        }

        void Resume()
        {
            pause.Hide();
            Time.timeScale = 1f;
            State = FlowState.Playing;
        }

        void OpenSettings(bool fromPause)
        {
            settingsFromPause = fromPause;
            if (fromPause) pause.Hide();
            settingsPopup.Bind(settings.Sound, settings.Music, settings.Haptics, consent == null || consent.Personalized(country));
            settingsPopup.Show();
        }

        void CloseSettings()
        {
            settingsPopup.Hide();
            if (settingsFromPause) pause.Show();
            else if (State == FlowState.Home) home.Bind(economy.Coins, Level(progress.NextLevel), progress.NextLevel, progress.CompletedCount, progress.LevelCount, progress.AllComplete);
        }

        void OnStatusShown(GameStatus status)
        {
            banner.Hide();
            if (status == GameStatus.Won)
            {
                var level = Level(current);
                int best = level.Solution.MinBenchPeak;
                var run = new RunStats(board.BenchPeak, board.PlaySeconds, board.HintsUsed, board.PullsUsed, board.ContinuesUsed, board.Moves);
                var result = progress.Complete(current, run, best, level.Spec.Hard);
                analytics.LevelWon(current, result.Stars, run.Seconds, result.Coins, board.HintsUsed, board.PullsUsed, board.ContinuesUsed);
                if (result.FirstClear && progress.AllComplete) analytics.AllRestored(progress.LevelCount);
                win.Bind(VesselArt.DisplayName(level.Spec), null, result.Stars, result.Coins, result.FirstClear, board.BenchPeak, best,
                    current + 1 < progress.LevelCount, RecordLine(run, result), level, current + 2, NextDifficulty(current));
                hud.Hide();
                win.Show();
                feedback.Coins();
                State = FlowState.LevelComplete;
            }
            else if (status == GameStatus.Failed)
            {
                analytics.BoardFull(current);
                fail.Bind(EconomyService.ContinueCost, economy.Coins, board.ContinuesUsed < MaxContinues, ads.IsReady);
                fail.Show();
                State = FlowState.WorkbenchFull;
            }
        }

        /// <summary>The win sheet's record line: this run's time against the player's best on this level.</summary>
        static string RecordLine(RunStats run, LevelResult result)
        {
            string line;
            if (result.NewRecord) line = $"New personal best!   {Clock(run.Seconds)}";
            else if (result.FirstClear) line = $"Time  {Clock(run.Seconds)}";
            else line = $"Time  {Clock(run.Seconds)}   ·   best  {Clock(result.BestSeconds)} (workbench {result.BestPeak})";
            if (result.CleanBonus > 0) line += $"   ·   no-help bonus +{result.CleanBonus}";
            return line;
        }

        static string Clock(float seconds) => VesselDetails.Clock(seconds);

        void ContinueRun()
        {
            if (board.ContinuesUsed >= MaxContinues || !economy.TrySpend(EconomyService.ContinueCost)) return;
            analytics.Continued(current, EconomyService.ContinueCost);
            fail.Hide();
            board.ContinueRun();
            State = FlowState.Playing;
        }

        void NextAfterWin()
        {
            // A between-levels ad, when the pacing allows one, plays before the next level loads.
            float now = Time.realtimeSinceStartup;
            if (current + 1 < progress.LevelCount && interstitials.IsReady && pacing.ShouldShow(current, now))
            {
                pacing.InterstitialShown(now);
                interstitials.Show(GoToNextLevel);
                return;
            }
            GoToNextLevel();
        }

        void GoToNextLevel()
        {
            if (current + 1 < progress.LevelCount) StartLevel(current + 1);
            else ShowMuseum();
        }

        // ---- Ads and consent ---------------------------------------------------------------------------------------

        /// <summary>
        /// Starts the ad SDK once the player's privacy choice is known: asks first where the law requires it,
        /// otherwise starts straight away. Call once, after the home screen is up.
        /// </summary>
        public void StartAds()
        {
            if (levelPlay == null || consent == null || !AdIds.Configured)
            {
                FinishStartup();
                return;
            }
            string qa = QaFlag();
            country = qa == "eu" ? "DE" : DeviceRegion.Country();
            if (qa == "interstitial") StartCoroutine(QaInterstitial());
            if (consent.NeedsPrompt(country))
            {
                consentPopup.Show();
                return;
            }
            levelPlay.Initialize(consent.Personalized(country));
            FinishStartup();
        }

        /// <summary>
        /// Device test switches, only in development builds: launch with
        ///   adb shell am start -n com.tenseigames.goldenmend/com.unity3d.player.UnityPlayerGameActivity -e gm_qa eu
        /// to act as a player in Germany (consent popup), or "-e gm_qa interstitial" to show one interstitial once loaded.
        /// </summary>
        static string QaFlag()
        {
#if DEVELOPMENT_BUILD && UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
                {
                    return intent.Call<string>("getStringExtra", "gm_qa") ?? "";
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Golden Mend QA: " + e.Message);
            }
#endif
            return "";
        }

        System.Collections.IEnumerator QaInterstitial()
        {
            float give = Time.realtimeSinceStartup + 60f;
            while (!interstitials.IsReady && Time.realtimeSinceStartup < give) yield return new WaitForSecondsRealtime(1f);
            Debug.Log($"Golden Mend QA: interstitial ready = {interstitials.IsReady}");
            interstitials.Show(() => Debug.Log("Golden Mend QA: interstitial closed, game resumed"));
        }

        /// <summary>Launch is over (any privacy question answered): from now on the home screen may offer the daily gift.</summary>
        void FinishStartup()
        {
            startupDone = true;
            if (State == FlowState.Home) OfferGift();
        }

        // ---- Daily gift ------------------------------------------------------------------------------------------

        static int Today => DailyGift.DayNumber(System.DateTime.Now);

        /// <summary>Opens the daily gift on the home screen when one is waiting, unless the player put it off this session.</summary>
        void OfferGift()
        {
            if (gift == null || !startupDone || giftPostponed || giftPopup.Visible || !gift.Available(Today)) return;
            giftPopup.Bind(gift.StreakDay(Today), ads.IsReady);
            giftPopup.Show();
        }

        /// <summary>The home screen's gift button: today's gift if it is waiting, otherwise the streak so far.</summary>
        void OpenGiftFromHome()
        {
            if (gift == null) return;
            int today = Today;
            bool available = gift.Available(today);
            giftPopup.Bind(gift.StreakDay(today), available && ads.IsReady, claimedToday: !available);
            giftPopup.Show();
        }

        void RefreshGiftButton()
        {
            if (gift == null) return;
            int today = Today;
            home.SetGift(gift.Available(today), gift.StreakDay(today));
        }

        void ClaimGift(bool doubled)
        {
            int today = Today;
            int day = gift.StreakDay(today);
            var reward = gift.Claim(today, doubled);
            giftPopup.Hide();
            if (reward == null) return;
            analytics.DailyGiftClaimed(day, reward.Value.Coins, reward.Value.Hints, doubled);
            feedback.Coins();
            RefreshGiftButton();
            if (State == FlowState.Home) home.Bind(economy.Coins, Level(progress.NextLevel), progress.NextLevel, progress.CompletedCount, progress.LevelCount, progress.AllComplete);
        }

        void ClaimGiftWithAd()
        {
            if (!ads.IsReady)
            {
                ClaimGift(false);
                return;
            }
            ads.Show(watched => ClaimGift(watched));
        }

        void PostponeGift()
        {
            giftPostponed = true;
            giftPopup.Hide();
        }

        void OnConsentChosen(bool personalized)
        {
            consentPopup.Hide();
            consent.Set(personalized);
            analytics.ConsentChosen(personalized);
            levelPlay.Initialize(personalized);
            FinishStartup();
        }

        void SetPersonalizedAds(bool personalized)
        {
            if (consent == null) return;
            consent.Set(personalized);
            analytics.ConsentChosen(personalized);
            levelPlay?.UpdateConsent(personalized);
        }

        void ContinueWithAd()
        {
            if (board.ContinuesUsed >= MaxContinues || !ads.IsReady) return;
            ads.Show(watched =>
            {
                if (!watched || State != FlowState.WorkbenchFull) return;
                analytics.ContinuedWithAd(current);
                fail.Hide();
                board.ContinueRun();
                State = FlowState.Playing;
            });
        }

        void ApplySettings()
        {
            feedback.Muted = !settings.Sound;
            feedback.HapticsOn = settings.Haptics;
            feedback.MusicOn = settings.Music;
            ui.SoundOn = settings.Sound;
        }

        void HideAll()
        {
            home.Hide(true);
            museum.Hide(true);
            details.Hide(true);
            hud.Hide(true);
            pause.Hide(true);
            settingsPopup.Hide(true);
            win.Hide(true);
            fail.Hide(true);
            offer.Hide(true);
            giftPopup.Hide(true);
            board.AcceptPointerInput = true;
            hud.HideTip();
            banner.Hide();
        }

        // Screen previews for the screenshot tool, which runs in edit mode without playing a level.

        public void PreviewPause()
        {
            banner.Hide();
            pause.Show();
            State = FlowState.Paused;
        }

        public void PreviewSettings()
        {
            banner.Hide();
            OpenSettings(false);
        }

        public void PreviewConsent() => consentPopup.Show();

        public void PreviewGift(int streakDay, bool adReady, bool claimedToday = false)
        {
            giftPopup.Bind(streakDay, adReady, claimedToday);
            giftPopup.Show();
        }

        /// <summary>The win screen for the first clear of the last level: the museum is complete.</summary>
        public void PreviewFinale()
        {
            current = LevelCatalog.Count - 1;
            var level = Level(current);
            win.Bind(VesselArt.DisplayName(level.Spec), null, 3, 120, true, level.Solution.MinBenchPeak, level.Solution.MinBenchPeak, false,
                "Time  3:05", level);
            banner.Hide();
            hud.Hide(true);
            win.Show();
        }

        public void PreviewWin(int stars, int coins)
        {
            var level = Level(current);
            win.Bind(VesselArt.DisplayName(level.Spec), null, stars, coins, true, level.Solution.MinBenchPeak, level.Solution.MinBenchPeak, true,
                $"New personal best!   0:42   ·   no-help bonus +{ProgressService.CleanBonusCoins}", level, current + 2, NextDifficulty(current));
            banner.Hide();
            hud.Hide(true);
            win.Show();
        }

        public void PreviewFail(bool continueUsed = false)
        {
            banner.Hide();
            fail.Bind(EconomyService.ContinueCost, economy.Coins, !continueUsed);
            fail.Show();
        }

        public void PreviewOffer()
        {
            banner.Hide();
            offer.Bind("Need a hint?", "Shows the piece that fits right now,\neven if it is buried.", "Get hint", EconomyService.HintCost, economy.Coins, true);
            offer.Show();
        }

        /// <summary>Shows any level on the board, locked or not, with no popups over it (screenshots).</summary>
        public void PreviewLevel(int index)
        {
            offer.Hide(true);
            current = index;
            HideAll();
            board.Load(Level(index));
            hud.Bind(index, Level(index).Spec);
            RefreshHelpers();
            hud.Show();
        }

        public void PreviewBanner()
        {
            var level = Level(current);
            banner.Show(VesselArt.DisplayName(level.Spec), BannerDetail(current, level.Spec), difficulty: level.Spec.Difficulty);
        }
    }
}
