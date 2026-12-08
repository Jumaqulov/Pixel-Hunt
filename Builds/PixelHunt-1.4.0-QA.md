# PixelHunt 1.4.0 · Musiqa va effektlar

[Lokal o‘yin](http://127.0.0.1:8528/?play=1.4.0) · [WebGL ZIP](Release-1.4.0/PixelHunt-Web.zip) · [Manifest](Release-1.4.0/PixelHunt-manifest.json) · [Oldingi versiya](PixelHunt-1.3.0-QA.md)

1.4.0 arxivini `python Tools/preview_pixelhunt.py --directory Builds/Release-1.4.0/PixelHunt-Web --port 8528` orqali oching.

## Ovozlar

| Yozuv | Qachon eshitiladi |
|---|---|
| [Maple Walk](../Unity3D/Assets/Burrow/Resources/Sound/MapleWalk.wav) | Ilk bosishdan keyin boshlanadigan 38,4 soniyalik fon kuyi. Tezlik 2× bo‘lsa ham kuy o‘z tempida qoladi. |
| [Pikselni olish](../Unity3D/Assets/Burrow/Resources/Sound/Lift.wav) | Piksel doskadan chumoliga o‘tganda qisqa ko‘tariluvchi tovush. |
| [Uyaga yetkazish](../Unity3D/Assets/Burrow/Resources/Sound/Nest.wav) | Hisob oshgan paytda pastroq, ikki notali tovush. |
| [Otkritka](../Unity3D/Assets/Burrow/Resources/Sound/Postcard.wav) | Oxirgi piksel topshirilganda qisqa yakun kuyi. Fon musiqasi shu paytda pasayadi. |

Kuy va effektlar PixelHunt uchun [ushbu skriptda](../Tools/make_audio.py) yaratildi. NumPy o‘rnatilgan muhitda `python Tools/make_audio.py` manba WAV fayllarini qayta yaratadi. Bir nechta chumoli bir vaqtda kelganda effektlarning balandligi pasayadi. Saqlovdan tiklanayotgan yuk uchun olish effekti takrorlanmaydi.

## Sozlamalar

Musiqa dastlab 50%, effektlar 75%. Har birini + va − bilan 25 foizlik qadamda sozlash mumkin. Foizni bosish ovozni o‘chiradi. O‘chiq tugmasi oldingi balandlikni qaytaradi. Effektlar balandligini oshirish yoki yoqish namuna tovushini ijro etadi. Tanlovlar kampaniyadan alohida saqlanadi. Eski sozlamadagi tezlik va animatsiya tanlovi saqlanadi.

[320 × 568](Sound/320-settings.png) · [390 × 740](Sound/390-settings.png) · [907 × 510](Sound/907-settings.png)

## Tekshiruv

- Chrome’da [ovoz sinovi](../Tests/Web/check-sound.cjs) Web Audio chiqishidagi signalni o‘lchadi. Musiqa balandligi o‘zgardi, o‘chirilganda signal nolga tushdi va yoqilganda qaytdi. Kuy birinchi aylanishdan keyin ham yangradi.
- Candy Heart’da effektlar o‘chirilganda yetkazish jim o‘tdi. So‘ng oxirgi bitta piksel qolgan sinov holatida musiqa o‘chirildi. Haqiqiy yurishda olish, yetkazish va yakun tovushlarining o‘lchangan eng yuqori amplitudalari mos ravishda 0,178, 0,268 va 0,425 bo‘ldi. Yakun kuyi sahifani yangilaganda takrorlanmadi.
- [Menyu sinovi](../Tests/Web/check-menus.cjs) uch o‘lchamda o‘tdi. Alohida ovoz tanlovlari, pauza, qayta boshlash va saqlov tekshirildi. [Eski saqlovni tiklash](../Tests/Web/check-menu-upgrade.cjs) va oltita darajaning C# qoidalar sinovi ham o‘tdi.
- Edge brauzerida 390 × 740 sensorli emulyatsiyada Candy Heart boshidan otkritkagacha tugatildi. Yuk bilan qayta yuklash va Sunny Daisy darajasiga o‘tish ishladi.
- ZIP hajmi 7 010 607 bayt. Manifestdagi 153 ta Unity manba fayli va 6 ta WebGL fayli tekshirildi. ZIP, lokal eksport va serverdagi fayllar mos.
- Telefon oynalari emulyatsiya qilindi. Haqiqiy telefon karnayi, Safari va CrazyGames platformasi sinovdan o‘tkazilmadi. Signal o‘lchovi tovushning turli karnaylarda qanday eshitilishini baholamaydi.

Lokal server ishlayotganida loyiha papkasidan `node Tests/Web/check-sound.cjs` va `node Tests/Web/check-menus.cjs` buyruqlarini ishga tushiring. Node uchun Playwright va Chrome kerak. Paket boshqa joyda bo‘lsa, PLAYWRIGHT_PATH orqali yo‘lini bering.
