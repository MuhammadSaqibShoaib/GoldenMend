using System;
using UnityEngine;
using UnityEngine.UI;

namespace GoldenMend.Presentation.UI
{
    /// <summary>
    /// The daily gift: the seven-day streak as a row of cards (claimed days ticked, today's gift lifted in gold, later
    /// days waiting), a Claim button and, when a rewarded ad is ready, a double-up with an ad. Closing keeps today's
    /// gift for later.
    /// </summary>
    public sealed class DailyGiftPopup : UiView
    {
        public Action Claim;
        public Action ClaimDouble;
        public Action Close;

        // Layout, top edges measured down from the top of the popup (its inner panel starts at 148 and is 864 wide).
        const float CardWidth = 100f;
        const float CardHeight = 156f;
        const float CardGap = 12f;
        const float SubtitleTop = -180f;
        const float RowTop = -300f;
        const float ClaimTop = -492f;
        const float DoubleTop = -666f;
        const float HeightWithAd = 860f;
        const float HeightWithoutAd = 712f;

        readonly RectTransform card;
        readonly Text subtitle;
        readonly Day[] days;
        readonly Button doubleButton;
        readonly Button claimButton;
        readonly Text claimLabel;

        sealed class Day
        {
            public RectTransform Root;
            public Image Highlight;
            public Image Glow;
            public Text Label;
            public Text Amount;
            public RectTransform Coin;
            public Image Hint;
            public Image Tick;
            public CanvasGroup Group;
        }

        /// <param name="coins">Coins for each streak day; <paramref name="hints"/> the hints, same length.</param>
        public DailyGiftPopup(UiRoot ui, int[] coins, int[] hints) : base(ui, "Daily Gift", popup: true)
        {
            days = new Day[coins.Length];
            card = B.Popup(Root, new Vector2(920f, HeightWithAd), Vector2.zero, () => Close?.Invoke(), out var title);
            title.text = "Daily gift";

            subtitle = B.Text("Subtitle", card, "", T.TitleFont, 38, T.Text, TextAnchor.MiddleCenter, Anchor.Top, new Vector2(0f, SubtitleTop), new Vector2(820f, 96f));

            float rowWidth = days.Length * CardWidth + (days.Length - 1) * CardGap;
            for (int i = 0; i < days.Length; i++)
            {
                float x = -rowWidth / 2f + CardWidth / 2f + i * (CardWidth + CardGap);
                days[i] = MakeDay(i, new Vector2(x, RowTop), coins[i], hints[i]);
            }

            claimButton = B.Button("Claim", card, "Claim", ButtonStyle.Confirm, Anchor.Top, new Vector2(0f, ClaimTop), new Vector2(640f, 150f), () => Claim?.Invoke());
            claimLabel = claimButton.GetComponentInChildren<Text>();
            claimLabel.resizeTextForBestFit = true;
            claimLabel.resizeTextMinSize = 30;
            claimLabel.resizeTextMaxSize = claimLabel.fontSize;
            doubleButton = B.Button("Double", card, "x2 with an ad", ButtonStyle.Secondary, Anchor.Top, new Vector2(0f, DoubleTop), new Vector2(640f, 120f), () => ClaimDouble?.Invoke(), T.IconPlay);
        }

        Day MakeDay(int index, Vector2 position, int rewardCoins, int rewardHints)
        {
            var day = new Day();
            // Today's card is marked by a soft gold glow behind it and a gold rim, never by resizing it, so the row stays even.
            day.Glow = B.Image("Glow", card, UiSkin.Glow, UiBuilder.WithAlpha(T.Gold, 0.55f), Anchor.Top, position + new Vector2(0f, 30f), new Vector2(CardWidth + 60f, CardHeight + 60f));
            day.Root = B.Card($"Day {index + 1}", card, Anchor.Top, position, new Vector2(CardWidth, CardHeight), glass: true, radius: 0.5f);
            day.Group = day.Root.gameObject.AddComponent<CanvasGroup>();
            day.Highlight = B.Image("Today", day.Root, UiSkin.GlassRim, T.Gold, Anchor.Fill, Vector2.zero, new Vector2(-6f, -6f), sliced: true);
            day.Highlight.pixelsPerUnitMultiplier = 1.8f;
            day.Label = B.Text("Label", day.Root, $"Day {index + 1}", T.BodyFont, 24, T.Muted, TextAnchor.MiddleCenter, Anchor.Top, new Vector2(0f, -12f), new Vector2(CardWidth, 30f));

            // Icons share one 52-unit box in the middle of the card; the day-7 coin and hint stack diagonally inside it.
            bool both = rewardCoins > 0 && rewardHints > 0;
            if (rewardCoins > 0) day.Coin = B.Coin("Coin", day.Root, Anchor.Center, both ? new Vector2(-10f, 8f) : new Vector2(0f, 2f), both ? 40f : 50f);
            if (rewardHints > 0)
                day.Hint = B.Image("Hint", day.Root, T.IconHint, T.Ribbon, Anchor.Center, both ? new Vector2(12f, -6f) : new Vector2(0f, 2f), both ? new Vector2(36f, 36f) : new Vector2(46f, 46f));

            string amount = rewardCoins > 0 && rewardHints > 0 ? $"{rewardCoins}+{rewardHints}"
                : rewardCoins > 0 ? $"{rewardCoins}" : $"x{rewardHints}";
            day.Amount = B.Text("Amount", day.Root, amount, T.TitleFont, 28, T.Title, TextAnchor.MiddleCenter, Anchor.Bottom, new Vector2(0f, 10f), new Vector2(CardWidth, 34f));

            // Claimed days: a green tick over the dimmed reward. It sits beside the card rather than inside it, so the
            // card's dimming does not fade the tick too.
            day.Tick = B.Image("Claimed", card, T.Circle, T.Confirm, Anchor.Top, position + new Vector2(0f, -CardHeight / 2f + 23f), new Vector2(52f, 52f));
            // A tick drawn from two strokes, so it never depends on the font having the glyph.
            var shortStroke = B.Image("Tick short", day.Tick.transform, UiSkin.Pill, T.OnAccent, Anchor.Center, new Vector2(-9f, -3f), new Vector2(19f, 8f));
            shortStroke.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            var longStroke = B.Image("Tick long", day.Tick.transform, UiSkin.Pill, T.OnAccent, Anchor.Center, new Vector2(3.5f, 1.5f), new Vector2(32f, 8f));
            longStroke.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            return day;
        }

        /// <param name="streakDay">Today's streak day (1-7); earlier days of the streak show as claimed.</param>
        /// <param name="claimedToday">Today's gift is already taken: it shows ticked, tomorrow's card is lifted instead and
        /// the claim button waits for tomorrow.</param>
        public void Bind(int streakDay, bool adReady, bool claimedToday = false)
        {
            // The card to lift: today's gift, or tomorrow's once today's is claimed (none after day 7: the streak restarts).
            int lifted = claimedToday ? (streakDay < days.Length ? streakDay + 1 : 0) : streakDay;
            for (int i = 0; i < days.Length; i++)
            {
                int dayNumber = i + 1;
                bool highlight = dayNumber == lifted;
                bool claimed = dayNumber < streakDay || (claimedToday && dayNumber == streakDay);
                days[i].Highlight.enabled = highlight;
                days[i].Glow.enabled = highlight;
                days[i].Tick.gameObject.SetActive(claimed);
                if (days[i].Coin != null) days[i].Coin.gameObject.SetActive(!claimed);
                if (days[i].Hint != null) days[i].Hint.gameObject.SetActive(!claimed);
                days[i].Group.alpha = claimed ? 0.55f : 1f;
                days[i].Label.color = highlight ? T.Title : T.Muted;
            }

            if (claimedToday)
            {
                subtitle.text = streakDay >= days.Length
                    ? $"All {days.Length} days claimed!\nA new streak starts tomorrow."
                    : $"Day {streakDay} claimed.\nCome back tomorrow for day {streakDay + 1}.";
            }
            else
            {
                subtitle.text = streakDay >= days.Length
                    ? $"Day {days.Length}: the big one!\nYour streak starts over tomorrow."
                    : $"Day {streakDay} of {days.Length}\nCome back tomorrow for a bigger gift.";
            }

            claimLabel.text = claimedToday ? "SEE YOU TOMORROW" : "CLAIM";
            SetInteractable(claimButton, !claimedToday);
            bool showDouble = adReady && !claimedToday;
            doubleButton.gameObject.SetActive(showDouble);
            card.sizeDelta = new Vector2(card.sizeDelta.x, showDouble ? HeightWithAd : HeightWithoutAd);
        }

        protected override void OnShow() => Ui.Pop(card);
    }
}
