# PixelHunt 1.7.0 · O‘yin tili

[WebGL ZIP](Release-1.7.0/PixelHunt-Web.zip) · [Manifest](Release-1.7.0/PixelHunt-manifest.json) · [1.6.1 hisoboti](PixelHunt-1.6.1-QA.md)

Bosh menyu yoki pauzadan sozlamalarni oching. Birinchi qatordagi **O‘zbekcha**, **English** va **Русский** tugmalari tilni darhol almashtiradi. Tanlangan tilda belgi chiqadi. Yuklanish xabarlari, boshqaruv, kartalar izohi, Yordam, albom va daraja yakuni tanlangan tilda ko‘rinadi. Ruscha rejimda yetti rasmning nomi ham tarjima qilindi. O‘zbekcha va inglizcha rejimlarda rasmlarning asl nomlari saqlandi.

Birinchi tashrifda WebGL brauzer tilini oladi. Qo‘llanmaydigan tillar uchun inglizcha ochiladi. Qo‘lda tanlangan til shu saytda `pixelhunt.language.v1` kaliti bilan saqlanadi va keyingi safar ustun bo‘ladi. Darajalar, ochilgan otkritkalar va ovoz sozlamalari o‘z saqlovlarida qoladi.

## Brauzer sinovlari

| Chrome oynasi | Sinovda til almashinuvi | Lokal kadrlar |
|---|---|---|
| 320 × 568, sensorli emulyatsiya | O‘zbekcha → ruscha → o‘zbekcha | [Sozlamalar](Languages/320-ru-settings.png) · [Doska](Languages/320-ru-board.png) · [Yordam](Languages/320-uz-hint.png) |
| 390 × 740, sensorli emulyatsiya | Ruscha → inglizcha → ruscha | [Menyu](Languages/390-ru-home.png) · [Sozlamalar](Languages/390-en-settings.png) · [Doska](Languages/390-en-board.png) · [Yordam](Languages/390-ru-hint.png) · [Yakun](Languages/390-ru-complete.png) · [Albom](Languages/390-ru-album.png) |
| 907 × 510, sichqoncha va klaviatura | Inglizcha → ruscha → inglizcha | [Menyu](Languages/907-en-home.png) · [Sozlamalar](Languages/907-ru-settings.png) · [Pauza](Languages/907-ru-pause.png) · [Yordam](Languages/907-en-hint.png) |

Uch o‘lchamda sahifa tili, yuklanish yozuvi, klaviatura yo‘riqnomasi va qayta ochilganda tilning tiklanishi tekshirildi. Chumoli yuk bilan ketayotganda pauzada til almashtirildi. Kampaniya va boshqa sozlamalar saqlovi aynan bir xil qoldi. Sahifa yangilangach, oxirgi yurishni bekor qilish ishladi. Fransuzcha brauzer va yaroqsiz til kodi bilan o‘yin inglizcha ochildi.

Otkritka sinovida Candy Heart oxirgi pikseli qolgan holatdan boshlandi. Chumoli pikselni yetkazdi. Albom, otkritka va keyingi rasm ochildi. Alohida sinovda 1.6.1 dagi yukli chumolilar bilan saqlangan o‘yin yangi versiyada davom etdi. Qoidalar testi yetti darajaning hammasini yechdi. Menyu, tugma va ovoz sinovlari 1.7.0 ning dastlabki yig‘ilishida o‘tdi. Karta izohidagi uzun tire ayrim shriftlarda ko‘rinmadi. Uni tenglik belgisiga almashtirib, yakuniy eksportda til va eski saqlov sinovlarini takrorladim.

Sunny Daisy sinovi [390 × 740](Languages/390-daisy-preview.png) va [907 × 510](Languages/907-daisy-preview.png) oynalarda o‘tdi. Uzoq bosilganda karta joyida qoldi. Qisqa bosilganda ikki piksel tashildi. Qolgan to‘qqiztasi yo‘l ochilgach yana ishlay boshladi.

ZIP hajmi 7 094 134 bayt. Manifestdagi 163 ta manba fayli tekshirildi. ZIP va lokal serverdagi 7 ta WebGL fayli eksportga baytma-bayt mos keldi.

## Takrorlash

[README](../README.md) bo‘yicha lokal serverni oching. Brauzer sinovi uchun Chrome, Node.js va Playwright kerak. Playwright boshqa joyda bo‘lsa, `PLAYWRIGHT_PATH` ga modul papkasini kiriting. Kadrlar lokal qoladi.

~~~powershell
$env:PIXELHUNT_TEST_OUTPUT = Join-Path $PWD "Builds/Languages"
node Tests/Web/check-languages.cjs
node Tests/Web/check-rules.cjs daisy
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
~~~

Eski saqlov sinovi uchun arxiv mavjud bo‘lganda boshqa terminalda `python Tools/preview_pixelhunt.py --directory Builds/Release-1.6.1/PixelHunt-Web --port 8531` buyrug‘ini bajaring. So‘ng `PIXELHUNT_OLD_ORIGIN` ni `http://127.0.0.1:8531` qilib, `node Tests/Web/check-menu-upgrade.cjs` ni ishga tushiring.

Haqiqiy telefon, Safari va CrazyGames muhiti tekshirilmadi. Har bir daraja har bir tilda brauzerda boshidan oxirigacha o‘ynalmadi. Build lokal qoldi.
