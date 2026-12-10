namespace MosaicBurrow
{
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
    internal static class StarLedger
    {
        internal const int MaxStarsPerLevel = 3;

        internal static int ComputeEarned(bool lostEnergyBeforeClear, bool usedHint) =>
            1 + (lostEnergyBeforeClear ? 0 : 1) + (usedHint ? 0 : 1);

        internal static int Get(int starsMask, int collectedMask, int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= 15 || (collectedMask & (1 << levelIndex)) == 0)
                return 0;
            int raw = (starsMask >> (levelIndex * 2)) & 3;
            return raw == 0 ? 1 : raw;
        }

        internal static int RecordClear(int starsMask, int levelIndex, int earned)
        {
            if (levelIndex < 0 || levelIndex >= 15) return starsMask;
            int clamped = earned < 1 ? 1 : earned > MaxStarsPerLevel ? MaxStarsPerLevel : earned;
            int shift = levelIndex * 2;
            int prev = (starsMask >> shift) & 3;
            if (prev >= clamped) return starsMask;
            return (starsMask & ~(3 << shift)) | (clamped << shift);
        }

        internal static int Sanitize(int starsMask, int collectedMask, int levelCount)
        {
            int limit = levelCount < 15 ? levelCount : 15;
            int clean = 0;
            for (int i = 0; i < limit; i++)
            {
                if ((collectedMask & (1 << i)) == 0) continue;
                int shift = i * 2;
                int v = (starsMask >> shift) & 3;
                if (v > MaxStarsPerLevel) v = MaxStarsPerLevel;
                clean |= v << shift;
            }
            return clean;
        }

        internal static int Total(int starsMask, int collectedMask, int levelCount)
        {
            int limit = levelCount < 15 ? levelCount : 15;
            int sum = 0;
            for (int i = 0; i < limit; i++)
                sum += Get(starsMask, collectedMask, i);
            return sum;
        }
    }
}
