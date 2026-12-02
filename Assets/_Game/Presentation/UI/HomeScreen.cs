using System;
using GoldenMend.Data;
using UnityEngine;
using UnityEngine.UI;

namespace GoldenMend.Presentation.UI
{
    /// <summary>
    /// Main menu. Top: coins, the daily gift (with the streak day, and a badge when a gift is waiting) and settings. Middle: the title, the next vessel's name and the vessel itself, floating on the sky,
    /// kept alive by <see cref="ShowcaseMotion"/>. Bottom (thumb zone): the level button and the museum. No
    /// progress count: players shouldn't see how many vessels are left.
    /// </summary>
    public sealed class HomeScreen : UiView
    {
        public Action Play;
        public Action OpenMuseum;
        public Action OpenSettings;
        public Action OpenGift;

        readonly Text coins;
        readonly Text levelChip;
        readonly RectTransform showcase;
        readonly LevelButton levelButton;
        RectTransform preview;
        readonly ShowcaseMotion motion;
        readonly RectTransform giftButton;
        readonly GameObject giftBadge;
        readonly Text giftDay;
        readonly GiftWiggle giftWiggle;

        public HomeScreen(UiRoot ui) : base(ui, "Home", popup: false)
        {
            coins = B.CoinPill("Coins", Root, T.Chip, "0", T.Text, 50, Anchor.TopLeft, new Vector2(40f, -52f), new Vector2(312f, 104f));
            B.IconButton("Settings", Root, T.IconSettings, ButtonStyle.Secondary, Anchor.TopRight, new Vector2(-36f, -44f), 124f, () => OpenSettings?.Invoke());

            giftButton = MakeGiftButton(out giftBadge, out giftDay);
            giftWiggle = giftButton.gameObject.AddComponent<GiftWiggle>();

            var title = B.Text("Title", Root, "Golden Mend", T.DisplayFont, 128, T.Title, TextAnchor.MiddleCenter, Anchor.Top, new Vector2(0f, -196f), new Vector2(1060f, 170f));
            UiBuilder.Lip(title, T.TitleLip, 8f);
            levelChip = B.Pill("Level", Root, T.Chip, null, Color.clear, "", T.Text, 36, Anchor.Top, new Vector2(0f, -380f), new Vector2(520f, 84f));

            // No panel behind the vessel: it floats on the sky, with the backdrop's clouds and bubbles drifting behind.
            showcase = B.Node("Showcase", Root, Anchor.Top, new Vector2(0f, -512f), new Vector2(920f, 860f));

            // The level button replaces a generic Play: its number and tone say what is next and how hard it is.
            levelButton = new LevelButton(B, Root, Anchor.Bottom, new Vector2(0f, 214f), new Vector2(640f, 196f), () => Play?.Invoke());

            B.Button("Museum", Root, "Museum", ButtonStyle.Secondary, Anchor.Bottom, new Vector2(0f, 56f), new Vector2(480f, 132f), () => OpenMuseum?.Invoke(), T.IconMuseum);

            motion = ShowcaseMotion.Attach(showcase, levelButton.Rect);
        }

        public void Bind(int coinCount, BuiltLevel next, int nextIndex, int completed, int total, bool allComplete)
        {
            coins.text = coinCount.ToString();

            if (preview != null) Release(preview.gameObject);
            preview = VesselPreview.Build(B, showcase, next, allComplete ? VesselLook.Restored : VesselLook.Teaser, Anchor.Center, Vector2.zero, new Vector2(720f, 700f));
            motion.Track(preview);

            // Once every vessel is restored the main button opens the museum (replay any level from there) until new
            // levels ship; the player's progress then simply continues at the first new one.
            levelChip.text = allComplete ? "ALL RESTORED  ·  NEW VESSELS SOON" : VesselArt.DisplayName(next.Spec).ToUpperInvariant();
            if (allComplete) levelButton.BindText("Museum");
            else levelButton.Bind(nextIndex + 1, next.Spec.Difficulty);
        }

        /// <param name="available">A gift is waiting today: the badge shows and the button wiggles now and then.</param>
        /// <param name="streakDay">The streak day to show under the button (today's gift, or the one already claimed).</param>
        public void SetGift(bool available, int streakDay)
        {
            giftBadge.SetActive(available);
            giftWiggle.enabled = available;
            if (!available) giftButton.localRotation = Quaternion.identity;
            giftDay.text = streakDay > 0 ? $"Day {streakDay}" : "Gift";
        }

        /// <summary>A pink glass button with a drawn gift box (no gift icon in the art packs), a streak-day tag and a red badge.</summary>
        RectTransform MakeGiftButton(out GameObject badge, out Text dayLabel)
        {
            const float size = 124f;
            var rect = B.Node("Daily Gift", Root, Anchor.TopRight, new Vector2(-184f, -44f), new Vector2(size, size));
            var surface = B.GlassSurface(rect, T.Accent, 0.75f);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = surface;
            button.onClick.AddListener(() =>
            {
                B.PlayClick();
                OpenGift?.Invoke();
            });

            var box = B.Node("Gift", rect, Anchor.Center, new Vector2(0f, -4f), new Vector2(70f, 70f));
            var shade = UiBuilder.Darken(T.Accent, 0.35f);
            Part(box, UiSkin.Round, Color.white, new Vector2(0f, -12f), new Vector2(56f, 40f), shade);
            Part(box, UiSkin.Round, Color.white, new Vector2(0f, 13f), new Vector2(68f, 18f), shade);
            Part(box, UiSkin.Pill, T.Gold, new Vector2(0f, -4f), new Vector2(12f, 62f), null);
            Part(box, T.Circle, T.Gold, new Vector2(-11f, 29f), new Vector2(22f, 18f), null);
            Part(box, T.Circle, T.Gold, new Vector2(11f, 29f), new Vector2(22f, 18f), null);

            badge = B.Image("Badge", rect, T.Circle, T.Danger, Anchor.TopRight, new Vector2(8f, 8f), new Vector2(36f, 36f)).gameObject;
            B.Image("Dot", badge.transform, T.Circle, Color.white, Anchor.Center, Vector2.zero, new Vector2(12f, 12f));

            // The streak tag sits on the button's bottom edge, so it reads as part of the button and stays clear of the title.
            var tag = B.Pill("Streak", Root, T.Paper, null, Color.clear, "Day 1", T.Title, 26, Anchor.TopRight, new Vector2(-196f, -148f), new Vector2(100f, 40f));
            dayLabel = tag;
            return rect;
        }

        void Part(RectTransform parent, Sprite sprite, Color color, Vector2 position, Vector2 size, Color? lip)
        {
            var image = B.Image("Part", parent, sprite, color, Anchor.Center, position, size, sliced: sprite == UiSkin.Round || sprite == UiSkin.Pill);
            if (sprite == UiSkin.Round) image.pixelsPerUnitMultiplier = 4f;
            if (sprite == UiSkin.Pill) image.pixelsPerUnitMultiplier = 64f / Mathf.Min(size.x, size.y);
            if (lip.HasValue) UiBuilder.Lip(image, lip.Value, 2f);
        }

        protected override void OnShow() => motion.Restart();

        static void Release(GameObject go)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }
    }

    /// <summary>A short wiggle every few seconds, so a waiting gift catches the eye without nagging. Unscaled time.</summary>
    public sealed class GiftWiggle : MonoBehaviour
    {
        const float Every = 3.2f;
        const float Length = 0.6f;

        void Update()
        {
            float t = Time.unscaledTime % Every;
            float angle = t < Length ? Mathf.Sin(t / Length * Mathf.PI * 4f) * 9f * (1f - t / Length) : 0f;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
