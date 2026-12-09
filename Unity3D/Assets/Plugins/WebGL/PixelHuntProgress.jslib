mergeInto(LibraryManager.library, {
    PixelHunt_InitialLanguage: function () {
        var code = document.documentElement.lang;
        return code === 'uz' ? 1 : code === 'ru' ? 2 : 0;
    },
    PixelHunt_SetLanguage: function (code) {
        if (window.pixelHuntLanguage) window.pixelHuntLanguage(UTF8ToString(code));
    },
    PixelHunt_ReadProgress: function (key) {
        try {
            var json = window.localStorage.getItem(UTF8ToString(key));
            if (!json) return 0;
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
            // Replace one whole checkpoint synchronously, including in an embedded player.
            window.localStorage.setItem(UTF8ToString(key), UTF8ToString(json));
            return 1;
        } catch (error) {
            // Blocked storage or a quota failure leaves the previous checkpoint intact.
            return 0;
        }
    },
    PixelHunt_TryCustomRewardedAd: function (goNamePtr) {
        try {
            if (typeof window.pixelHuntRewardedAd === 'function') {
                var goName = UTF8ToString(goNamePtr);
                window.pixelHuntRewardedAd(
                    function () { if (typeof SendMessage === 'function') SendMessage(goName, 'OnExternalAdRewarded'); },
                    function () { if (typeof SendMessage === 'function') SendMessage(goName, 'OnExternalAdFailed'); }
                );
                return 1;
            }
        } catch (_) {}
        return 0;
    }
});
