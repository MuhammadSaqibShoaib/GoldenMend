using System;
using GoldenMend.Meta;
using NUnit.Framework;

namespace GoldenMend.Tests
{
    public class DailyGiftTests
    {
        static (DailyGift gift, EconomyService economy, SaveData data) Make()
        {
            var store = new MemorySaveStore();
            var data = new SaveData();
            var economy = new EconomyService(data, store);
            return (new DailyGift(data, economy, store), economy, data);
        }

        [Test]
        public void FirstGift_IsDayOne_AndOnlyOncePerDay()
        {
            var (gift, economy, _) = Make();
            int coins = economy.Coins;

            Assert.That(gift.Available(100), Is.True);
            Assert.That(gift.StreakDay(100), Is.EqualTo(1));
            Assert.That(gift.Claim(100), Is.Not.Null);
            Assert.That(economy.Coins, Is.EqualTo(coins + DailyGift.Rewards[0].Coins));

            Assert.That(gift.Available(100), Is.False);
            Assert.That(gift.Claim(100), Is.Null);
        }

        [Test]
        public void ConsecutiveDays_GrowTheStreak_AndWrapAfterDaySeven()
        {
            var (gift, _, _) = Make();
            for (int day = 1; day <= DailyGift.StreakLength; day++)
            {
                Assert.That(gift.StreakDay(200 + day), Is.EqualTo(day));
                gift.Claim(200 + day);
            }
            Assert.That(gift.StreakDay(200 + DailyGift.StreakLength + 1), Is.EqualTo(1));
        }

        [Test]
        public void MissingADay_StartsOver()
        {
            var (gift, _, _) = Make();
            gift.Claim(300);
            gift.Claim(301);
            Assert.That(gift.StreakDay(302), Is.EqualTo(3));
            Assert.That(gift.StreakDay(303), Is.EqualTo(1), "skipped day 302");
        }

        [Test]
        public void DoubledClaim_GivesTwiceTheReward()
        {
            var (gift, economy, _) = Make();
            gift.Claim(400);
            gift.Claim(401);
            int hints = economy.Hints;
            var reward = gift.Claim(402, doubled: true); // day 3 is a hint
            Assert.That(reward.Value.Hints, Is.EqualTo(DailyGift.Rewards[2].Hints * 2));
            Assert.That(economy.Hints, Is.EqualTo(hints + DailyGift.Rewards[2].Hints * 2));
        }

        [Test]
        public void DayNumber_CountsCalendarDays()
        {
            Assert.That(DailyGift.DayNumber(new DateTime(2000, 1, 1, 23, 59, 0)), Is.EqualTo(0));
            Assert.That(DailyGift.DayNumber(new DateTime(2000, 1, 2, 0, 1, 0)), Is.EqualTo(1));
        }
    }
}
