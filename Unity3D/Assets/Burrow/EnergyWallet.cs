using System;

namespace MosaicBurrow
{
    // Only a newly delivered pixel can cross a milestone. No second reward on reload.
    internal static class DeliveryRewards
    {
        // The third postcard closes the tutorial permanently, including replays.
        internal static bool InTutorial(int levelIndex, long collection) =>
            levelIndex >= 0 && levelIndex < 3 && (collection & (1L << 2)) == 0;

        internal static int Quarter(int pixels, int total) => pixels * 4 / total;
        internal static int Milestone(int pixels, int total)
        {
            if (pixels <= 0 || pixels >= total) return 0;
            int quarter = Quarter(pixels, total);
            return quarter != Quarter(pixels - 1, total) ? quarter : 0;
        }
    }

    // One session-wide pause between offers, including cancellations and failed requests.
    internal sealed class AdCadence
    {
        private long nextOffer;
        internal bool Ready(bool firstPictureComplete, long now) => firstPictureComplete && now >= nextOffer;
        internal void EndOffer(long now) => nextOffer = now + 60;
    }

    // Tracks the player's 5/5 retry energy wallet with 10-minute automatic regeneration.
    internal sealed class EnergyWallet
    {
        internal const int Max = 5;
        internal const int RegenSeconds = 600;
        internal int Current { get; private set; } = Max;
        internal long AnchorUtc { get; private set; }
        internal bool CanPlay => Current > 0;
        internal bool CanWatchAd => Current == 0;
        internal bool IsFull => Current >= Max;

        internal void Restore(int saved, long savedAnchorUtc = 0, long nowUtc = 0)
        {
            Current = saved < 0 || saved > Max ? Max : saved;
            if (Current >= Max)
            {
                AnchorUtc = 0;
                return;
            }
            if (nowUtc <= 0)
            {
                AnchorUtc = savedAnchorUtc > 0 ? savedAnchorUtc : 0;
                return;
            }
            if (savedAnchorUtc <= 0 || savedAnchorUtc > nowUtc)
            {
                AnchorUtc = nowUtc;
                return;
            }
            AnchorUtc = savedAnchorUtc;
            Advance(nowUtc);
        }

        internal bool Advance(long nowUtc)
        {
            if (Current >= Max)
            {
                if (AnchorUtc == 0) return false;
                AnchorUtc = 0;
                return true;
            }
            if (nowUtc <= 0) return false;
            if (AnchorUtc <= 0 || AnchorUtc > nowUtc)
            {
                AnchorUtc = nowUtc;
                return true;
            }
            long elapsed = nowUtc - AnchorUtc;
            if (elapsed < RegenSeconds) return false;
            long gained = elapsed / RegenSeconds;
            long next = (long)Current + gained;
            Current = next >= Max ? Max : (int)next;
            AnchorUtc = Current >= Max ? 0 : AnchorUtc + gained * RegenSeconds;
            return true;
        }

        internal bool LoseOne(long nowUtc = 0)
        {
            if (Current <= 0) return false;
            bool wasFull = Current >= Max;
            Current--;
            if (nowUtc > 0 && (wasFull || AnchorUtc <= 0 || AnchorUtc > nowUtc))
                AnchorUtc = nowUtc;
            return true;
        }

        internal bool ClaimFreeRetry(long nowUtc = 0)
        {
            if (Current != 0) return false;
            AddEnergy(1, nowUtc);
            return true;
        }

        internal void GrantAdReward(long nowUtc = 0)
        {
            // An interval may have elapsed since the last gameplay tick.
            Advance(nowUtc);
            AddEnergy(2, nowUtc);
        }

        private void AddEnergy(int amount, long nowUtc)
        {
            int next = Current + amount;
            Current = next >= Max ? Max : next;
            if (Current >= Max) AnchorUtc = 0;
            else if (nowUtc > 0 && (AnchorUtc <= 0 || AnchorUtc > nowUtc)) AnchorUtc = nowUtc;
        }

        internal int SecondsUntilNext(long nowUtc)
        {
            if (Current >= Max || nowUtc <= 0) return 0;
            if (AnchorUtc <= 0 || AnchorUtc > nowUtc) return RegenSeconds;
            long rem = RegenSeconds - (nowUtc - AnchorUtc);
            return rem < 1 ? 1 : rem > RegenSeconds ? RegenSeconds : (int)rem;
        }
    }

    // Pure 2-bit-per-level 3-star mastery ledger (1..3 stars once collected, 0 before).
    internal readonly struct StarLedger
    {
        internal const int MaxStarsPerLevel = 3;
        private const int MaxLevels = 50;
        // Preserve v3's original split. The 52-bit and 48-bit fields are both exact in JavaScript.
        private const int LowLevels = 26;
        private const long LowMask = (1L << (LowLevels * 2)) - 1;
        private const long HighMask = (1L << ((MaxLevels - LowLevels) * 2)) - 1;

        internal long Low { get; }
        internal long High { get; }

        internal StarLedger(long low, long high)
        {
            Low = low & LowMask;
            High = high & HighMask;
        }

        internal static int ComputeEarned(bool lostEnergyBeforeClear, bool usedHint) =>
            1 + (lostEnergyBeforeClear ? 0 : 1) + (usedHint ? 0 : 1);

        private int Raw(int levelIndex) => levelIndex < LowLevels
            ? (int)((Low >> (levelIndex * 2)) & 3)
            : (int)((High >> ((levelIndex - LowLevels) * 2)) & 3);

        internal int Get(long collectedMask, int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= MaxLevels || (collectedMask & (1L << levelIndex)) == 0)
                return 0;
            int raw = Raw(levelIndex);
            return raw == 0 ? 1 : raw;
        }

        internal StarLedger RecordClear(int levelIndex, int earned)
        {
            if (levelIndex < 0 || levelIndex >= MaxLevels) return this;
            int clamped = earned < 1 ? 1 : earned > MaxStarsPerLevel ? MaxStarsPerLevel : earned;
            if (Raw(levelIndex) >= clamped) return this;
            if (levelIndex < LowLevels)
            {
                int shift = levelIndex * 2;
                return new StarLedger((Low & ~(3L << shift)) | ((long)clamped << shift), High);
            }
            int highShift = (levelIndex - LowLevels) * 2;
            return new StarLedger(Low, (High & ~(3L << highShift)) | ((long)clamped << highShift));
        }

        internal StarLedger Sanitize(long collectedMask, int levelCount)
        {
            int limit = Math.Min(levelCount, MaxLevels);
            var clean = default(StarLedger);
            for (int i = 0; i < limit; i++)
            {
                if ((collectedMask & (1L << i)) == 0) continue;
                int raw = Raw(i);
                if (raw > 0) clean = clean.RecordClear(i, raw);
            }
            return clean;
        }

        internal int Total(long collectedMask, int levelCount)
        {
            int limit = Math.Min(levelCount, MaxLevels);
            int sum = 0;
            for (int i = 0; i < limit; i++)
                sum += Get(collectedMask, i);
            return sum;
        }
    }
}
