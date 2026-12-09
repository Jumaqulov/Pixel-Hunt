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
}
