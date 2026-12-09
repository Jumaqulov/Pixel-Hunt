# PixelHunt 2.2.2

2026-yil 9-dekabr. `main` dagi `06c077c` asosida tayyorlangan lokal patch. Unity 6000.3.10f1, Android versiya kodi 8, WebGL HTML ichida `productVersion: "2.2.2"`.

[2.2.2 WebGL ZIP](Release-2.2.2/PixelHunt-Web.zip) · [2.2.2 manifesti](Release-2.2.2/PixelHunt-manifest.json) · [Oldingi hisobot](PixelHunt-2.2.1-QA.md)

**29 ta guruh yakunda o‘tdi.** Ochiq xato qolmadi. Xavfsizlik sharti sababli to‘xtatilgan sinov yo‘q. Hisobga C# qoidalari, paket va brauzer ssenariylari kiradi. Qayta tekshirilgan guruhlar bir martadan sanaldi.

[Sinovlar jadvali](QA-2.2.2/timeline.md) · [Barcha urinishlar](QA-2.2.2/live/results.jsonl) · [Konsol](QA-2.2.2/live/run.log) · [Dalillar xeshlari](QA-2.2.2/SHA256SUMS.txt)

## Eski kampaniya va albom

Yangi kalit `pixelhunt.progress.v3`. O‘yin avval shu kalitni o‘qiydi. Faqat u mavjud bo‘lmasa, `pixelhunt.progress.v1` tekshiriladi. Eski kalit o‘qish uchun saqlanadi. Noto‘g‘ri checkpoint yangi bo‘sh doska bilan almashtirilmaydi. [Kampaniya kodi](../Unity3D/Assets/Burrow/BurrowCampaign.cs) · [Saqlov ko‘prigi](../Unity3D/Assets/Burrow/ProgressStore.cs)

| Kirish holati | Tekshirilgan natija |
|---|---|
| Eski v1, 320 × 568 | [Yangi katalog xabari](QA-2.2.2/live/repeat-1/legacy-v1-320/notice.png). [Asl baytlar xeshlari](QA-2.2.2/live/repeat-1/legacy-v1-320/bytes.json) teng. |
| Eski v2, 907 × 510 | [Ruscha xabar](QA-2.2.2/live/repeat-1/legacy-v2-907/notice.png). [Asl baytlar xeshlari](QA-2.2.2/live/repeat-1/legacy-v2-907/bytes.json) teng. |
| Eski kalitdagi v3, 390 × 740 | [Faol doska](QA-2.2.2/live/repeat-1/v3-source-390/checkpoint.json) tekshirilgach yangi kalitga nusxalandi. [Yuklar](QA-2.2.2/live/repeat-1/v3-import-390/cargo.png), ikki slot, ikkinchi daraja va birinchi otkritka tiklandi. [Eski kalit](QA-2.2.2/live/repeat-1/v3-import-390/bytes.json) o‘zgarmadi. |
| Yaroqsiz yangi saqlov | [Ogohlantirish](QA-2.2.2/live/unknown-save-320/protected.png) bilan asl qiymat saqlandi. |

Xeshlar kirish fayli, Unity yuklanishidan oldingi qiymat, import, yurish va qayta yuklashdan keyingi qiymat bo‘yicha solishtirildi. v1/v2 rasmlari yangi indekslarga ko‘chirilmadi. Til, ovoz va energiya saqlandi. v3 sinovida 2.x bilan bir xil formatdagi real safar 2.2.2 da hosil qilinib, avvalgi kalit orqali yuklandi. Alohida 2.2.1 eksporti ishga tushirilmadi.

## SDK va mustaqil saqlov

[Lokal server](http://127.0.0.1:8523/) odatiy rejimda SDK skriptini yuklamaydi. `localStorage` orqali davom etish tekshirildi. Portalda [CrazyGames Data Module](https://docs.crazygames.com/sdk/data/) yagona manba. Hisob almashganda eski sessiya yozuvlari bloklanib, sahifa qayta ochiladi. SDK yoki ma’lumot o‘qish vaqtincha ishlamasa, qayta urinish taklif qilinadi. Portalda **Progress Save** yoqilishi kerak.

| Lokal SDK mock sinovi | Dalil |
|---|---|
| A hisobidagi v3, til va ovoz saqlandi. Bo‘sh B hisobi birinchi darajadan boshladi. Lokal xotiraga ataylab boshqa progress joylangan edi. | [Chaqiruvlar](QA-2.2.2/live/sdk-success-390/calls.json) · [Ikki hisob](QA-2.2.2/live/sdk-success-390/cloud.json) |
| Yozishda exception, false va rad etilgan Promise muvaffaqiyatsiz deb qaytdi. Lokal nusxaga yozilmadi. | [Ogohlantirish](QA-2.2.2/live/sdk-throw-390/not-saved.png) · [false](QA-2.2.2/live/sdk-false-390/calls.json) · [Promise](QA-2.2.2/live/sdk-reject-390/calls.json) |
| O‘qilmagan kalitga yozish va boshqa sessiya o‘zgartirgan checkpointni almashtirish rad etildi. Modul yo‘qolib qaytganida yangi o‘qishgacha yozish bloklandi. Rad etilgan yozuvdan so‘ng oldingi saqlov ochildi. | [Parallel o‘zgarish](QA-2.2.2/live/sdk-stale-390/calls.json) · [Saqlangan holat](QA-2.2.2/live/repeat-1/sdk-vanish-390/preserved.json) |
| O‘qish xatosi, modul yo‘qligi, init xatosi va skript kelmasligi bo‘sh kampaniya ochmadi. | [Qayta urinish](QA-2.2.2/live/sdk-read-error-390/retry.png) · [Skript yo‘q](QA-2.2.2/live/sdk-missing-script-390/retry.png) |

Haqiqiy portal, hisoblararo server sinxronlashuvi va reklama tarmog‘i sinalmadi. Natijalar lokal mock va mustaqil WebGL uchun.

## Darajalar va brauzer

[C# tekshiruvi](../Tests/BerryTray/Verify.cs) haqiqiy katalogdagi 10/10 rasmni yechdi. 16 rang, karta miqdori, yo‘l, rezervatsiya, beshta slot, navbat boshi va energiya tekshirildi. Tropical Parrot bitta band slot bilan ham yechildi.

[Playwright](../Tests/Web/check-campaign.cjs) darajalarni va kartalarni C# manbasidan o‘qiydi. 907 × 510 oynada bo‘sh saqlovdan odatiy bosishlar bilan quyidagi uchta daraja ketma-ket to‘liq o‘tildi. [Oraliq natijalar](QA-2.2.2/live/campaign-907/milestones.jsonl).

| Daraja | Yetkazilgan piksel | Karta | Saqlov |
|---|---:|---:|---|
| Juicy Watermelon | 322 | 15 | [Yakun](QA-2.2.2/live/campaign-907/complete-0.json) |
| Sweet Strawberry | 316 | 14 | [Yakun](QA-2.2.2/live/campaign-907/complete-1.json) |
| Berry Kitty | 784 | 34 | [Yakun](QA-2.2.2/live/campaign-907/complete-2.json) |

4–10-darajalar brauzerda oxirgi piksel oldidagi tayyor holatdan boshlandi. Yakun, keyingi rasmga o‘tish va [10/10 albom](QA-2.2.2/live/last-9-390/album.png) tekshirildi. Bu yettita daraja brauzerda to‘liq o‘ynalmadi.

- [320 × 568](QA-2.2.2/live/buttons-320/three-rows.png), [390 × 740](QA-2.2.2/live/menus-390/pause.png), [907 × 510](QA-2.2.2/live/buttons-907/promoted.png) oynalarda menyu, pauza, sozlamalar, qayta boshlash, til va boshqaruv o‘tdi. Uch qatorli oynada uchinchi qator pastdan qisman ko‘rinadi. Faqat yuqoridagi kartani yuborish mumkin.
- Berry Kitty’da [Yordam](QA-2.2.2/live/waiting-390/hint.png), [kutish](QA-2.2.2/live/waiting-390/waiting.png), [besh slot tiqilishi](QA-2.2.2/live/waiting-907/blocked.png) va [lokal mukofot](QA-2.2.2/live/waiting-390/reward.png) tekshirildi. Qayta yuklash energiyani ikkinchi marta kamaytirmadi.
- Juicy Watermelon’da 322-piksel topshirilgandagi jilo [mobil](QA-2.2.2/live/repeat-1/sheen-390/middle.png) va [keng](QA-2.2.2/live/sheen-907/middle.png) kadrlarda o‘lchandi. Maxsus vaqt sinovlari 321/322 holatidan boshlandi. Albom va keyingi rasm tugmalari jilo paytida ishladi. Kamroq animatsiya, albomdan qaytish va yangilashda jilo takrorlanmadi.
- Bitta himoyalangan Chrome 158.0.8127.108 jarayoni va alohida kontekstlar ishlatildi. Mobil o‘lchamlar sensorli emulyatsiya. Haqiqiy telefon, Edge va Safari tekshirilmadi.

## Qayta tekshiruvlar

Birinchi SDK uzilishi sinovida qayta ochilganda yaratilgan standart sozlamalar ham solishtirilgan. Takroriy sinov sozlamalar va yukli checkpointni uzilishdan avval saqladi. Mobil jilo tahlili avvalgi matn rangini qidirgan. Tekshiruv hozirgi to‘q ko‘k yozuvga moslandi. Ikkala holat qayta o‘tdi. Eski kalit sinovlari Unity boshlanishidan oldingi xesh bilan ham takrorlandi. Dastlabki natijalar saqlandi.

## Windows Security

Toshkent vaqti bilan 20:45:36 dan 20:59:44 gacha, yozuv chegaralari 285391 → 285402. Boshlanishida joriy hisobning oldingi 10 daqiqasida 4625 va 4740 sonlari 0/0 edi. Butun kuzatuvda barcha hisoblar bo‘yicha yangi hodisalar **0/0**. Yakuniy 10 daqiqa tekshiruvi ham 0/0.

[Kuzatuv](QA-2.2.2/live/security.jsonl) 1 834 marta o‘qildi. Oraliq medianasi 0,466 soniya, eng kattasi 0,722 soniya. Brauzer yopilgach ham kamida 10 soniya kuzatildi. [Yakunida](QA-2.2.2/live/result.json) faol sinov jarayoni qolmadi. [Sun’iy hodisa](QA-2.2.2/synthetic-event/result.json) va [jurnal uzilishi](QA-2.2.2/synthetic-loss/result.json) sinovlarida faqat sinov guruhi yopildi. Windows sozlamalari o‘zgartirilmadi.

## Paket va arxiv

[MosaicBurrow.Editor.BurrowBuild.Web](QA-2.2.2/unity.log) orqali yig‘ildi. ZIP hajmi **8 011 226 bayt**. SHA-256 `c714c2bac993a0be88a8f9cd0ef3760c35c9142c2e875029fe2d8fa0c6db8163`. [Paket tekshiruvida](QA-2.2.2/package-final.txt) manifestdagi 207 manba va 7 WebGL fayli tekshirildi. Lokal HTTP, disk va ZIP mos. Paketlash endi Unity va HTML versiyasini solishtiradi hamda versiya va Android kodini manifestga yozadi.

[1.8.0 ZIP](Release-1.8.0/PixelHunt-Web.zip), [manifest](Release-1.8.0/PixelHunt-manifest.json) va ochilgan eksport saqlandi. Eski paketni qayta yig‘masdan alohida portda ochish uchun repo ildizida `python Tools/preview_pixelhunt.py --port 8530 --directory Builds/Release-1.8.0/PixelHunt-Web` buyrug‘ini ishlating. Boshqa port brauzerda alohida saqlovga ega. [2.2.2 ni qayta tekshirish](../README.md#lokal-ishga-tushirish).
