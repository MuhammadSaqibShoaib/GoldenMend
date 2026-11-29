using System;

namespace GoldenMend.Meta
{
    /// <summary>One day's gift in the seven-day streak.</summary>
    public readonly struct GiftReward
    {
        public readonly int Coins;
        public readonly int Hints;

        public GiftReward(int coins, int hints)
        {
            Coins = coins;
            Hints = hints;
        }
    }

    /// <summary>
    /// The daily gift: one gift per calendar day, growing over a seven-day streak and starting over after day 7.
    /// Missing a day resets the streak to day 1. Days are whole local calendar days (days since 1 January 2000),
    /// passed in by the caller so the rules can be tested without a clock.
    /// </summary>
    public sealed class DailyGift
    {
        public const int StreakLength = 7;

        public static readonly GiftReward[] Rewards =
        {
            new GiftReward(20, 0), new GiftReward(30, 0), new GiftReward(0, 1), new GiftReward(50, 0),
            new GiftReward(60, 0), new GiftReward(0, 2), new GiftReward(120, 1),
        };

        static readonly DateTime Epoch = new DateTime(2000, 1, 1);

        readonly SaveData data;
        readonly EconomyService economy;
        readonly ISaveStore store;

        public DailyGift(SaveData data, EconomyService economy, ISaveStore store)
        {
            this.data = data;
            this.economy = economy;
            this.store = store;
        }

        public static int DayNumber(DateTime localTime) => (int)(localTime.Date - Epoch).TotalDays;

        /// <summary>True when today's gift has not been claimed yet.</summary>
        public bool Available(int today) => data.GiftLastDay < 0 || today > data.GiftLastDay;

        /// <summary>The streak day (1-7) that today's gift is for: the next day after yesterday's claim, else day 1.</summary>
        public int StreakDay(int today)
        {
            if (!Available(today)) return data.GiftStreak;
            bool continued = data.GiftLastDay >= 0 && today == data.GiftLastDay + 1;
            return continued ? data.GiftStreak % StreakLength + 1 : 1;
        }

        public GiftReward RewardFor(int streakDay) => Rewards[Math.Max(1, Math.Min(StreakLength, streakDay)) - 1];

        /// <summary>Claims today's gift (doubled after a rewarded ad) and returns what was granted, or null if already claimed.</summary>
        public GiftReward? Claim(int today, bool doubled = false)
        {
            if (!Available(today)) return null;
            int day = StreakDay(today);
            var reward = RewardFor(day);
            int factor = doubled ? 2 : 1;
            data.GiftStreak = day;
            data.GiftLastDay = today;
            store.Save(data);
            if (reward.Coins > 0) economy.Grant(reward.Coins * factor);
            if (reward.Hints > 0) economy.GrantHints(reward.Hints * factor);
            return new GiftReward(reward.Coins * factor, reward.Hints * factor);
        }
    }
}
