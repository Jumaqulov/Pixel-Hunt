using System;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        [Serializable]
        private sealed class EnergySave
        {
            public int version, energy;
            public bool penalized;
        }

        private const int EnergySaveVersion = 1;
        private const float AdDuration = 3.0f;
        private const float MidgameCooldown = 60f;

        private readonly EnergyWallet wallet = new();
        private bool lossPenalized, externalAdPending;
        private float adEndsAt, lastAdAt = -MidgameCooldown;

        internal int Energy => wallet.Current;
        internal int MaxEnergy => EnergyWallet.Max;
        internal bool OutOfEnergy => !wallet.CanPlay;
        internal bool AdWatching { get; private set; }
        internal bool MidgameBreak { get; private set; }
        internal bool ExternalAdPending => externalAdPending;
        internal bool AdErrorNotice => Time.unscaledTime < adErrorUntil;
        private float adErrorUntil = -10f;
        internal float AdRemaining => AdWatching && !externalAdPending ? Mathf.Max(0f, adEndsAt - Time.unscaledTime) : 0f;
        internal float AdProgress => AdWatching
            ? (externalAdPending ? .5f : Mathf.Clamp01(1f - (adEndsAt - Time.unscaledTime) / AdDuration))
            : 0f;

        internal void LoadEnergy()
        {
            string json = ProgressStore.ReadEnergy();
            if (string.IsNullOrEmpty(json))
            {
                wallet.Restore(EnergyWallet.Max);
                lossPenalized = false;
                return;
            }
            try
            {
                var save = JsonUtility.FromJson<EnergySave>(json);
                if (save == null || save.version != EnergySaveVersion)
                {
                    wallet.Restore(EnergyWallet.Max);
                    lossPenalized = false;
                    return;
                }
                wallet.Restore(save.energy);
                lossPenalized = save.penalized && HasStarted && !Cleared;
            }
            catch (Exception)
            {
                wallet.Restore(EnergyWallet.Max);
                lossPenalized = false;
            }
        }

        private void SaveEnergy()
        {
            var save = new EnergySave
            {
                version = EnergySaveVersion,
                energy = wallet.Current,
                penalized = lossPenalized
            };
            ProgressStore.WriteEnergy(JsonUtility.ToJson(save));
        }

        internal void CheckLossEnergy()
        {
            if (NoMoves && !lossPenalized)
            {
                lossPenalized = true;
                wallet.LoseOne();
                SaveEnergy();
            }
        }

        private void ClearLossPenaltyForNewBoard()
        {
            if (!lossPenalized) return;
            lossPenalized = false;
            SaveEnergy();
        }

        internal void StartRewardedAd()
        {
            if (!wallet.CanWatchAd || AdWatching) return;
            adErrorUntil = -10f;
            CrazyPortal.SyncGameplay(false);
            if (CrazyPortal.TryRequestAd("rewarded", gameObject.name))
            {
                AdWatching = true;
                MidgameBreak = false;
                externalAdPending = true;
                ApplyMasterMute();
                SyncPause();
                return;
            }
            AdWatching = true;
            MidgameBreak = false;
            externalAdPending = false;
            adEndsAt = Time.unscaledTime + AdDuration;
            ApplyMasterMute();
            SyncPause();
        }

        internal void NextPictureWithAd()
        {
            if (!CanStartPicture(NextMissing)) return;
            if (OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            if (Time.unscaledTime - lastAdAt >= MidgameCooldown && CrazyPortal.TryRequestAd("midgame", gameObject.name))
            {
                CrazyPortal.SyncGameplay(false);
                AdWatching = true;
                MidgameBreak = true;
                externalAdPending = true;
                ApplyMasterMute();
                SyncPause();
                return;
            }
            NextPicture();
        }

        internal void TickRewardedAd()
        {
            if (!AdWatching || externalAdPending) return;
            if (Time.unscaledTime >= adEndsAt) CompleteRewardedAd();
        }

        private void CompleteRewardedAd()
        {
            lastAdAt = Time.unscaledTime;
            AdWatching = false;
            MidgameBreak = false;
            externalAdPending = false;
            if (wallet.ClaimAdReward()) SaveEnergy();
            ApplyMasterMute();
            if (EnergyOpen) dialog = Dialog.None;
            if (NoMoves)
            {
                EnterBoard();
                ResetBoard();
                return;
            }
            SyncPause();
        }

        public void OnSdkAdStarted(string kind)
        {
            AdWatching = true;
            MidgameBreak = kind == "midgame";
            externalAdPending = true;
            CrazyPortal.SyncGameplay(false);
            ApplyMasterMute();
            SyncPause();
        }

        public void OnSdkAdFinished(string kind)
        {
            lastAdAt = Time.unscaledTime;
            bool wasMidgame = MidgameBreak || kind == "midgame";
            MidgameBreak = false;
            if (wasMidgame)
            {
                AdWatching = false;
                externalAdPending = false;
                ApplyMasterMute();
                NextPicture();
                return;
            }
            CompleteRewardedAd();
        }

        public void OnSdkAdError(string kind)
        {
            bool wasMidgame = MidgameBreak || kind == "midgame";
            AdWatching = false;
            MidgameBreak = false;
            externalAdPending = false;
            ApplyMasterMute();
            if (wasMidgame)
            {
                NextPicture();
                return;
            }
            adErrorUntil = Time.unscaledTime + 3.5f;
            SyncPause();
            Notify(() => Words.AdFailed);
        }

        public void OnExternalAdRewarded() => OnSdkAdFinished("rewarded");

        public void OnExternalAdFailed() => OnSdkAdError("rewarded");
    }
}
