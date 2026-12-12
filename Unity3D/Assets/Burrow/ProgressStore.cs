using System;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MosaicBurrow
{
    internal static class ProgressStore
    {
        private const string CampaignKey = "pixelhunt.progress.v3";
        private const string OriginalKey = "pixelhunt.progress.v1"; // Read only, including after a successful import.
        private const string SettingsKey = "pixelhunt.settings.v1";
        private const string EnergyKey = "pixelhunt.energy.v1";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern string PixelHunt_ReadProgress(string key);
        [DllImport("__Internal")] private static extern int PixelHunt_WriteProgress(string key, string json);
        [DllImport("__Internal")] private static extern int PixelHunt_StorageInvalidated();
#endif

        internal static bool RequiresReload()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PixelHunt_StorageInvalidated() != 0;
#else
            return false;
#endif
        }

        internal static bool ReadCampaign(out string json, out bool original)
        {
            original=false;
            if(!TryRead(CampaignKey,out json))return false;
            if(json!=null)return true;
            original=true;
            return TryRead(OriginalKey,out json);
        }
        internal static bool Write(string json) => WriteValue(CampaignKey, json);
        internal static string ReadSettings() => ReadValue(SettingsKey);
        internal static bool WriteSettings(string json) => WriteValue(SettingsKey, json);
        internal static string ReadEnergy() => ReadValue(EnergyKey);
        internal static bool WriteEnergy(string json) => WriteValue(EnergyKey, json);

        internal static string ReadValue(string key)
        {
            TryRead(key,out string value);
            return value;
        }

        private static bool TryRead(string key,out string value)
        {
            value=null;
            try
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                string result=PixelHunt_ReadProgress(key);
                if(result=="0")return true; // Successfully read a missing key.
                if(string.IsNullOrEmpty(result) || result[0]!='1')return false;
                value=result.Substring(1);
#else
                if(PlayerPrefs.HasKey(key))value=PlayerPrefs.GetString(key);
#endif
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        internal static bool WriteValue(string key, string json)
        {
            if (json == null || key == OriginalKey) return false;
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
