using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MosaicBurrow
{
    internal static class ProgressStore
    {
        private const string CampaignKey = "pixelhunt.progress.v1";
        private const string SettingsKey = "pixelhunt.settings.v1";
        private const string EnergyKey = "pixelhunt.energy.v1";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern string PixelHunt_ReadProgress(string key);
        [DllImport("__Internal")] private static extern int PixelHunt_WriteProgress(string key, string json);
#endif

        internal static string Read() => ReadValue(CampaignKey);
        internal static bool Write(string json) => WriteValue(CampaignKey, json);
        internal static string ReadSettings() => ReadValue(SettingsKey);
        internal static bool WriteSettings(string json) => WriteValue(SettingsKey, json);
        internal static string ReadEnergy() => ReadValue(EnergyKey);
        internal static bool WriteEnergy(string json) => WriteValue(EnergyKey, json);

        internal static string ReadValue(string key)
        {
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return PixelHunt_ReadProgress(key);
#else
                return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
#endif
            }
            catch (Exception)
            {
                return null;
            }
        }

        internal static bool WriteValue(string key, string json)
        {
            if (json == null) return false;
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return PixelHunt_WriteProgress(key, json) == 1;
#else
                if (json.Length == 0) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetString(key, json);
                PlayerPrefs.Save();
                return true;
#endif
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
