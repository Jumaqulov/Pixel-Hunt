namespace MosaicBurrow
{
    // Tracks the player's 5/5 retry energy wallet cleanly across loss and rewarded ad recovery.
    internal sealed class EnergyWallet
    {
        internal const int Max = 5;
        internal int Current { get; private set; } = Max;
        internal bool CanPlay => Current > 0;
        internal bool CanWatchAd => Current == 0;

        internal void Restore(int saved) =>
            Current = saved < 0 || saved > Max ? Max : saved;

        internal bool LoseOne()
        {
            if (Current <= 0) return false;
            Current--;
            return true;
        }

        internal bool ClaimFreeRetry() => Recover(1);
        internal bool ClaimAdReward() => Recover(2);

        private bool Recover(int amount)
        {
            if (Current != 0) return false;
            Current = amount;
            return true;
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
