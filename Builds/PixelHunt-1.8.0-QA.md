# PixelHunt 1.8.0 · Lantern Glade

[O‘ynash](http://127.0.0.1:8523/) · [WebGL ZIP](PixelHunt-Web.zip) · [Oldin va keyin](Glade/compare.html) · [Berry Swirl videosi](Glade/berry.mp4) · [1.7.1 arxivi](Release-1.7.1/PixelHunt-Web.zip)

2026-yil 8-dekabr. Unity 6000.3.10f1, lokal WebGL. Bosh menyu va yakun ekrani avvalgi uslubda qoldi. O‘yin qoidalari, kartalar miqdori, slotlar soni, tezlik va saqlov formati o‘zgarmadi.

## Ko‘rinish

Sokinroq yog‘och va ingichka yashil emal rom mozaika ranglarini ajratadi. Katta piksellarda shakl belgisi chetga surildi. Yordam tutash ochiq piksellar guruhining tashqi chegarasini yoritadi. Faol slotlar yashil qatorda, kartalar och taglikda, boshqaruv esa pastda alohida turadi. Qulf, tasdiq, uch nuqta va qumsoat belgilari saqlandi.

Zich mozaikada kamera sal qiyaroq turadi. Uya oldidagi masofa faqat tasvirda kengaydi. CopperAnt va yuk kattaroq ko‘rinadi. Yuk tegishli piksel rangini oladi. Och va to‘q hoshiyalar yukni chumolidan ajratadi. Piksellarga alohida dinamik soyalar qo‘shilmadi.

| 390 × 740 | 1.7.1 | 1.8.0 |
|---|---|---|
| Candy Heart, birinchi yurish | [Oldin](Glade/before/heart-390-uz.png) | [Keyin](Glade/after/heart-390-uz.png) |
| Candy Heart, birinchi yuk | [Oldin](Glade/before/heart-390-uz-carry.png) | [Keyin](Glade/after/heart-390-uz-carry.png) |
| Berry Swirl, 23 piksel uyada | [Oldin](Glade/before/berry-390-uz.png) | [Keyin](Glade/after/berry-390-uz.png) |
| Berry Swirl, Yordam | [Oldin](Glade/before/berry-390-uz-hint.png) | [Keyin](Glade/after/berry-390-uz-hint.png) |

Berry Swirl asosiy juftligida har ikki versiyada 24 chumoli ishlagan, 10 tasi yuk ko‘targan. [Eski holat](Glade/before/berry-390-uz.json) va [yangi holat](Glade/after/berry-390-uz.json) bir xil boshlang‘ich saqlovdan olindi. Boshqa juftlarda o‘yin bosqichi mos, harakat fazasi biroz farq qilishi mumkin. [Uyaga qaytish kadri](Glade/after/berry-return.png) va 8 soniyalik video 1.8.0 dan olindi.

## Berry Swirl tezligi

Chrome 158.0.8127.108, Windows, AMD Radeon Graphics, ANGLE D3D11. Bitta kompyuterda 390 × 740, DPR 1, sensorli emulyatsiya va 1× tezlik ishlatildi. Uch juft sinovda versiyalar navbat bilan ochildi. Har safar [bir xil saqlov](../Tests/Web/visual-berry.json) yuklandi. Taxminan uch soniya kutib, sakkiz soniya davomida WebGL chizgan brauzer kadrlari sanaldi. O‘lchashda video va skrinshot olinmadi. Har bir sinov boshida va oxirida 24 ta safar faol edi. Yetkazilgan piksellar soni 17 dan 37 ga yetdi.

| Versiya | 1-sinov FPS | 2-sinov FPS | 3-sinov FPS | Median FPS | Kadr oralig‘i p95, median |
|---|---:|---:|---:|---:|---:|
| 1.7.1 | [52,68](Glade/before/fps-1.json) | [53,51](Glade/before/fps-2.json) | [52,89](Glade/before/fps-3.json) | 52,89 | 27,7 ms |
| 1.8.0 | [53,17](Glade/after/fps-1.json) | [51,30](Glade/after/fps-2.json) | [50,71](Glade/after/fps-3.json) | 51,30 | 27,8 ms |

Median 1,59 FPS yoki 3,0% pasaydi. p95 har sinovda kadrlar orasidagi vaqtning 95 foizi oshmagan chegarani bildiradi. Uch takror kichik farqning sababini aniqlash uchun yetarli emas. Uzilgan dastlabki o‘lchov hisobga kiritilmadi.

## Brauzer va qoidalar

| Tekshiruv | Natija va dalil |
|---|---|
| Uch til va uch o‘lcham | Chrome’da o‘zbekcha, inglizcha va ruscha uchun jami 36 ta sahna kadri olindi. Tekshirilgan kadrlarda karta raqamlari, izoh va tugmalar bir-birini yopmadi. [320 × 568 ruscha Yordam](Glade/after/berry-320-ru-hint.png) · [390 × 740 inglizcha](Glade/after/heart-390-en.png) · [907 × 510 o‘zbekcha](Glade/after/berry-907-uz.png) |
| Sunny Daisy | 390 va 907 kenglikda bir soniyadan uzun bosish [11 sig‘im va 2 ochiq nishonni](Glade/tests/390-daisy-preview.png) ko‘rsatdi. Qo‘yib yuborish kartani jo‘natmadi. Qisqa bosish jo‘natdi. [9 qolganda kutish](Glade/tests/390-daisy-nine-waiting.png) va [yana ishlash](Glade/tests/390-daisy-resumed.png) o‘tdi. [Belgilar testi](Glade/tests/badges.txt) |
| Star Rocket | Ikkala oynada Yordam [pushti kartani qaytarish va ko‘k 38 ni tanlashni](Glade/tests/390-rocket-return.png) ko‘rsatdi. [O‘yin davom etdi](Glade/tests/907-rocket-resumed.png). |
| Saqlov va til | 1.7.1 da yuk yo‘lda bo‘lgan saqlov 1.8.0 da tiklandi. [Ko‘chirish testi](Glade/tests/upgrade.txt) · [Yurishni tiklash](Glade/tests/390-daisy-restored.png). Uch tilda pauzada til almashtirish, qayta ochish, albom va keyingi rasm sinovlari o‘tdi. |
| Candy Heart | Ikkala oynada to‘liq yakun va takroriy g‘alaba o‘tdi. 320 ms lik [mobil jilo](Glade/finish/390/middle.png) va [ish stoli jilosi](Glade/finish/907/middle.png) bir martadan ishladi. Jilo paytida tugmalar ishladi. Albom, qaytish, sahifani yangilash va kamroq animatsiyada jilo takrorlanmadi. Keyingi rasm va kamroq animatsiya sinovlari 48/49 holatidan boshlandi. |
| Qoidalar | [Yettita darajaning avtomatik yechimi](Glade/tests/rules.txt) o‘tdi. |

## To‘liq regressiya

2026-yil 8-dekabrda lokal 1.8.0 WebGL build’da 38 ta tekshiruv o‘tdi. Kampaniyaning yetti darajasida 2 697 piksel yetkazildi. Sahifa yangilanganda barcha yetti otkritka albomda saqlandi. 907 × 510 o‘lchamdagi ruscha albomda uzun nomlar karta chetiga yaqin joylashadi.

Sinov Windows Security jurnalida yangi 4625 yoki 4740 qaydi paydo bo‘lsa to‘xtaydigan kuzatuv ostida o‘tdi. Taxminan 30 daqiqada ikkala hodisa soni ham nol bo‘ldi va sinov jarayonlari yopildi. [Windows’da Playwright ishga tushirish tartibi](../Tests/Web/Windows-Playwright.md) repozitoriyda saqlanadi. To‘liq regressiya hisoboti va sinov dalillari lokal `Builds/Regression-180-20261208-2100/` papkasida.

## Paket va cheklovlar

[1.8.0 manifesti](PixelHunt-manifest.json) bo‘yicha 163 ta Unity manba fayli tekshirildi. 7 ta eksport fayli ZIP va lokal server bilan baytma-bayt mos. ZIP hajmi 7 097 076 bayt. [1.7.1 manifesti](Release-1.7.1/PixelHunt-manifest.json), eksport va ZIP ham alohida tekshirildi. [Oldingi hisobot](PixelHunt-1.7.1-QA.md) saqlandi.

Kichik oynada besh ustunli kartalar zich. Bir yo‘lakda bir necha chumoli to‘planganda yuklar qisqa muddat ustma-ust tushishi mumkin. Keng oynada boshqaruv markazda qoladi. Haqiqiy Android yoki iPhone, Safari va CrazyGames muhiti tekshirilmadi. FPS kompyuterdagi emulyatsiya natijasi. WebGL paketi lokal saqlanadi.

## Sinovlarni takrorlash

[README](../README.md) bo‘yicha joriy serverni 8523 portida oching. Arxivni ikkinchi terminalda `python Tools/preview_pixelhunt.py --directory Builds/Release-1.7.1/PixelHunt-Web --port 8531` bilan oching. Chrome, Node.js, Playwright, Python, NumPy va Pillow kerak. Zarur bo‘lsa `PLAYWRIGHT_PATH` ga modul papkasini kiriting. Kadrlar, video va o‘lchov fayllari lokal saqlanadi. Kadr olish buyruqlari shu nomdagi sinov natijalarini yangilaydi.

~~~powershell
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
$env:PIXELHUNT_OLD_ORIGIN = 'http://127.0.0.1:8531'
node Tests/Web/check-glade.cjs before
node Tests/Web/check-glade.cjs after
node Tests/Web/check-glade.cjs bench
$env:PIXELHUNT_TEST_OUTPUT = Join-Path $PWD 'Builds/Glade/tests'
node Tests/Web/check-rules.cjs daisy
node Tests/Web/check-rules.cjs rocket
python -B Tests/Web/check-slot-badges.py $env:PIXELHUNT_TEST_OUTPUT
node Tests/Web/check-menu-upgrade.cjs
node Tests/Web/check-languages.cjs
$env:PIXELHUNT_TEST_OUTPUT = Join-Path $PWD 'Builds/Glade/finish'
node Tests/Web/check-postcard-sheen.cjs
python -B Tests/Web/check-postcard-frames.py $env:PIXELHUNT_TEST_OUTPUT
~~~
