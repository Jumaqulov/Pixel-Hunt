using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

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

        private readonly EnergyWallet wallet = new();
        private bool lossPenalized, externalAdPending;
        private float adEndsAt;

        internal int Energy => wallet.Current;
        internal int MaxEnergy => EnergyWallet.Max;
        internal bool OutOfEnergy => !wallet.CanPlay;
        internal bool AdWatching { get; private set; }
        internal float AdRemaining => AdWatching && !externalAdPending ? Mathf.Max(0f, adEndsAt - Time.unscaledTime) : 0f;
        internal float AdProgress => AdWatching
            ? (externalAdPending ? 0.5f : Mathf.Clamp01(1f - (adEndsAt - Time.unscaledTime) / AdDuration))
            : 0f;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int PixelHunt_TryCustomRewardedAd(string goName);
#endif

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
#if UNITY_WEBGL && !UNITY_EDITOR
            if (PixelHunt_TryCustomRewardedAd(gameObject.name) == 1)
            {
                AdWatching = true;
                externalAdPending = true;
                SyncPause();
                return;
            }
#endif
            AdWatching = true;
            externalAdPending = false;
            adEndsAt = Time.unscaledTime + AdDuration;
            SyncPause();
        }

        internal void TickRewardedAd()
        {
            if (!AdWatching || externalAdPending) return;
            if (Time.unscaledTime >= adEndsAt) CompleteRewardedAd();
        }

        private void CompleteRewardedAd()
        {
            AdWatching = false;
            externalAdPending = false;
            if (wallet.ClaimAdReward()) SaveEnergy();
            if (EnergyOpen) dialog = Dialog.None;
            if (NoMoves)
            {
                EnterBoard();
                ResetBoard();
                return;
            }
            SyncPause();
        }

        public void OnExternalAdRewarded()
        {
            if (!AdWatching) return;
            CompleteRewardedAd();
        }

        public void OnExternalAdFailed()
        {
            if (!AdWatching) return;
            AdWatching = false;
            externalAdPending = false;
            SyncPause();
        }
    }
}
