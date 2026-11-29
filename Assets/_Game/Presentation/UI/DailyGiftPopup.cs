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

        const float CardWidth = 112f;
        const float CardGap = 10f;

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
            card = B.Popup(Root, new Vector2(920f, 900f), Vector2.zero, () => Close?.Invoke(), out var title);
            title.text = "Daily gift";

            subtitle = B.Text("Subtitle", card, "", T.TitleFont, 38, T.Text, TextAnchor.MiddleCenter, Anchor.Top, new Vector2(0f, -190f), new Vector2(820f, 90f));

            float rowWidth = days.Length * CardWidth + (days.Length - 1) * CardGap;
            for (int i = 0; i < days.Length; i++)
            {
                float x = -rowWidth / 2f + CardWidth / 2f + i * (CardWidth + CardGap);
                days[i] = MakeDay(i, new Vector2(x, -350f), coins[i], hints[i]);
            }

            claimButton = B.Button("Claim", card, "Claim", ButtonStyle.Confirm, Anchor.Top, new Vector2(0f, -540f), new Vector2(640f, 170f), () => Claim?.Invoke());
            claimLabel = claimButton.GetComponentInChildren<Text>();
            claimLabel.resizeTextForBestFit = true;
            claimLabel.resizeTextMinSize = 30;
            claimLabel.resizeTextMaxSize = claimLabel.fontSize;
            doubleButton = B.Button("Double", card, "x2 with an ad", ButtonStyle.Secondary, Anchor.Top, new Vector2(0f, -726f), new Vector2(640f, 130f), () => ClaimDouble?.Invoke(), T.IconPlay);
        }

        Day MakeDay(int index, Vector2 position, int rewardCoins, int rewardHints)
        {
            var day = new Day();
            day.Root = B.Card($"Day {index + 1}", card, Anchor.Top, position, new Vector2(CardWidth, 170f), glass: true, radius: 0.5f);
            day.Group = day.Root.gameObject.AddComponent<CanvasGroup>();
            day.Highlight = B.Image("Today", day.Root, UiSkin.GlassRim, T.Gold, Anchor.Fill, Vector2.zero, new Vector2(-6f, -6f), sliced: true);
            day.Highlight.pixelsPerUnitMultiplier = 1.8f;
            day.Label = B.Text("Label", day.Root, $"Day {index + 1}", T.BodyFont, 24, T.Muted, TextAnchor.MiddleCenter, Anchor.Top, new Vector2(0f, -14f), new Vector2(CardWidth, 30f));

            if (rewardCoins > 0) day.Coin = B.Coin("Coin", day.Root, Anchor.Center, new Vector2(0f, 4f), 54f);
            if (rewardHints > 0)
            {
                day.Hint = B.Image("Hint", day.Root, T.IconHint, T.Ribbon, Anchor.Center, new Vector2(rewardCoins > 0 ? 22f : 0f, rewardCoins > 0 ? -6f : 4f), new Vector2(46f, 46f));
                if (day.Coin != null) day.Coin.anchoredPosition = new Vector2(-16f, 10f);
            }

            string amount = rewardCoins > 0 && rewardHints > 0 ? $"{rewardCoins}+{rewardHints}"
                : rewardCoins > 0 ? $"{rewardCoins}" : $"x{rewardHints}";
            day.Amount = B.Text("Amount", day.Root, amount, T.TitleFont, 28, T.Title, TextAnchor.MiddleCenter, Anchor.Bottom, new Vector2(0f, 14f), new Vector2(CardWidth, 34f));

            day.Tick = B.Image("Claimed", day.Root, T.Circle, T.Confirm, Anchor.TopRight, new Vector2(10f, 10f), new Vector2(36f, 36f));
            // A tick drawn from two strokes, so it never depends on the font having the glyph.
            var shortStroke = B.Image("Tick short", day.Tick.transform, UiSkin.Pill, T.OnAccent, Anchor.Center, new Vector2(-6f, -3f), new Vector2(14f, 6f));
            shortStroke.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            var longStroke = B.Image("Tick long", day.Tick.transform, UiSkin.Pill, T.OnAccent, Anchor.Center, new Vector2(4f, 1f), new Vector2(22f, 6f));
            longStroke.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 50f);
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
                days[i].Tick.gameObject.SetActive(claimed);
                days[i].Group.alpha = claimed ? 0.55f : 1f;
                days[i].Root.localScale = Vector3.one * (highlight ? 1.08f : 1f);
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
            card.sizeDelta = new Vector2(card.sizeDelta.x, showDouble ? 900f : 760f);
        }

        protected override void OnShow() => Ui.Pop(card);
    }
}
