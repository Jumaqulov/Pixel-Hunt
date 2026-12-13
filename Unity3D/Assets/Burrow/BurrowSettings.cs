using System;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        [Serializable]
        private sealed class Preferences
        {
            public int version;
            public bool fast, reducedMotion;
            public int music, effects;
        }

        internal const int InitialSpeedBoosts = 1, AdSpeedGrant = 1;
        internal int SpeedBoostsLeft { get; private set; } = InitialSpeedBoosts;
        internal bool ReducedMotion { get; private set; }
        internal bool SettingsFailed { get; private set; }
        // Four audible steps. A negative value remembers the last level while muted.
        internal int MusicLevel { get; private set; } = 2;
        internal int EffectsLevel { get; private set; } = 3;

        private static int ValidLevel(int level,int fallback) =>
            level>=-4 && level<=4 && level!=0 ? level : fallback;

        internal void SetSound(bool isMusic,int change)
        {
            int level=isMusic?MusicLevel:EffectsLevel;
            int next=change==0 ? -level : change>0 ? Mathf.Clamp(level+1,1,4) :
                level>1 ? level-1 : level==1 ? -1 : level;
            if(next==level)return;
            if(isMusic)MusicLevel=next;
            else { EffectsLevel=next; AdjustEffects(); }
            SaveSettings();
        }

        internal void LoadSettings()
        {
            string json = ProgressStore.ReadSettings();
            if (string.IsNullOrEmpty(json))
            {
                if (HasStarted) SaveSettings();
            }
            else
            {
                try
                {
                    var prefs = JsonUtility.FromJson<Preferences>(json);
                    if (prefs == null || (prefs.version != 1 && prefs.version != 2)) SettingsFailed = true;
                    else
                    {
                        ReducedMotion = prefs.reducedMotion;
                        if(prefs.version==2)
                        {
                            MusicLevel=ValidLevel(prefs.music,2);
                            EffectsLevel=ValidLevel(prefs.effects,3);
                        }
                        else SaveSettings();
                    }
                }
                catch (ArgumentException)
                {
                    // A damaged preference must never invalidate a campaign.
                    SettingsFailed = true;
                }
            }
            SyncGait();
        }

        private void SaveSettings()
        {
            // Keep the version 2 shape for older readers. The round checkpoint owns speed.
            var prefs = new Preferences { version = 2, fast = false, reducedMotion = ReducedMotion,
                music = MusicLevel, effects = EffectsLevel };
            SettingsFailed = !ProgressStore.WriteSettings(JsonUtility.ToJson(prefs));
        }

        internal void UseSpeedBoost()
        {
            if (!HasStarted || OverlayOpen || NoMoves) return;
            if (SpeedBoostsLeft == 0)
            {
                RequestRewardedAd(AdPurpose.Speed);
                return;
            }
            if (EffectiveFast)
            {
                ShowRewardAdNotice(() => Words.FreeSpeed(true, false));
                return;
            }

            SpeedBoostsLeft--;
            Fast = true;
            SyncGait();
            Save();
        }

        private void GrantAdSpeedBoost()
        {
            SpeedBoostsLeft += AdSpeedGrant;
            Save();
        }

        internal void ToggleMotion()
        {
            ReducedMotion = !ReducedMotion;
            if (ReducedMotion) ClearParticles();
            SaveSettings();
        }
    }
}
