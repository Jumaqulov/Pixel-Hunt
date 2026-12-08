# PixelHunt 1.5.0 · Bosiladigan 3D tugmalar

[Arxivdagi o‘yinni ochish](http://127.0.0.1:8529/?play=1.5.0) · [11 soniyalik video](Buttons/press.mp4) · [WebGL ZIP](Release-1.5.0/PixelHunt-Web.zip) · [Oldingi 1.4.0](PixelHunt-1.4.0-QA.md)

Arxiv serverini loyiha papkasidan `python Tools/preview_pixelhunt.py --directory Builds/Release-1.5.0/PixelHunt-Web --port 8529` bilan ishga tushiring.

## Tugmalar qanday ishlaydi

Tugmaning tagligi joyida qoladi. Ustki qismi belgi va yozuv bilan birga pastga tushadi. Yon devor qisqaradi va soya kichrayadi. Barmoqni chetga surib qo‘yib yuborsangiz, amal bekor bo‘ladi. Kamroq animatsiya yoqilsa, tugma tebranmasdan qaytadi.

[Menyu va doska uchun umumiy 3D model](../Unity3D/Assets/Burrow/EnamelKey.cs) turli kengliklarda yumaloq burchaklarni saqlaydi. [Emal shaderi](../Unity3D/Assets/Burrow/Resources/EnamelKey.shader) qirralar va jiloni chizadi. Tegish maydoni tugma bilan siljimaydi. Yopiq rang kartalarida qulf va sababni ko‘rish imkoniyati saqlandi. Hali ochilmagan otkritkalar bosilmaydi.

## WebGL kadrlari

| Ekran | Bosh menyu | Bosilganda | Sozlamalar | Doska | Pauza | Albom |
|---|---|---|---|---|---|---|
| 320 × 568 | [Ochish](Buttons/320-home.png) | [Bosish](Buttons/320-held.png) | [Sozlash](Buttons/320-settings.png) | [Kartalar](Buttons/320-board.png) | [Pauza](Buttons/320-pause.png) | [Albom](Buttons/320-album.png) |
| 390 × 740 | [Ochish](Buttons/390-home.png) | [Bosish](Buttons/390-held.png) | [Sozlash](Buttons/390-settings.png) | [Kartalar](Buttons/390-board.png) | [Pauza](Buttons/390-pause.png) | [Albom](Buttons/390-album.png) |
| 907 × 510 | [Ochish](Buttons/907-home.png) | [Bosish](Buttons/907-held.png) | [Sozlash](Buttons/907-settings.png) | [Kartalar](Buttons/907-board.png) | [Pauza](Buttons/907-pause.png) | [Albom](Buttons/907-album.png) |

[Kartani bosish](Buttons/390-card-held.png) · [Yordam](Buttons/390-tool-held.png) · [Ovoz](Buttons/390-volume-held.png) · [Qayta boshlash](Buttons/390-restart.png) · [Daraja yakuni](Buttons/390-complete.png) · [Otkritkani bosish](Buttons/390-postcard-held.png) · [Enter](Buttons/907-keyboard-held.png)

## Sinov natijalari

- Chrome’da uchala o‘lchamda bosish, ushlab turish, chetga surib bekor qilish, sozlamalar, pauza, qayta boshlash tasdig‘i, Albom va Keyingi rasm ishladi. Otkritka tugmalarini takroriy tekshirishda oxirgi bitta piksel qolgan saqlov ishlatildi.
- O‘ynash yozuvining pastga siljishi kadrlardan o‘lchandi. 320 px oynada 8,73 px, 390 px oynada 10,10 px, 907 px oynada 10,98 px. Enter va sichqoncha bir xil natija berdi.
- [Berry Swirl mobil](Buttons/390-berry.png) va [ish stoli](Buttons/907-berry.png) kadrlarida band slotlar, rang belgilari va Yordam ko‘rindi.
- Oltita darajaning C# qoidalari, saqlovni tiklash, 1× va 2× tezlik, musiqa hamda uchta ovoz effekti sinovdan o‘tdi. Video bevosita o‘yin oynasidan ovozsiz yozilgan.
- ZIP 7 015 738 bayt. 157 ta manba va oltita WebGL fayli [manifest](Release-1.5.0/PixelHunt-manifest.json) bilan tekshirildi. Server va ZIP fayllari mos.
- Telefon o‘lchamlari brauzerda emulyatsiya qilindi. Haqiqiy Android, iPhone, Safari va CrazyGames sayti tekshirilmadi. Berry Swirl to‘liq qayta o‘ynalmadi.

## Takrorlash

Lokal serverni [loyiha yo‘riqnomasi](../README.md) bo‘yicha ishga tushiring. Brauzer sinovlari Chrome va Playwright, siljish o‘lchovi Python va Pillow talab qiladi. Yangi kadrlarni alohida papkaga yozish uchun PIXELHUNT_BUTTON_OUTPUT ni belgilang.

~~~powershell
node Tests/Web/check-buttons.cjs
python -B Tests/Web/check-button-travel.py
node Tests/Web/check-menus.cjs
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-sound.cjs
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
~~~
