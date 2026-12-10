# PixelHunt 2.3.0

2026-yil 10-dekabr. Unity 6000.3.10f1, Android versiya kodi 11. WebGL sahifasida `productVersion: "2.3.0"`.

[O‘ynash](http://127.0.0.1:8523/?play=2.3.0) · [2.3.0 WebGL ZIP](PixelHunt-Web.zip) · [2.3.0 manifesti](PixelHunt-manifest.json) · [2.2.4 hisoboti](PixelHunt-2.2.4-QA.md)

**Regressiya yakunlandi (37/37).** Avvalgi 32 ta brauzer ssenariysi (`QA-2.3.0/final/live/results.jsonl`) ustiga qolgan beshta ssenariy (`campaign`, `endings`, `tropical-trap`, `tropical-win`, `energy-started`), C# qoidalari, karta identifikatorlari va paket tekshiruvi lokal yig‘ilgan 2.3.0 buildda to‘liq o‘tdi. [Davom ettirish natijalari](QA-2.3.0/continuation/live/results.jsonl) · [Yakuniy hisobot qaydlari](PixelHunt-2.3.0-Handoff.md)

## Berry Kitty

Yashil qatlam to‘liq yig‘ilgach, sariq quti 12 pikselning 10 tasini olib kutadi. Shu ustundan chiqqan qizil qutini ikkinchi slotga yuborish sariqqa qolgan ikki piksel yo‘lini ochadi. C# sinovi bir vaqtda ko‘pi bilan bitta slotni band qilish orqali yetib boriladigan yettita qaror holatining barchasini tekshirdi. Ikki slotli yo‘l 784 pikselni yetkazdi. [Qoidalar natijasi](QA-2.3.0/rules.log)

Dastlabki build’da brauzer chumolilari bir vaqtda bir nechta pikselni band qilgani uchun kichik sariq quti uch pikselning hammasini yig‘ib yubordi. Yakuniy tartibda yashil qatlam to‘liq ochiladi va o‘sha hududdan sariqqa boradigan yo‘l piksel tashish ketma-ketligiga bog‘liq bo‘lmaydi. [Dastlabki urinish](QA-2.3.0/resumed/live/results.jsonl)

390 × 740 sensorli emulyatsiya va 907 × 510 oynada 137 piksel yetkazilgach sariq quti yuborildi. U 147 pikseldagi kutish holatida 2 pikselni qoldirdi. **Yordam** shu ustundagi qizil qutini ko‘rsatdi. Uni ikkinchi slotga yuborgach sariq chumolilar yana yo‘lga chiqdi va ikkala quti 181 pikselda bo‘shadi. Yakuniy davom ettirishda (`campaign`) Juicy Watermelon (322/322), Sweet Strawberry (316/316) va Berry Kitty (784/784, ko‘pi bilan 2 slot band holda) hamda `endings` (4–10-daraja yakunlari va 10/10 albom) to‘liq o‘tdi. [Kutish](QA-2.3.0/final/live/berry-opening-390/berry-yellow-waiting.png) · [Berry Kitty yakuni](QA-2.3.0/continuation/live/campaign-907/complete-2.png) · [10/10 albom](QA-2.3.0/continuation/live/last-9-390/album.png)

## Tropical Parrot

Bir holatda birinchi va uchinchi ustunda ishlay oladigan ikkita qizil quti turadi. Birinchi ustundagisini yuborish o‘yinchini chiqishsiz qoldiradi. Uchinchi ustundagisi sariq qutini chiqaradi. Uni beshinchi slotga yuborish kutayotgan qutilarga yo‘l ochadi. C# sinovida ikkita turli yo‘l 1 024 pikselning hammasini yetkazdi. Ularda bir vaqtda eng ko‘pi bilan mos ravishda besh va uchta slot band bo‘ldi.

| Quti tanlash usuli | Natija |
|---|---|
| Chapdan birinchi tayyor quti | 180/1 024 pikselda besh slot band bo‘lib tiqildi |
| Hozir eng ko‘p pikselga yo‘li ochiq quti | 180/1 024 pikselda besh slot band bo‘lib tiqildi |
| Tayyor qutilardan tasodifiy tanlov | 24 ta sinovning 15 tasida slotlar tiqildi |

Har bir qarordan oldin ochiq yo‘ldagi barcha yetkazishlar tugatilgan. Tayyor quti qolmasa, simulyatsiya chapdagi birinchi ruxsatli qutini sinaydi. Teng qiymatda chapdagi quti tanlanadi. Tasodifiy sinovlarda `System.Random` 1 dan 24 gacha boshlang‘ich qiymatlar bilan ishlatildi. [Sinov kodi](../Tests/BerryTray/Verify.cs)

Yakuniy 2.3.0 build’ida `tropical-trap` 180/1 024 pikselda beshta slotni band qilib energiyani 5 dan 4 ga tushirdi, `tropical-win` esa 1 024/1 024 piksel bilan 10/10 albomni yakunladi (`parrot-escape 390 740 PASS`). Shu bilan birga `energy-started` sinovi reklama boshlanganidan keyingi 121 soniyalik taymer, bepul `+1` urinish va kechikkan `adFinished` javobini rad etishni tasdiqladi (`started-ad-watchdog 390 740 PASS`). [Tiqilish holati](QA-2.3.0/continuation/live/parrot-trap-390/no-moves.png) · [To‘liq yechim](QA-2.3.0/continuation/live/parrot-escape-390/trace-complete.png)

## Saqlov

Rasmlar, qutilarning rang va hajmlari hamda quti identifikatorlari tasdiqlandi. Berry Kitty va Tropical Parrot’dagi qutilarning ustunlar bo‘yicha tartibi yangilandi. 2.2.4 ma’lumotlaridan tuzilgan faol doskalar brauzerda avvalgi tartibda ochildi. Har ikkala holatda piksel yetkazildi va yangilangandan keyin saqlov o‘sha joydan davom etdi. Darajani qayta boshlash 2.3.0 dagi tartibni qo‘llaydi. [2.2.4 sinov namunasi](../Tests/Web/v3-2.2.4-deals.json) · [Berry Kitty](QA-2.3.0/final/live/v3-2.2.4-level-3-390/previous-and-resumed.json) · [Tropical Parrot](QA-2.3.0/final/live/v3-2.2.4-level-10-390/previous-and-resumed.json)

## Windows Security

Dastlabki 32 ssenariy 07:50:07 dan 08:04:44 gacha, qolgan 5 ssenariy esa **09:59:17 dan 10:24:58 gacha** (Toshkent vaqti, `3 232` o‘qish, yozuv chegarasi `2721213 → 2721610`) kuzatildi. Har ikkala bosqichda ham yangi `4625` va `4740` qaydlari **0/0**, sun’iy `synthetic-event` va `synthetic-loss` nazoratlari `verified: true` hamda yakunda faol sinov jarayonlari `activeAfter: 0` bo‘ldi. Windows sozlamalariga tegilmadi. [Davom ettirish kuzatuvi](QA-2.3.0/continuation/live/result.json) · [Dastlabki kuzatuv](QA-2.3.0/final/live/result.json)

## Paket

Lokal qayta yig‘ilgan WebGL 2.3.0 paketi hajmi **8 012 315 bayt**, SHA-256 `ba5cffc92cc6791195ee74ab041ee13d84670db6041d0f5d198eacd44d3b2952`. `package_pixelhunt.py --check --url http://127.0.0.1:8523` orqali **207** manba fayli va **7** WebGL fayli tekshirildi — lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [2.2.4 ZIP arxivi](Release-2.2.4/PixelHunt-Web.zip)
