# PixelHunt 2.2.3

2026-yil 9-dekabr. Unity 6000.3.10f1, Android versiya kodi 9. WebGL sahifasida `productVersion` qiymati `2.2.3`.

[O‘ynash](http://127.0.0.1:8523/) · [WebGL ZIP](Release-2.2.3/PixelHunt-Web.zip) · [Manifest](Release-2.2.3/PixelHunt-manifest.json) · [2.2.2 hisoboti](PixelHunt-2.2.2-QA.md)

**34 ta tekshiruv o‘tdi.** Playwright’da 32 ta brauzer ssenariysi, C# qoidalari va paket mosligi tekshirildi. [Natijalar](QA-2.2.3/recheck/live/results.jsonl)

## Energiya va reklama

- Energiya 0/5 bo‘lganda **Bepul urinish** +1 energiya beradi. SDK reklama taklif qilsa, muvaffaqiyatli yakunlangan reklama +2 energiya beradi.
- So‘rovga 15 soniya javob kelmasa, kutish oynasi yopiladi. Reklama boshlanganidan keyin yakun javobi 120 soniyagacha kutiladi. Kechikkan yoki takrorlangan javob bonus bermaydi. Darajalar orasidagi reklama javobsiz qolsa, keyingi rasm ochiladi.
- Lokal SDK mock’da reklamaning rad etilishi, ikkala vaqt chegarasi, muvaffaqiyatli yakun va takroriy javob sinovdan o‘tdi. Boshlangan reklamadan 120 soniyada javob kelmaganda bepul urinish ochildi va keyin kelgan javob balansni o‘zgartirmadi. [So‘rov paytidagi kadr](QA-2.2.3/recheck/live/energy-ad-watchdog-390/request-in-flight.png) · [120 soniyadan keyin](QA-2.2.3/recheck/live/started-ad-watchdog-390/timed-out.png)

## Quti va slot belgilari

Oldingi qatordagi qutida kichik raqam hozir olib ketish mumkin bo‘lgan piksellarni ko‘rsatadi. 0 bo‘lsa, yuborilgan quti yo‘l ochilishini kutadi. Besh slot band bo‘lsa, **Yordam** o‘yinchiga slot bo‘shashini kutishni aytadi. [Ochiq piksellar soni](QA-2.2.3/recheck/live/full-slot-hint-390/open-pixel-counts.png) · [0 belgisi](QA-2.2.3/recheck/live/waiting-390/before-hint.png) · [Besh slot band payti](QA-2.2.3/recheck/live/full-slot-hint-390/wait-for-free-slot.png)

## Doska va energiya saqlovi

Faol doska, energiya va energiya yechilgani haqidagi belgi bitta yozuvda saqlanadi. Brauzer sinovida mag‘lubiyat balansni 3 dan 2 ga tushirdi. Qayta boshlash yozuvi ataylab rad etildi. Sahifa qayta yuklanganda balans 2 da qoldi. Yozish tiklangach, navbatdagi haqiqiy mag‘lubiyatda balans 1 ga tushdi. [Holat qiymatlari](QA-2.2.3/recheck/live/energy-atomic-390/loss-and-restart.json) · [Saqlash ogohlantirishi](QA-2.2.3/recheck/live/energy-atomic-390/restart-write-rejected.png)

Dastlabki build eski saqlovdagi 3/5 energiyani 5/5 ga tiklagani aniqlandi. Unity yo‘q maydon uchun `version: 0` obyektini yaratgan. Bunday saqlovlarda avvalgi energiya kaliti o‘qiladigan qilib tuzatildi. Yakuniy build’da v1 va v2 saqlovlari, v3 importi hamda yaroqsiz saqlov sinovdan o‘tdi. [Dastlabki urinish](QA-2.2.3/live/results.jsonl) · [Yangi build natijalari](QA-2.2.3/recheck/live/results.jsonl)

## C# va brauzer regressiyasi

C# sinovi 10 ta rasmning hammasini yechdi. 16 rang, yuklar rezervatsiyasi, beshta slot, quti navbati va energiya qoidalari tekshirildi. Tropical Parrot bitta band slot bilan ham yechildi. [Konsol](QA-2.2.3/recheck/live/run.log)

Chrome 158.0.8127.108 da 320 × 568, 390 × 740 va 907 × 510 o‘lchamlarda menyu, sozlamalar, pauza va boshqaruv ishladi. O‘zbek, ingliz va rus tillari, Juicy Watermelon otkritkasining bir martalik jilosi hamda **Kamroq animatsiya** sinovdan o‘tdi. [Mobil jilo](QA-2.2.3/recheck/live/sheen-390/middle.png) · [Keng oynadagi jilo](QA-2.2.3/recheck/live/sheen-907/middle.png)

SDK saqlov sinovlari hisob almashishi, muvaffaqiyatsiz o‘qish va yozish, seans o‘zgarishi hamda SDK uzilishini qamrab oldi. [SDK mock natijalari](QA-2.2.3/recheck/live/results.jsonl)

Brauzer bo‘sh saqlovdan boshladi. Juicy Watermelon, Sweet Strawberry va Berry Kitty odatiy boshqaruv bilan to‘liq o‘tildi. Jami 1 422 piksel yetkazildi. [Kampaniya natijalari](QA-2.2.3/recheck/live/campaign-907/milestones.jsonl)

4–10-darajalar oxirgi piksel oldidagi holatdan tekshirildi. Otkritkalar ochildi, keyingi rasmga o‘tish va qayta yuklangandan keyingi kolleksiya ishladi. [10/10 albom](QA-2.2.3/recheck/live/last-9-390/album.png)

Mobil sinovlar sensorli emulyatsiyada, SDK sinovlari lokal mock bilan bajarildi. Haqiqiy telefon va CrazyGames portalida tekshiruv o‘tkazilmadi.

## Windows Security

Yakuniy o‘yin sinovi Toshkent vaqti bilan 23:26:11 dan 23:41:39 gacha kuzatildi. Jurnal 1 998 marta o‘qildi, 4625 va 4740 hodisalari bo‘yicha yangi qaydlar **0/0**. Yakunda barcha sinov jarayonlari yopildi. Windows sozlamalariga tegilmadi. [Kuzatuv yakuni](QA-2.2.3/recheck/live/result.json) · [Jurnal o‘qishlari](QA-2.2.3/recheck/live/security.jsonl)

Sun’iy 4625 va jurnal signali uzilishi bilan o‘tkazilgan ikkala tekshiruvda kuzatuvchi sinov jarayonlarini to‘xtatdi. [Sun’iy hodisa](QA-2.2.3/recheck/synthetic-event/result.json) · [Signal uzilishi](QA-2.2.3/recheck/synthetic-loss/result.json)

## Paket

[Unity build](QA-2.2.3/recheck/unity.log) yakunlandi. ZIP hajmi **8 012 500 bayt**. SHA-256 `aacdfdf662d8e8ba834f22cfca8b29cba9a7478d596ad6bb0d8eafe3af3b0221`. Paket tekshiruvi 207 manba va 7 WebGL faylini tekshirdi. Lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [Oldingi 2.2.2 ZIP](Release-2.2.2/PixelHunt-Web.zip)
