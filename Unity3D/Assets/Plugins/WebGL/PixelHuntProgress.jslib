mergeInto(LibraryManager.library, {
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
    }
});
