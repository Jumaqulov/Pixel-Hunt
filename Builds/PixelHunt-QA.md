# PixelHunt 2.3.0

2026-yil 10-dekabr. Unity 6000.3.10f1, Android versiya kodi 11. WebGL sahifasida `productVersion: "2.3.0"`.

[O‘ynash](http://127.0.0.1:8523/?play=2.3.0) · [2.3.0 WebGL ZIP](PixelHunt-Web.zip) · [2.3.0 manifesti](PixelHunt-manifest.json) · [2.2.4 hisoboti](PixelHunt-2.2.4-QA.md)

**Regressiya to‘liq yakunlanmagan.** Yakuniy build’da 37 ta brauzer ssenariysidan 32 tasi o‘tdi. Sinov topshirish uchun Berry Kitty 549/784 pikseldaligida to‘xtatildi. [Qolgan beshta sinov va buyruq](PixelHunt-2.3.0-Handoff.md) · [Yakuniy build natijalari](QA-2.3.0/final/live/results.jsonl)

## Berry Kitty

Yashil qatlam to‘liq yig‘ilgach, sariq quti 12 pikselning 10 tasini olib kutadi. Shu ustundan chiqqan qizil qutini ikkinchi slotga yuborish sariqqa qolgan ikki piksel yo‘lini ochadi. C# sinovi bir vaqtda ko‘pi bilan bitta slotni band qilish orqali yetib boriladigan yettita qaror holatining barchasini tekshirdi. Ikki slotli yo‘l 784 pikselni yetkazdi. [Qoidalar natijasi](QA-2.3.0/rules.log)

Dastlabki build’da brauzer chumolilari bir vaqtda bir nechta pikselni band qilgani uchun kichik sariq quti uch pikselning hammasini yig‘ib yubordi. Yakuniy tartibda yashil qatlam to‘liq ochiladi va o‘sha hududdan sariqqa boradigan yo‘l piksel tashish ketma-ketligiga bog‘liq bo‘lmaydi. [Dastlabki urinish](QA-2.3.0/resumed/live/results.jsonl)

390 × 740 sensorli emulyatsiya va 907 × 510 oynada 137 piksel yetkazilgach sariq quti yuborildi. U 147 pikseldagi kutish holatida 2 pikselni qoldirdi. **Yordam** shu ustundagi qizil qutini ko‘rsatdi. Uni ikkinchi slotga yuborgach sariq chumolilar yana yo‘lga chiqdi va ikkala quti 181 pikselda bo‘shadi. [Kutish](QA-2.3.0/final/live/berry-opening-390/berry-yellow-waiting.png) · [Qizil quti yuborildi](QA-2.3.0/final/live/berry-opening-390/berry-red-selected.png) · [390 × 740 holatlar](QA-2.3.0/final/live/berry-opening-390/berry-dependency.json) · [907 × 510 holatlar](QA-2.3.0/final/live/campaign-907/berry-dependency.json)

## Tropical Parrot

Bir holatda birinchi va uchinchi ustunda ishlay oladigan ikkita qizil quti turadi. Birinchi ustundagisini yuborish o‘yinchini chiqishsiz qoldiradi. Uchinchi ustundagisi sariq qutini chiqaradi. Uni beshinchi slotga yuborish kutayotgan qutilarga yo‘l ochadi. C# sinovida ikkita turli yo‘l 1 024 pikselning hammasini yetkazdi. Ularda bir vaqtda eng ko‘pi bilan mos ravishda besh va uchta slot band bo‘ldi.

| Quti tanlash usuli | Natija |
|---|---|
| Chapdan birinchi tayyor quti | 180/1 024 pikselda besh slot band bo‘lib tiqildi |
| Hozir eng ko‘p pikselga yo‘li ochiq quti | 180/1 024 pikselda besh slot band bo‘lib tiqildi |
| Tayyor qutilardan tasodifiy tanlov | 24 ta sinovning 15 tasida slotlar tiqildi |

Har bir qarordan oldin ochiq yo‘ldagi barcha yetkazishlar tugatilgan. Tayyor quti qolmasa, simulyatsiya chapdagi birinchi ruxsatli qutini sinaydi. Teng qiymatda chapdagi quti tanlanadi. Tasodifiy sinovlarda `System.Random` 1 dan 24 gacha boshlang‘ich qiymatlar bilan ishlatildi. [Sinov kodi](../Tests/BerryTray/Verify.cs)

Oldingi 2.3.0 build’ida birinchi yo‘l 180/1 024 pikselda tiqildi, ikkinchi yo‘l esa 1 024/1 024 ga yetdi. Yakuniy paketda ikkala brauzer ssenariysi davom ettirish ro‘yxatida. [Tiqilish holati](QA-2.3.0/resumed/live/repeat-1/parrot-trap-390/loss.json) · [To‘liq yechim](QA-2.3.0/resumed/live/repeat-1/parrot-escape-390/trace.json)

## Saqlov

Rasmlar, qutilarning rang va hajmlari hamda quti identifikatorlari tasdiqlandi. Berry Kitty va Tropical Parrot’dagi qutilarning ustunlar bo‘yicha tartibi yangilandi. 2.2.4 ma’lumotlaridan tuzilgan faol doskalar brauzerda avvalgi tartibda ochildi. Har ikkala holatda piksel yetkazildi va yangilangandan keyin saqlov o‘sha joydan davom etdi. Darajani qayta boshlash 2.3.0 dagi tartibni qo‘llaydi. [2.2.4 sinov namunasi](../Tests/Web/v3-2.2.4-deals.json) · [Berry Kitty](QA-2.3.0/final/live/v3-2.2.4-level-3-390/previous-and-resumed.json) · [Tropical Parrot](QA-2.3.0/final/live/v3-2.2.4-level-10-390/previous-and-resumed.json)

## Windows Security

Yakuniy sinov 07:50:07 dan 08:04:44 gacha kuzatildi. Toshkent vaqti. Yangi 4625 va 4740 qaydlari **0/0**. Sinov to‘xtatilgach, kuzatuvchi barcha sinov jarayonlari yopilganini qayd etdi. Windows sozlamalariga tegilmadi. [Kuzatuv natijasi](QA-2.3.0/final/live/result.json)

## Paket

ZIP hajmi **8 011 584 bayt**. SHA-256 `8f9a960490202a480b7bf1e5ab5b1e9f3e27a67157db270750802227d9758dd5`. 207 manba fayli va 7 WebGL fayli tekshirildi. Lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [Unity build jurnali](QA-2.3.0/unity-final.log) · [2.2.4 ZIP arxivi](Release-2.2.4/PixelHunt-Web.zip)
