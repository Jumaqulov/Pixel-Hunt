# PixelHunt 1.6.0 · To‘rtta o‘yin qoidasi

[WebGL ZIP](Release-1.6.0/PixelHunt-Web.zip) · [Manifest](Release-1.6.0/PixelHunt-manifest.json) · [1.5.0 arxivi](PixelHunt-1.5.0-QA.md)

2026-yil 8-dekabr. Unity 6.3 WebGL. Chrome’da 390 × 740 sensorli emulyatsiya va 907 × 510 ish stoli oynasida quyidagi besh ssenariy ham o‘tdi. Avtomatik sinov o‘yin oynasiga bosish va klaviatura orqali yurdi. Saqlov qiymatlari solishtirildi, ekran yozuvlari va yoritish kadrlarda ko‘zdan kechirildi.

| Sinov | 390 × 740 | 907 × 510 |
|---|---|---|
| Star Rocket | [Ishlayapti](Rules/390-rocket-working.png) · [Qaytarish](Rules/390-rocket-return.png) · [Keyingi karta](Rules/390-rocket-shift.png) | [Qaytarish](Rules/907-rocket-return.png) · [Davomi](Rules/907-rocket-resumed.png) |
| Sunny Daisy | [Bosishdan oldin](Rules/390-daisy-counts.png) · [Bosib turish](Rules/390-daisy-touch-preview.png) · [9 ta kutmoqda](Rules/390-daisy-nine-waiting.png) | [2/11](Rules/907-daisy-preview.png) · [Natija](Rules/907-daisy-nine-waiting.png) |
| Bekor qilish | [Yuk](Rules/390-daisy-restored.png) · [Navbat](Rules/390-queued-restored.png) | [Yuk](Rules/907-daisy-restored.png) · [Navbat](Rules/907-queued-restored.png) |
| Yurish qolmadi | [Ikki amal](Rules/390-stuck-undo.png) · [Imkon ishlatilgan](Rules/390-stuck-spent.png) | [Ikki amal](Rules/907-stuck-undo.png) · [Imkon ishlatilgan](Rules/907-stuck-spent.png) |
| Ruby Cap | [Boshlanish](Rules/390-ruby-opening.png) · [Navbat](Rules/390-ruby-promoted.png) · [Albom](Rules/390-ruby-album.png) | [Yakun](Rules/907-ruby-complete.png) · [Otkritka](Rules/907-ruby-detail.png) · [Qayta o‘yindagi Yordam](Rules/907-ruby-hint-replay.png) |

## 1. Kutish va kartani qaytarish

Chumoli yo‘lda, navbatda yoki jo‘nashga tayyor bo‘lsa, o‘yin kutish holatini taniydi. Harakat va bevosita yurish qolmaganda Yordam har bir qoldiqni o‘z ustuni boshiga qo‘yish keyingi tanlovga qanday ta’sir qilishini hisoblaydi. Ko‘rinmay qoladigan yoki navbat orqasiga o‘tadigan karta tavsiya qilinmaydi. Bir nechta imkon bo‘lsa, hozir ko‘proq piksel ola biladigan karta afzal. Bu bitta keyingi yurish tavsiyasi.

Star Rocket’da oldingi qatordan 1 → 2 → 4 → 5 ustunlar tanlandi. Har safar chumolilar to‘xtaguncha kutildi. Hisob 37 → 47 → 57 → 66 bo‘ldi. Uch joy band bo‘lganda Yordam pushti 5 qoldig‘ini va ko‘k 38 kartasini belgiladi. Qoldiq qaytgach, belgi beshinchi ustundagi ikkinchi qatordan uchinchisiga ko‘chdi. Ko‘k kartani yuborish hisobni oshirdi.

## 2. Karta sig‘imi va ochiq nishonlar

Katta raqam sig‘imni bildiradi. Doiraga yo‘l topish hisobidan olinadigan, band qilinmagan nishonlar soni sig‘imgacha cheklab yoziladi. Bir rangdagi ikki kartaning ko‘rsatkichi har biri uchun alohida hisoblanadi. Bosib turganda batafsil izoh chiqadi. Bir bosish kartani yuboradi.

Sunny Daisy’da sariq 11 kartasi oldindan 2 ko‘rsatdi. Ikkita piksel yetkazildi va slotda 9 qoldi. C# sinovida uchta band nishon chiqarilganda binafsha 20 kartasining ko‘rsatkichi 19 bo‘ldi.

## 3. Har urinishda bir marta bekor qilish

Yuqoridagi tugma yoki Z oxirgi muvaffaqiyatli jo‘natishdan avvalgi holatni tiklaydi. Yordam, rad etilgan bosish, pauza va qayta boshlashni rad etish yozuvni almashtirmadi. Sahifa yangilangach tiklashdan keyingi birinchi saqlov nusxasi oldingi holat bilan solishtirildi. Piksel to‘plami, karta tartibi, slotlar, jo‘nash navbati, nishonlar, yo‘llar, yuklar va vaqt mos keldi. Vaqt uchun 0,0001 soniya farqqa ruxsat berildi.

Sunny Daisy’ning oxirgi sinovida ikkala oynada ham 12 ta safardan 3 tasida yuk bor edi. Qo‘shimcha sinovda haqiqiy yo‘llar asosida to‘rtta kutayotgan safar tayyorlandi. Tezlik va albom saqlandi. Qayta yuklash ikkinchi imkon bermadi. Qayta boshlash yangi imkon berdi.

«Yurish qolmadi» uchun maxsus saqlovda oq qoldiq qora kartani to‘sadi. Oxirgi ochiq kartani yuborgach, oynadan bekor qilish ishladi. Holat takrorlanganda faqat qayta boshlash taklif qilindi va tasdiqlangach doska tiklandi.

## 4. Ruby Cap va eski saqlovlar

Yangi 9 × 10 qo‘ziqorin rasmi Berry Swirl’dan keyin ochiladi. Faqat shu yerda ustun boshidagi karta olinadi. Orqa kartani ochiq nishonlari bo‘lsa ham bosish rad etildi. Oldingi karta ketgach, u faollashdi. Avvalgi olti darajada erkin tanlov saqlandi.

Ustunlar chapdan 1 dan sanaladi. Har kartani tugatib, **1 → 2 → 1 → 3 → 2** tartibida o‘ynalganda 28 → 43 → 57 → 75 → 90 piksel yig‘ildi. Telefon oynasida teginish, ish stolida raqam tugmalari ishlatildi. Yordam faqat yakundan keyingi qayta o‘yinda sinandi. Yechishda bekor qilish ishlatilmadi.

Saqlov kaliti va v2 formati saqlandi. Ixtiyoriy undo va undoUsed maydonlari qo‘shildi. Eski oltita otkritkali namuna yettinchi rasmni ochdi. Yakunda 7/7 albom qayta yuklashdan o‘tdi. 1.2.0 hamda 1.5.0 arxivlarida yaratilgan haqiqiy yukli saqlovlar yangi iframe ichida davom etdi. Eski v1 Berry, yetishmayotgan oraliq rasmlar va navbat migratsiyasi ham tekshirildi.

## 1.6.0 sinovlari tarixi

Quyidagi natijalar 1.6.0 ga tegishli. Arxivni alohida portda ochish uchun `python Tools/preview_pixelhunt.py --directory Builds/Release-1.6.0/PixelHunt-Web --port 8530` buyrug‘ini bajaring. 1.6.1 da uzoq bosish qoidasi va unga tegishli brauzer testi o‘zgardi.

[Lokal serverni](../README.md) ishga tushiring. Brauzer testlariga Chrome, Node.js va Playwright kerak. Candy Heart telefon sinovi Edge ishlatadi. PLAYWRIGHT_PATH orqali modul yo‘lini, PIXELHUNT_TEST_OUTPUT orqali alohida kadrlar papkasini tanlash mumkin.

~~~powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1 -Pace
node Tests/Web/check-rules.cjs
node Tests/Web/check-update.cjs
node Tests/Web/check-menus.cjs
node Tests/Web/check-campaign.cjs phone
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
~~~

Arxivdan ko‘chirish sinovi uchun alohida terminalda tegishli eksportni preview_pixelhunt.py orqali oching. 1.2.0 uchun 8526, 1.5.0 uchun 8529 port ishlatildi. PIXELHUNT_OLD_ORIGIN ni o‘sha lokal manzilga tenglab, `node Tests/Web/check-menu-upgrade.cjs` buyrug‘ini bajaring.

[Qoidalar testi](../Tests/BerryTray/Verify.cs) yetti rasmni yechdi. [WebGL sinovi](../Tests/Web/check-rules.cjs) maqsadli holatlardan boshlanadi. Candy Heart ham brauzerda tugatildi. Menyu va qayta boshlash 320 × 568 da ham tekshirildi. ZIP 7 018 049 bayt. Manifestdagi 157 manba fayli, arxivdagi oltita WebGL fayli va lokal server javoblari tekshirildi.

Haqiqiy telefonda va CrazyGames platformasida sinov o‘tkazilmadi. Barcha yetti rasm brauzerda bir kampaniya sifatida ketma-ket o‘ynalmadi. Nashr qilinmadi.
