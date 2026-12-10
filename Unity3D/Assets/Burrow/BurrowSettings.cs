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

        // Load after the campaign. Its speed is the migration default for older
        // saves, but a separate preference always wins, even on a fresh board.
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
                        Fast = prefs.fast;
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
            var prefs = new Preferences { version = 2, fast = Fast, reducedMotion = ReducedMotion,
                music = MusicLevel, effects = EffectsLevel };
            SettingsFailed = !ProgressStore.WriteSettings(JsonUtility.ToJson(prefs));
        }

        internal void ToggleSpeed()
        {
            if (AutoFast)
            {
                autoFast = false;
                SyncGait();
                return;
            }
            Fast = !Fast;
            autoFast = false;
            SyncGait();
            SaveSettings();
            // Keep the legacy speed field useful for existing checkpoint readers.
            if (HasStarted) Save();
        }

        internal void ToggleMotion()
        {
            ReducedMotion = !ReducedMotion;
            if (ReducedMotion) ClearParticles();
            SaveSettings();
        }
    }
}
