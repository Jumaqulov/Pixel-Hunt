using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        // Keep the parent visible in state while a child dialog is on top.
        // Closing an album, settings or confirmation then reveals its exact caller.
        private enum Page { Home, Board, Pause }
        private enum Dialog { None, Album, Settings, Restart, Energy, RewardOffer }
        private Page page = Page.Home;
        private Dialog dialog;
        internal bool HasStarted { get; private set; }
        internal bool HomeOpen => page == Page.Home;
        internal bool PauseOpen => page == Page.Pause;
        internal bool SettingsOpen => dialog == Dialog.Settings;
        internal bool RestartOpen => dialog == Dialog.Restart;
        internal bool CollectionOpen => dialog == Dialog.Album;
        internal bool EnergyOpen => dialog == Dialog.Energy;
        internal bool RewardOfferOpen => dialog == Dialog.RewardOffer;
        internal bool OverlayOpen => page != Page.Board || dialog != Dialog.None || Cleared || AdWatching;
        internal int HomeLevel => Cleared && NextMissing >= 0 ? NextMissing : LevelIndex;

        private float? pausedAt;
        internal float HudTime => pausedAt ?? Time.unscaledTime;

        // Legacy Animation keeps running even when the board Update returns early.
        private void SyncGait()
        {
            float speed = OverlayOpen ? 0 : GaitSpeed;
            foreach (var worker in workers)
                if (worker.Actor.Gait != null) worker.Actor.Gait.speed = speed;
        }

        private void SyncPause()
        {
            SyncGait();
            // A finished postcard has no active workers. Replaying it can reset
            // the board directly, so only explicit menus own this timer.
            if (page != Page.Board || dialog != Dialog.None || AdWatching)
            {
                // Leaving the result screen consumes even an unfinished sweep.
                postcardStart = double.NegativeInfinity;
                // Preserve the first timestamp through nested dialogs.
                pausedAt ??= Time.unscaledTime;
                return;
            }
            if (!pausedAt.HasValue) return;
            float pause = Time.unscaledTime - pausedAt.Value;
            pausedAt = null;
            hintUntil += pause;
            messageUntil += pause;
            slotHintUntil += pause;
            for (int i = 0; i < RaisedAt.Length; i++) RaisedAt[i] += pause;
        }

        private void EnterBoard()
        {
            HasStarted = true;
            page = Page.Board;
            dialog = Dialog.None;
            SyncPause();
        }

        internal void PlayFromHome()
        {
            if (!HomeOpen || dialog != Dialog.None) return;
            if (OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            if (Cleared)
            {
                StartPicture(HomeLevel);
                return;
            }
            EnterBoard();
            Save();
        }

        internal void GoHome()
        {
            page = Page.Home;
            dialog = Dialog.None;
            SyncPause();
            FlushCheckpoint();
        }

        internal void OpenPause()
        {
            if (OverlayOpen) return;
            page = Page.Pause;
            SyncPause();
            FlushCheckpoint();
        }

        internal void ResumePlay()
        {
            if (!PauseOpen || dialog != Dialog.None) return;
            if (NoMoves && OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            EnterBoard();
        }

        internal void OpenEnergy()
        {
            if (!AdWatching && dialog == Dialog.None)
            {
                // A cooldown ending must never turn Back into Watch Ad under a pointer or keyboard focus.
                energyOffer = OutOfEnergy && RewardAdsAvailable;
                dialog = Dialog.Energy;
                SyncPause();
            }
        }

        internal void CloseEnergy()
        {
            if (EnergyOpen && !AdWatching)
            {
                if (CanWatchRewardedAd) EndAdOffer();
                dialog = Dialog.None;
                SyncPause();
            }
        }

        internal void RestartAfterLoss()
        {
            if (OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            EnterBoard();
            ResetBoard();
        }

        internal void OpenSettings()
        {
            if ((HomeOpen || PauseOpen) && dialog == Dialog.None) dialog = Dialog.Settings;
        }

        internal void CloseSettings()
        {
            if (SettingsOpen) dialog = Dialog.None;
        }

        internal void OpenCollection()
        {
            if (dialog != Dialog.None) return;
            dialog = Dialog.Album;
            PostcardUI.Open(HomeLevel);
            SyncPause();
            FlushCheckpoint();
        }

        internal void CloseCollection()
        {
            if (!CollectionOpen) return;
            dialog = Dialog.None;
            SyncPause();
        }

        internal void RequestRestart()
        {
            if (HomeOpen || Cleared || AdWatching || dialog != Dialog.None) return;
            if (!PauseOpen && BoardUntouched)
            {
                ResetBoard();
                return;
            }

            dialog = Dialog.Restart;
            SyncPause();
            FlushCheckpoint();
        }

        internal void ResolveRestart(bool restart)
        {
            if (!RestartOpen) return;
            dialog = Dialog.None;
            if (restart)
            {
                if (OutOfEnergy)
                {
                    OpenEnergy();
                    return;
                }
                EnterBoard();
                ResetBoard();
                return;
            }
            SyncPause();
        }
    }
}
