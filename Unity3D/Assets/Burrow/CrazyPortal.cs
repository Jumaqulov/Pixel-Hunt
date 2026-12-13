#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MosaicBurrow
{
    // Bridges gameplay lifecycle, platform audio mute, celebratory events, and
    // CrazyGames SDK v3 video ads without breaking standalone/Editor builds.
    internal static class CrazyPortal
    {
        private static bool gameplayRunning;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern int PixelHunt_MobileRendering();
        [DllImport("__Internal")] private static extern int PixelHunt_IsPlatformMuted();
        [DllImport("__Internal")] private static extern void PixelHunt_GameplayStart();
        [DllImport("__Internal")] private static extern void PixelHunt_GameplayStop();
        [DllImport("__Internal")] private static extern void PixelHunt_HappyTime();
        [DllImport("__Internal")] private static extern void PixelHunt_ReportCompletion(int percentage);
        [DllImport("__Internal")] private static extern int PixelHunt_CanRequestRewardedAd();
        [DllImport("__Internal")] private static extern int PixelHunt_RequestAd(string kind, string goName, string request);
#endif

        internal static readonly bool MobileRendering =
#if UNITY_WEBGL && !UNITY_EDITOR
            PixelHunt_MobileRendering() != 0;
#else
            UnityEngine.Application.isMobilePlatform;
#endif

        internal static bool IsPlatformMuted()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PixelHunt_IsPlatformMuted() != 0;
#else
            return false;
#endif
        }

        internal static void SyncGameplay(bool active)
        {
            if (active == gameplayRunning) return;
            gameplayRunning = active;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (active) PixelHunt_GameplayStart();
            else PixelHunt_GameplayStop();
#endif
        }

        internal static void HappyTime()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PixelHunt_HappyTime();
#endif
        }

        internal static void ReportCompletion(int percentage)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PixelHunt_ReportCompletion(percentage);
#endif
        }

        internal static bool CanRequestRewardedAd()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PixelHunt_CanRequestRewardedAd() == 1;
#else
            return false;
#endif
        }

        internal static bool TryRequestAd(string kind, string goName, string request)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PixelHunt_RequestAd(kind, goName, request) == 1;
#else
            return false;
#endif
        }
    }
}
