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
        private const float AdStartTimeout = 15f;
        private const float AdFinishTimeout = 120f;
        private const float MidgameCooldown = 60f;

        private enum AdPurpose { Energy, Hint, Speed, Midgame, BonusSeat }

        private readonly EnergyWallet wallet = new();
        private bool lossPenalized, adStarted;
        private string activeAd;
        private AdPurpose adPurpose;
        private (ColorTray Tray, int Seat) adBonusSeat;
        private int adSequence;
        private float adDeadline, lastAdAt = -MidgameCooldown, nextEnergyTick;
        private int cachedTimerSec = -1;
        private string cachedTimerText = "10:00";

        private static long NowUtc() => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        internal int Energy => wallet.Current;
        internal int MaxEnergy => EnergyWallet.Max;
        internal bool EnergyFull => wallet.IsFull;
        internal int SecondsUntilNextEnergy => wallet.SecondsUntilNext(NowUtc());
        internal string EnergyTimerText
        {
            get
            {
                int sec = SecondsUntilNextEnergy;
                if (sec != cachedTimerSec)
                {
                    cachedTimerSec = sec;
                    cachedTimerText = (sec / 60).ToString("00") + ":" + (sec % 60).ToString("00");
                }
                return cachedTimerText;
            }
        }
        internal bool OutOfEnergy => !wallet.CanPlay;
        internal bool AdWatching => activeAd != null;
        internal bool AdIsPlaying => AdWatching && adStarted;
        internal bool CanWatchRewardedAd => OutOfEnergy && CrazyPortal.CanRequestRewardedAd();
        internal bool MidgameBreak => AdWatching && adPurpose == AdPurpose.Midgame;
        internal bool HintAdReward => AdWatching && adPurpose == AdPurpose.Hint;
        internal bool SpeedAdReward => AdWatching && adPurpose == AdPurpose.Speed;
        internal bool BonusSeatAdReward => AdWatching && adPurpose == AdPurpose.BonusSeat;
        internal bool AdErrorNotice => Time.unscaledTime < adErrorUntil;
        internal string RewardAdNotice => Time.unscaledTime < rewardAdNoticeUntil ? rewardAdNotice?.Invoke() : null;
        private float adErrorUntil = -10f;
        private float rewardAdNoticeUntil = -10f;
        private Func<string> rewardAdNotice;

        internal void LoadEnergy()
        {
            try
            {
                var save = restoredEnergy;
                if (save == null || save.version != EnergySaveVersion)
                {
                    string json = ProgressStore.ReadEnergy();
                    if (!string.IsNullOrEmpty(json)) save = JsonUtility.FromJson<EnergySave>(json);
                }
                if (save == null || save.version != EnergySaveVersion)
                {
                    wallet.Restore(EnergyWallet.Max);
                    lossPenalized = false;
                    return;
                }
                wallet.Restore(save.energy, restoredEnergyAnchorUtc, NowUtc());
                lossPenalized = save.penalized && HasStarted && !Cleared;
            }
            catch (Exception)
            {
                wallet.Restore(EnergyWallet.Max);
                lossPenalized = false;
            }
        }

        private EnergySave CaptureEnergy() => new EnergySave
        {
            version = EnergySaveVersion,
            energy = wallet.Current,
            penalized = lossPenalized
        };

        private void SaveEnergy()
        {
            // Once a campaign exists, the wallet and its loss flag commit in
            // the same checkpoint as the board they refer to.
            if (HasStarted) Save();
            else if (!campaignBlocked)
                energyWriteFailed = !ProgressStore.WriteEnergy(JsonUtility.ToJson(CaptureEnergy()));
        }

        internal void CheckLossEnergy()
        {
            if (NoMoves && !lossPenalized)
            {
                lossPenalized = true;
                failedMask |= 1L << LevelIndex;
                wallet.LoseOne(NowUtc());
                SaveEnergy();
            }
        }

        internal void TickEnergyRegen()
        {
            if (Time.unscaledTime < nextEnergyTick) return;
            nextEnergyTick = Time.unscaledTime + 1f;
            if (wallet.Advance(NowUtc()))
                SaveEnergy();
        }

        internal void FreeRetry()
        {
            if (AdWatching || !wallet.ClaimFreeRetry(NowUtc())) return;
            ContinueAfterRecovery();
        }

        internal void StartRewardedAd()
        {
            if (OutOfEnergy) RequestRewardedAd(AdPurpose.Energy);
        }

        private void RequestBonusSeatAd(int seat)
        {
            if (!HasStarted || OverlayOpen || NoMoves || !Tray.IsBonusSeatLocked(seat)) return;
            RequestRewardedAd(AdPurpose.BonusSeat, seat);
        }

        private void RequestRewardedAd(AdPurpose purpose, int bonusSeat = -1)
        {
            if (AdWatching) return;
            adErrorUntil = rewardAdNoticeUntil = -10f;
            if (!CrazyPortal.CanRequestRewardedAd() || !BeginAd(purpose, bonusSeat))
                ShowRewardAdError(purpose);
        }

        private void ShowRewardAdNotice(Func<string> notice)
        {
            rewardAdNotice = notice;
            rewardAdNoticeUntil = Time.unscaledTime + 3.5f;
        }

        private void ShowRewardAdError(AdPurpose purpose)
        {
            if (purpose == AdPurpose.Energy) adErrorUntil = Time.unscaledTime + 3.5f;
            else ShowRewardAdNotice(() => Words.AdFailed);
        }

        internal void NextPictureWithAd()
        {
            if (!CanStartPicture(NextMissing)) return;
            if (OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            if (Time.unscaledTime - lastAdAt >= MidgameCooldown && BeginAd(AdPurpose.Midgame)) return;
            NextPicture();
        }

        private bool BeginAd(AdPurpose purpose, int bonusSeat = -1)
        {
            if (AdWatching) return false;
            string request = (++adSequence).ToString();
            activeAd = request;
            adStarted = false;
            adPurpose = purpose;
            if (purpose == AdPurpose.BonusSeat) adBonusSeat = (Tray, bonusSeat);
            adDeadline = Time.unscaledTime + AdStartTimeout;
            CrazyPortal.SyncGameplay(false);
            SyncPause();
            string kind = purpose == AdPurpose.Midgame ? "midgame" : "rewarded";
            if (CrazyPortal.TryRequestAd(kind, gameObject.name, request)) return true;
            CloseAd();
            return false;
        }

        internal void TickRewardedAd()
        {
            if (AdWatching && Time.unscaledTime >= adDeadline) OnSdkAdError(activeAd);
        }

        private void CloseAd()
        {
            activeAd = null;
            adStarted = false;
            adBonusSeat = default;
            ApplyMasterMute();
            SyncPause();
        }

        private void ContinueAfterRecovery()
        {
            adErrorUntil = -10f;
            if (EnergyOpen) dialog = Dialog.None;
            if (NoMoves)
            {
                EnterBoard();
                ResetBoard();
                return;
            }
            SaveEnergy();
            SyncPause();
        }

        private bool AcceptAdCallback(string request)
        {
            if (!AdWatching || request != activeAd) return false;
            if (Time.unscaledTime < adDeadline) return true;
            OnSdkAdError(request);
            return false;
        }

        public void OnSdkAdStarted(string request)
        {
            if (adStarted || !AcceptAdCallback(request)) return;
            adStarted = true;
            adDeadline = Time.unscaledTime + AdFinishTimeout;
            ApplyMasterMute();
        }

        public void OnSdkAdFinished(string request)
        {
            if (!AcceptAdCallback(request)) return;
            lastAdAt = Time.unscaledTime;
            AdPurpose purpose = adPurpose;
            var bonus = adBonusSeat;
            CloseAd();
            switch (purpose)
            {
                case AdPurpose.Midgame:
                    NextPicture();
                    break;
                case AdPurpose.Hint:
                    GrantAdHints();
                    ShowRewardAdNotice(() => Words.Hint + " +" + AdHintGrant);
                    break;
                case AdPurpose.Speed:
                    GrantAdSpeedBoost();
                    ShowRewardAdNotice(EffectiveFast ? () => Words.SpeedRewardNextRound : () => Words.SpeedBoost + " +" + AdSpeedGrant);
                    break;
                case AdPurpose.BonusSeat:
                    if (ReferenceEquals(Tray, bonus.Tray) && Tray.UnlockBonusSeat(bonus.Seat))
                    {
                        Save();
                        ShowRewardAdNotice(() => Words.BonusSlot + " +1");
                    }
                    break;
                case AdPurpose.Energy:
                    wallet.GrantAdReward(NowUtc());
                    ContinueAfterRecovery();
                    break;
            }
        }

        public void OnSdkAdError(string request)
        {
            if (!AdWatching || request != activeAd) return;
            AdPurpose purpose = adPurpose;
            CloseAd();
            if (purpose == AdPurpose.Midgame) NextPicture();
            else ShowRewardAdError(purpose);
        }
    }
}
