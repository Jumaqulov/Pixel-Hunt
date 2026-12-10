# PixelHunt 2.2.4

Unity 6000.3.10f1, Android versiya kodi 10. WebGL sahifasida `productVersion` qiymati `2.2.4`.

[O‘ynash](http://127.0.0.1:8523/) · [2.2.4 WebGL ZIP](Release-2.2.4/PixelHunt-Web.zip) · [2.2.4 manifesti](Release-2.2.4/PixelHunt-manifest.json) · [2.2.3 hisoboti](PixelHunt-2.2.3-QA.md)

## Qutilar

Qutilarning o‘ng yuqori burchagidagi kichik sonli belgilar olib tashlandi. Katta son yig‘ilishi kerak bo‘lgan piksellar miqdorini ko‘rsatadi. **Yordam** mos quti va ochiq piksellarni yoritadi. Besh ishchi slot band bo‘lganda **Yordam** slot bo‘shashini kutishni aytadi.

## Regressiya

C# qoidalari sinovi 10 ta darajaning hammasidan o‘tdi. Chrome’da 390 × 740 sensorli emulyatsiya va 907 × 510 oynada quti tanlash, kutish va **Yordam** tekshirildi. Besh slot band bo‘lganidagi xabar 390 × 740 o‘lchamda tekshirildi. [Sinov natijalari](QA-2.2.4/browser/live/results.jsonl)

[390 × 740 qutilar](QA-2.2.4/browser/live/waiting-390/before-hint.png) · [907 × 510 da Yordam](QA-2.2.4/browser/live/waiting-907/hint.png) · [Besh slot band payti](QA-2.2.4/browser/live/full-slot-hint-390/wait-for-free-slot.png)

Windows Security kuzatuvida yangi 4625 va 4740 qaydlari 0/0 bo‘ldi. Brauzer yopilgach, barcha sinov jarayonlari tugagani tasdiqlandi. Windows sozlamalariga tegilmadi. [Kuzatuv natijasi](QA-2.2.4/browser/live/result.json)

## Paket

ZIP hajmi **8 012 275 bayt**. SHA-256 `66123be8acd6c58f0e492b591675bee38d9c373a21fbe8c2fadc80e32608b068`. 207 manba fayli va 7 WebGL fayli tekshirildi. Lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [Unity build jurnali](QA-2.2.4/unity.log) · [2.2.3 ZIP arxivi](Release-2.2.3/PixelHunt-Web.zip)
