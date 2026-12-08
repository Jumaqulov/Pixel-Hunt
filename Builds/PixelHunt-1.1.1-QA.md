# PixelHunt 1.1.1

[WebGL ZIP](Visual/before/PixelHunt-Web.zip) · [Fayllar nazorat yig‘indilari](Visual/before/PixelHunt-manifest.json) · [Oldingi build](QA-1.1.1/old/PixelHunt-Web.zip)

[1.1.1 ni ochish](http://127.0.0.1:8525/?play=1.1.1) uchun loyiha papkasida `python Tools/preview_pixelhunt.py --port 8525 --directory Builds/Visual/before/PixelHunt-Web` buyrug‘ini ishlating. Eski natijani ko‘rish uchun avvalgi brauzer profili va aynan shu manzil hamda portdan foydalaning. ZIP ichidagi fayllar gzip va WebAssembly sarlavhalarini beradigan HTTP server orqali ochiladi. Tashqi platformaga yuklanmagan.

## 1. Darajalar va temp

| Rasm | Piksel | Karta | Joy | Faol chumoli limiti | Jo‘nash oralig‘i, s | Yurish tezligi, birlik/s |
|---|---:|---:|---:|---:|---:|---:|
| Candy Heart | 49 | 3 | 2 | 12 | 0,32 | 1,55 |
| Sunny Daisy | 90 | 6 | 2 | 12 | 0,32 | 1,55 |
| Moon Cat | 132 | 9 | 3 | 12 | 0,32 | 1,55 |
| [Coral Fish](QA-1.1.1/desktop-level-4-hint.png) | 272 | 11 | 3 | 16 | 0,23 | 1,72 |
| [Star Rocket](QA-1.1.1/desktop-level-5-hint.png) | 480 | 19 | 3 | 20 | 0,17 | 1,90 |
| [Berry Swirl](QA-1.1.1/new-half.png) | 1 584 | 70 | 5 | 24 | 0,12 | 2,10 |

Baliqning konturiga yon chetdagi suv rangidan yo‘l ochiladi. Raketada uchala joyni yulduz ranglariga berib yuborsangiz, ichkaridagi piksellarga yo‘l yopiq qolishi mumkin. Takroriy osmon rangiga joy qoldiring yoki band kartani bosib qolgan qismini qaytaring. O‘yinchi kartalarni tanlaydi. Har chumoli bitta mos piksel tashiydi.

### Berry Swirl brauzer o‘lchovi

| Chrome, 2× | 1.1.0 | 1.1.1 |
|---|---:|---:|
| Birinchi kartadan oxirgi yetkazishgacha | 12:47,42 | 4:47,90 |
| Birinchi va oxirgi jo‘nash oralig‘i | 759,59 s | 282,66 s |
| Chumolilar limiti to‘lgan vaqt ulushi | 93,5% | 87,5% |

Umumiy vaqt **479,53 soniyaga (62,5%)** qisqardi.

[Eski o‘lchov](QA-1.1.1/old-summary.json) · [Yangi o‘lchov](QA-1.1.1/new-summary.json) · [Eski yakun](QA-1.1.1/old-finish.png) · [Yangi yakun](QA-1.1.1/new-finish.png)

Har bir WebGL versiyasi Chrome’da 907 × 510 oynada bir martadan 2× da o‘ynaldi. Test yangi brauzer profilida Berry ochilgan, birorta piksel olinmagan holatni tayyorlaydi. So‘ng Playwright haqiqiy kartalarni bir xil 0–69 tartibida sichqoncha bilan bosadi. Joy yoki ochiq nishon bo‘lmasa, kutadi. O‘yinning odatiy 2× rejimi ishlatiladi. Brauzerdagi `performance.now()` birinchi karta qabul qilingan saqlovdan 1 584-piksel yetkazilgan saqlovgacha o‘tgan vaqtni o‘lchaydi. Yuklanish va avvalgi rasmlar bunga kirmaydi. Ikkala yakunda ham barcha 1 584 manzil bir martadan qayd etildi, karta va safar qolmadi. Kompyuterda parallel sinovlar ham ishlagan. Natijaga kadr tezligi, qurilma va o‘yinchi qarorlari ta’sir qiladi.

### Interval, yo‘l uzunligi va faol chumolilar chegarasi

Eski 1 583 intervalning o‘zi 1× da kamida 506,56 s, 2× da 253,28 s talab qiladi. Safarlar bir vaqtda kechgani sabab interval va safar vaqtlari oddiy qo‘shilmaydi. Eski o‘yinda 12 chumolining barchasi vaqtning taxminan 93,5 foizida band bo‘lgan. Bu ulush ketma-ket saqlovlar orasidagi vaqtdan hisoblangan. Brauzer qayd etgan yo‘llar uzunligi bo‘yicha 1× da borib kelishning o‘rtacha va eng katta vaqti avval 11,48 va 23,79 s, keyin 8,52 va 17,56 s bo‘ldi.

Alohida 60 Hz C# simulyatsiyasi asl yo‘l topish va karta qoidalaridan foydalanadi. Unda 2× da eski sozlama 768,1 s, faqat intervalni 0,12 s qilish 764,5 s, limitni ham 24 ga ko‘tarish 387,7 s, yurishni ham 2,10 ga oshirish 287,2 s berdi. 1× da to‘liq simulyatsiya 1 534,5 s dan 578,5 s ga tushdi. 1× uchun brauzerda to‘liq vaqt o‘lchanmadi.

### Eski saqlov va albom

Saqlash kaliti o‘zgarmadi. Format 1 dan 2 ga o‘tadi. Eski 4-rasm 6-o‘ringa ko‘chadi. Yo‘ldagi chumolining bosib o‘tgan masofasi saqlanadi. Eski Berry otkritkasi yangi ikki rasmni avtomatik tugatmaydi. Berry tugagach, birinchi yetishmayotgan rasm taklif qilinadi. Davom etayotgan o‘yinda albom faqat ko‘rish uchun ochiladi.

1.1.0 dan olingan [haqiqiy saqlov](../Tests/Web/berry-v1.json) bilan band joylar, yo‘llar, yuk, yetkazilgan piksellar va qayta yuklash tekshirildi. Navbatda kutayotgan safar va yakun chegaralari alohida tayyorlangan holatlarda ham sinaldi. [Tiklangan Berry](QA-1.1.1/390-migration-resumed.png) · [Telefon albomi](QA-1.1.1/390-album-six.png) · [Keng oyna](QA-1.1.1/907-album-six.png)

## 2. Qayta boshlash

[Ichki tasdiq oynasi](QA-1.1.1/390-controls-paused.png) ochilganda siljish, yetkazish, animatsiya va doska boshqaruvlari to‘xtaydi. Birinchi yetkazishdan oldingi faol karta bilan ham tasdiq chiqdi. Bekor qilish, klaviatura va orqa tugmalarni bloklash, davom etgach yetkazish, tasdiqlab faqat joriy rasmni tozalash va ikkala holatdan keyin qayta yuklash tekshirildi.

## 3. Yordam

Sunny Daisy’da binafsha 20 va 16 kartalari bir rangga tegishli. Dastlab shu rangning 36 pikselidan 22 tasi ochiq. Yordam tanlangan karta sig‘imini alohida yozadi. Band nishon ochiq hisobdan darhol chiqadi. Doskadagi jami son piksel ko‘tarilganda kamayadi. Qoidalar testi ochiq nishonlarni yoritish sharti bilan solishtiradi.

[320 × 568](QA-1.1.1/320-controls-22-of-36-capacity-20.png) · [390 × 740](QA-1.1.1/390-controls-22-of-36-capacity-20.png) · [16 ishlayotganda 20 ga yordam](QA-1.1.1/390-controls-same-color.png)

## Qamrov va qayta tekshirish

Quyidagi natijalar va buyruqlar 1.1.1 chiqarilgan paytga tegishli. Bugun 8523 porti va paket tekshiruvi [joriy versiyaga](PixelHunt-QA.md) tegishli. Arxivdagi 1.1.1 ga brauzer sinovini yo‘naltirish uchun `PIXELHUNT_ORIGIN` qiymatini `http://127.0.0.1:8525` qiling. 1.1.0 uchun 8524 portini ishlating. Har bir portning saqlovi alohida.

Chrome 907 × 510 iframe’da dastlabki besh rasm ketma-ket o‘ynaldi. Berry alohida to‘liq o‘ynaldi. Edge 390 × 740 sensorli emulyatsiyasida birinchi rasm, davom ettirish va keyingi rasm tekshirildi. Chrome’da uch o‘lchamda tasdiq va Yordam, ikki o‘lchamda albom ko‘rildi. Haqiqiy telefon, inson ishtirokidagi vaqt sinovi va CrazyGames serveri sinalmadi. Saqlov shu brauzerning lokal xotirasida qoladi.

PowerShell’da loyiha papkasidan quyidagi tekshiruvlarni ishlatish mumkin. Brauzer testlari uchun Playwright, Chrome va Edge kerak. `PLAYWRIGHT_PATH` modulning mahalliy yo‘lini qabul qiladi. Eski versiya uchun ikkinchi terminalda `python Tools/preview_pixelhunt.py --port 8524 --directory Builds/QA-1.1.1/old/PixelHunt-Web` ishlating.

```powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1 -Pace
python Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
$env:PIXELHUNT_TEST_OUTPUT = (New-Item -ItemType Directory -Path "$env:TEMP/PixelHunt-retest" -Force).FullName
node Tests/Web/check-update.cjs
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-storage-boundaries.cjs
node Tests/Web/check-campaign.cjs
node Tests/Web/time-berry.cjs old
node Tests/Web/time-berry.cjs new
python Tests/Web/compare-berry.py $env:PIXELHUNT_TEST_OUTPUT
```

