mergeInto(LibraryManager.library, {
    PixelHunt_MobileRendering: function () {
        return window.pixelHuntMobile ? 1 : 0;
    },
    PixelHunt_InitialLanguage: function () {
        var code = document.documentElement.lang;
        return code === 'uz' ? 1 : code === 'ru' ? 2 : 0;
    },
    PixelHunt_SetLanguage: function (code) {
        if (window.pixelHuntLanguage) window.pixelHuntLanguage(UTF8ToString(code));
    },
    PixelHunt_ReadProgress: function (key) {
        try {
            var k = UTF8ToString(key);
            var value = window.PixelHuntCG.getData(k);
            // Null pointer = read failure. Missing and present (including empty) are distinct.
            var json = value === null ? '0' : '1' + value;
            var size = lengthBytesUTF8(json) + 1;
            // Unity releases this buffer after marshalling the returned string.
            var ptr = _malloc(size);
            stringToUTF8(json, ptr, size);
            return ptr;
        } catch (error) {
            return 0;
        }
    },
    PixelHunt_WriteProgress: function (key, json) {
        try {
            var k = UTF8ToString(key);
            var val = UTF8ToString(json);
            return window.PixelHuntCG.setData(k, val);
        } catch (error) {
            // Blocked storage or a quota failure leaves the previous checkpoint intact.
            return 0;
        }
    },
    PixelHunt_StorageInvalidated: function () {
        return !window.PixelHuntCG || window.PixelHuntCG.storageInvalidated ? 1 : 0;
    },
    PixelHunt_IsPlatformMuted: function () {
        try {
            return (window.PixelHuntCG && window.PixelHuntCG.platformMuted) ? 1 : 0;
        } catch (_) {
            return 0;
        }
    },
    PixelHunt_GameplayStart: function () {
        try {
            if (window.PixelHuntCG) window.PixelHuntCG.gameplayStart();
        } catch (_) {}
    },
    PixelHunt_GameplayStop: function () {
        try {
            if (window.PixelHuntCG) window.PixelHuntCG.gameplayStop();
        } catch (_) {}
    },
    PixelHunt_HappyTime: function () {
        try {
            if (window.PixelHuntCG) window.PixelHuntCG.happytime();
        } catch (_) {}
    },
    PixelHunt_ReportCompletion: function (percentage) {
        if (window.PixelHuntCG) window.PixelHuntCG.reportCompletion(percentage);
    },
    PixelHunt_CanRequestRewardedAd: function () {
        try {
            return window.PixelHuntCG && window.PixelHuntCG.canRequestAd("rewarded") ? 1 : 0;
        } catch (_) {}
        return 0;
    },
    PixelHunt_RequestAd: function (kindPtr, goNamePtr, requestPtr) {
        try {
            if (window.PixelHuntCG) {
                return window.PixelHuntCG.requestAd(UTF8ToString(kindPtr), UTF8ToString(goNamePtr), UTF8ToString(requestPtr));
            }
        } catch (_) {}
        return 0;
    }
});
