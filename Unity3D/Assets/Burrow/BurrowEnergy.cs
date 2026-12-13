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

        private enum AdPurpose { Energy, Hint, Speed, Midgame, BonusSeat }
        private enum AdAvailability { Available, Blocked, Disabled }

        private readonly EnergyWallet wallet = new();
        private readonly AdCadence adCadence = new();
        private bool lossPenalized, adStarted, energyOffer;
        private string activeAd;
        private AdPurpose adPurpose;
        private AdAvailability adAvailability;
        private int checkedAdFrame = -1;
        private bool sdkAllowsReward;
        private (ColorTray Tray, int Seat) adBonusSeat;
        private int adSequence;
        private float adDeadline, nextEnergyTick;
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
        private bool MayOfferAds => adAvailability == AdAvailability.Available && !AdWatching && !SaveFailed &&
            adCadence.Ready(Collected(0), NowUtc());

        private void EndAdOffer()
        {
            adCadence.EndOffer(NowUtc());
            checkedAdFrame = -1;
        }

        internal bool RewardAdsAvailable
        {
            get
            {
                if (adAvailability != AdAvailability.Available || AdWatching || SaveFailed) return false;
                // Multiple controls draw in the same frame. The JS bridge still
                // rechecks the live session immediately before requesting an ad.
                if (checkedAdFrame != Time.frameCount)
                {
                    checkedAdFrame = Time.frameCount;
                    sdkAllowsReward = MayOfferAds && CrazyPortal.CanRequestRewardedAd();
                }
                return sdkAllowsReward;
            }
        }
        internal bool CanWatchRewardedAd => EnergyOpen && energyOffer && OutOfEnergy;
        internal bool CanOfferHintAd => CanUseReward(AdPurpose.Hint) && RewardAdsAvailable;
        internal bool CanOfferSpeedAd => CanUseReward(AdPurpose.Speed) && RewardAdsAvailable;
        internal bool CanOfferBonusSeatAd(int seat) => CanUseReward(AdPurpose.BonusSeat, seat) && RewardAdsAvailable;
        internal bool MidgameBreak => AdWatching && adPurpose == AdPurpose.Midgame;
        internal bool HintAdReward => (RewardOfferOpen || AdWatching) && adPurpose == AdPurpose.Hint;
        internal bool SpeedAdReward => (RewardOfferOpen || AdWatching) && adPurpose == AdPurpose.Speed;
        internal bool BonusSeatAdReward => (RewardOfferOpen || AdWatching) && adPurpose == AdPurpose.BonusSeat;
        internal bool AdErrorNotice => adAvailability != AdAvailability.Available || Time.unscaledTime < adErrorUntil;
        internal string AdErrorText => adAvailability == AdAvailability.Blocked ? Words.AdBlocked :
            adAvailability == AdAvailability.Disabled ? Words.AdsDisabled : Words.AdFailed;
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
                RecordSaveResult(ProgressStore.WriteEnergy(JsonUtility.ToJson(CaptureEnergy())), campaign: false);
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
            // This tick also runs in menus and on stationary boards, where an
            // uncommitted reward may otherwise never see another checkpoint.
            if (wallet.Advance(NowUtc()) || SaveRetryDue)
                SaveEnergy();
        }

        internal void FreeRetry()
        {
            bool skipped = CanWatchRewardedAd;
            if (AdWatching || !wallet.ClaimFreeRetry(NowUtc())) return;
            if (skipped) EndAdOffer();
            ContinueAfterRecovery();
        }

        internal void StartRewardedAd()
        {
            // The energy dialog already offers a choice between free and ad recovery.
            if (!CanWatchRewardedAd) return;
            energyOffer = false;
            StartConfirmedReward(AdPurpose.Energy);
        }

        private void EarnDeliveryBonuses()
        {
            int milestone = DeliveryRewards.Milestone(Progress, Total);
            if (milestone == 0) return;
            bool speed = milestone == 1 && SpeedBoostsLeft == 0;
            bool hint = !UnlimitedHints && HintsLeft < FreeHintsPerLevel;
            if (speed) SpeedBoostsLeft++;
            if (hint) HintsLeft++;
            if (speed || hint)
            {
                // Commit the reward in the same board snapshot as the crossing.
                saveImmediate = true;
                ShowRewardAdNotice(() => Words.DeliveryBonus(speed, hint));
            }
        }

        internal int FreeSeatPercent(int seat) => (seat - Level.Seats + 1) * 25;
        internal bool EarnedSeat(int seat) => Tray.IsBonusSeatLocked(seat) &&
            DeliveryRewards.Quarter(Progress, Total) >= seat - Level.Seats + 1;
        // Retain the terminal state of an older save that already paid its loss.
        private bool CanClaimSeat => !lossPenalized && SupportsBonusSeats && !Tray.SupplyEmpty &&
            (EarnedSeat(Level.Seats) || EarnedSeat(Level.Seats + 1));

        private void ExplainFreeReward(AdPurpose purpose, int seat)
        {
            if (purpose == AdPurpose.BonusSeat)
                ShowRewardAdNotice(() => Words.FreeSeatAt(FreeSeatPercent(seat)));
            else if (purpose == AdPurpose.Hint)
                ShowRewardAdNotice(() => Words.NextFreeHint((DeliveryRewards.Quarter(Progress, Total) + 1) * 25));
            else
                ShowRewardAdNotice(() => Words.FreeSpeed(EffectiveFast, DeliveryRewards.Quarter(Progress, Total) == 0));
        }

        private void RequestBonusSeatAd(int seat)
        {
            if (!HasStarted || OverlayOpen || NoMoves || !Tray.IsBonusSeatLocked(seat)) return;
            if (Tray.SupplyEmpty) { Notify(() => Words.Working); return; }
            if (EarnedSeat(seat))
            {
                UnlockSeat(seat);
                return;
            }
            RequestRewardedAd(AdPurpose.BonusSeat, seat);
        }

        private void UnlockSeat(int seat)
        {
            if (!Tray.UnlockBonusSeat(seat)) return;
            Save();
            ShowGrantedReward(() => Words.BonusSlot + " +1");
        }

        private bool CanUseReward(AdPurpose purpose, int seat = -1)
        {
            if (!HasStarted || OverlayOpen || NoMoves || Tray == null) return false;
            // Speed stock carries into the next round. Hints and seats do not.
            if (purpose == AdPurpose.Speed) return SpeedBoostsLeft == 0;
            if (Tray.SupplyEmpty) return false;
            if (purpose == AdPurpose.Hint)
                return !UnlimitedHints && HintsLeft == 0 && Tray.FreeSlot >= 0 &&
                    !LastSlotAdvice.Blocked && LessonLane < 0;
            return purpose == AdPurpose.BonusSeat && Tray.IsBonusSeatLocked(seat) && !EarnedSeat(seat);
        }

        private void RequestRewardedAd(AdPurpose purpose, int bonusSeat = -1)
        {
            if (!CanUseReward(purpose, bonusSeat)) return;
            adErrorUntil = rewardAdNoticeUntil = -10f;
            if (!RewardAdsAvailable) { ExplainFreeReward(purpose, bonusSeat); return; }
            adPurpose = purpose;
            if (purpose == AdPurpose.BonusSeat) adBonusSeat = (Tray, bonusSeat);
            dialog = Dialog.RewardOffer;
            SyncPause();
        }

        internal void ResolveRewardOffer(bool watch)
        {
            if (!RewardOfferOpen) return;
            dialog = Dialog.None;
            var bonus = adBonusSeat;
            adBonusSeat = default;
            SyncPause();
            if (!watch) { EndAdOffer(); return; }
            if (!CanUseReward(adPurpose, bonus.Seat)) return;
            if (adPurpose == AdPurpose.BonusSeat && !ReferenceEquals(bonus.Tray, Tray)) return;
            StartConfirmedReward(adPurpose, bonus.Seat);
        }

        private void StartConfirmedReward(AdPurpose purpose, int bonusSeat = -1)
        {
            adErrorUntil = rewardAdNoticeUntil = -10f;
            if (!RewardAdsAvailable) { ShowRewardAdError(purpose); return; }
            // A different tab may have advanced since the offer appeared. Verify
            // ownership and writability before asking the player to watch.
            SaveEnergy();
            if (SaveFailed || !BeginAd(purpose, bonusSeat))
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
            else ShowRewardAdNotice(SaveFailed ? () => Words.SaveBeforeAd : () => AdErrorText);
        }

        private void ShowGrantedReward(Func<string> notice)
        {
            // Keep the grant playable while a failed checkpoint is retried. Only
            // show the normal success message once that checkpoint has committed.
            ShowRewardAdNotice(() => SaveFailed ? Words.RewardUnsaved : notice());
        }

        internal void NextPictureWithAd()
        {
            if (!CanStartPicture(NextMissing)) return;
            if (OutOfEnergy)
            {
                OpenEnergy();
                return;
            }
            if (MayOfferAds && BeginAd(AdPurpose.Midgame)) return;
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
            EndAdOffer();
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
                    ShowGrantedReward(() => Words.Hint + " +" + AdHintGrant);
                    break;
                case AdPurpose.Speed:
                    GrantAdSpeedBoost();
                    ShowGrantedReward(EffectiveFast ? () => Words.SpeedRewardNextRound : () => Words.SpeedBoost + " +" + AdSpeedGrant);
                    break;
                case AdPurpose.BonusSeat:
                    if (ReferenceEquals(Tray, bonus.Tray)) UnlockSeat(bonus.Seat);
                    break;
                case AdPurpose.Energy:
                    wallet.GrantAdReward(NowUtc());
                    ContinueAfterRecovery();
                    break;
            }
        }

        public void OnSdkAdError(string request) => FinishFailedAd(request, AdAvailability.Available);
        public void OnSdkAdBlocked(string request) => FinishFailedAd(request, AdAvailability.Blocked);
        public void OnSdkAdsDisabled(string request) => FinishFailedAd(request, AdAvailability.Disabled);

        private void FinishFailedAd(string request, AdAvailability availability)
        {
            if (!AdWatching || request != activeAd) return;
            EndAdOffer();
            adAvailability = availability;
            AdPurpose purpose = adPurpose;
            CloseAd();
            if (purpose == AdPurpose.Midgame) NextPicture();
            else ShowRewardAdError(purpose);
        }
    }
}
