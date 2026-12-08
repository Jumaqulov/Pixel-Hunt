# PixelHunt 1.6.1 · Slot belgilari va kartani oldindan ko‘rish

[Lokal o‘yin](http://127.0.0.1:8523/) · [Lokal ZIP](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [1.6.0 hisoboti](PixelHunt-1.6.0-QA.md)

2026-yil 8-dekabr. Unity 6000.3.10f1 WebGL eksporti. Sinovlar Chrome’da alohida brauzer profillarida o‘tkazildi. 390 × 740 oynada sensorli kiritish emulyatsiya qilindi. 907 × 510 oynada sichqoncha va klaviatura ishlatildi.

Kadrlar lokal `Builds/Controls` papkasida saqlanadi. Git’dan yangi nusxa olgan bo‘lsangiz, pastdagi brauzer sinovlari bu havolalar va shakl testi uchun kadrlarni qayta yaratadi.

## 1. Slot belgilari

**Uch nuqta** chumoli navbatda, yo‘lda yoki jo‘nashi uchun nishon borligini bildiradi. **Qumsoat** kartada qoldiq borligini va shu rangga yo‘l ochilishini kutayotganini bildiradi. Har slot o‘z holatini alohida hisoblaydi.

Sunny Daisy’da «Kamroq animatsiya» sozlamasi o‘yin menyusidan yoqildi. Sariq karta ikki piksel yetkazgach, 9 qoldiq bilan qumsoatga o‘tdi. Oq karta ishlayotganda ikkala belgi yonma-yon ko‘rindi. Oq chumolilar yo‘l ochgach, sariq slot o‘zi qayta faollashdi. Ikkala sinovda bu payt hisob 13/90 edi. Keyingi sariq piksel ham yetkazildi.

| Kadr | Sensorli 390 × 740 | Ish stoli 907 × 510 |
|---|---|---|
| Kamroq animatsiya | [Sozlama](Controls/390-daisy-reduced.png) | [Sozlama](Controls/907-daisy-reduced.png) |
| Sariq ishlayapti | [Uch nuqta](Controls/390-daisy-working.png) | [Uch nuqta](Controls/907-daisy-working.png) |
| Sariq yo‘l kutmoqda | [Qumsoat](Controls/390-daisy-nine-waiting.png) | [Qumsoat](Controls/907-daisy-nine-waiting.png) |
| Sariq kutmoqda, oq ishlayapti | [Ikkala belgi](Controls/390-daisy-mixed.png) | [Ikkala belgi](Controls/907-daisy-mixed.png) |
| Yo‘l ochildi | [Sariq yana faol](Controls/390-daisy-resumed.png) | [Sariq yana faol](Controls/907-daisy-resumed.png) |

[Shakl testi](../Tests/Web/check-slot-badges.py) sakkiz kadrda belgilarning yorug‘ va to‘q qismlarini tekshiradi. Uchta alohida nuqta va o‘rtasi ingichka qumsoat rangsiz ham ajraldi.

Star Rocket 66/480 da to‘xtaganda Yordam pushti 5 qoldig‘ini 1, ko‘k 38 kartasini 2 bilan belgiladi. Pushti qaytarilgach, yoritish ko‘k kartaning yangi qatoriga ko‘chdi. Uni yuborish hisobni oshirdi.

- 390 × 740 · [Yordam](Controls/390-rocket-return.png) · [Ko‘chgan karta](Controls/390-rocket-shift.png) · [Davomi](Controls/390-rocket-resumed.png)
- 907 × 510 · [Yordam](Controls/907-rocket-return.png) · [Ko‘chgan karta](Controls/907-rocket-shift.png) · [Davomi](Controls/907-rocket-resumed.png)

## 2. Xavfsiz uzoq bosish

450 ms dan qisqa bosish kartani yuboradi. Kamida 450 ms ushlash sig‘im, hozir ochiq nishonlar va kutish sababini ko‘rsatadi. O‘yin tezligi bu vaqtni o‘zgartirmaydi. Karta ustida qo‘yib yuborgach izoh yana 1,6 soniya ko‘rinadi. Shu zahoti alohida qisqa bosish mumkin.

Eski 1.6.0 da yangi sensorli test xatoni takrorladi. Barmoq ko‘tarilganda karta yuborilgan edi. 1.6.1 da ikkala oynada ham sariq karta bir soniyadan ortiq ushlanganda 11 sig‘im va 2 ochiq piksel ko‘rindi. Qo‘yib yuborilgach, karta joyida va ikkala slot bo‘sh qoldi. Keyingi qisqa bosish kartani yubordi.

| Amal | Sensorli 390 × 740 | Ish stoli 907 × 510 |
|---|---|---|
| Ushlab turish | [Izoh](Controls/390-daisy-preview.png) | [Izoh](Controls/907-daisy-preview.png) |
| Shu kartada qo‘yib yuborish | [Bo‘sh slotlar](Controls/390-daisy-released.png) | [Bo‘sh slotlar](Controls/907-daisy-released.png) |

Boshqa karta ustida qo‘yib yuborish va pauza ochish amalni bekor qildi. Sariq karta to‘xtaganidan keyin oq kartani uzoq bosishdan avvalgi va keyingi saqlov to‘liq solishtirildi. Karta tartibi, slotlar, band nishonlar va bekor qilish yozuvi o‘zgarmadi. Ish stolida 2 tugmasi oq kartani yubordi.

Candy Heart’da chegara atrofida qo‘shimcha sinov o‘tkazildi. Avtomatlashtirish vositasida bosishdan keyingi kutish vaqti o‘lchandi. Sensorli oynada 301 ms, ish stolida 304 ms kutib qo‘yib yuborilganda karta jo‘nadi. Mos ravishda 550 va 555 ms kutganda saqlov o‘zgarmadi. Bu o‘lchovlar qurilma kiritish kechikishini o‘lchamaydi.

## Tekshirish

[Qoidalar testi](../Tests/BerryTray/Verify.cs) yetti rasmni yechdi. Navbatdagi, nishonga ketayotgan va qaytayotgan chumolilar, ikki safar orasidagi faol slot hamda yangi yo‘l ochilishi alohida tekshirildi.

Brauzerda Sunny Daisy, Star Rocket, Ruby Cap, yurish qolmagan holat va navbatni tiklash sinovlari ikkala o‘lchamda o‘tdi. Menyu va tugmalar sinovlari qo‘shimcha 320 × 568 oynada ham o‘tdi.

Eski saqlovlarni ko‘chirish, klaviatura, qaytarish va ovoz sinovlari ham o‘tdi. Ovoz testining birinchi urinishida eski sahifa yakuniy piksel namunasini qayta yozdi. Test namunani yangi sahifaga o‘rnatadigan qilib tuzatildi. Qayta sinovda olish, topshirish, daraja yakuni va musiqa takrorlanishi tekshirildi.

[Lokal server](../README.md) ishlayotganda quyidagi buyruqlardan foydalaning. Brauzer testlari Chrome va Playwright, kadrlar testi Python va Pillow talab qiladi. PIXELHUNT_TEST_OUTPUT ni yangi papkaga yo‘naltirsangiz, shakl testiga ham shu papkani argument qilib bering.

~~~powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
$env:PIXELHUNT_TEST_OUTPUT = Join-Path $PWD "Builds/Controls"
node Tests/Web/check-rules.cjs

node Tests/Web/check-buttons.cjs
node Tests/Web/check-menus.cjs
node Tests/Web/check-update.cjs
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-sound.cjs
python -B Tests/Web/check-slot-badges.py
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
~~~

ZIP hajmi 7 020 049 bayt. Tekshiruv 157 ta manba fayli va oltita WebGL faylini qamradi. Eski eksport, ZIP va manifest lokal `Builds/Release-1.6.0` papkasida saqlandi.

Sinovlar maqsadli darajalardan boshlandi. Haqiqiy telefon, Safari va CrazyGames muhiti tekshirilmadi. Build lokal qoldi.
