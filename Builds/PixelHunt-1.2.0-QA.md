# PixelHunt 1.2.0 · Grafik sinov

[O‘ynash](http://127.0.0.1:8526/?play=1.2.0) · [Oldingi va yangi kadrlarni solishtirish](Visual/compare.html) · [WebGL ZIP](Release-1.2.0/PixelHunt-Web.zip) · [1.1.1 arxivi](Visual/before/PixelHunt-Web.zip)

1.2.0 arxivini loyiha papkasidan `python Tools/preview_pixelhunt.py --directory Builds/Release-1.2.0/PixelHunt-Web --port 8526` orqali oching.

## Chumoli va yuk

Blender 4.5.17 da mavjud Copper Ant modeli va yurish animatsiyasini tekshirdim. Tahrirlanadigan Blender fayli va FBX saqlandi. Unity sahnaga modelni qo‘shganda bosh, ko‘z va mo‘ylov uchlarini tepadan yaxshiroq ko‘rinadigan qiladi. Chumoli nishonga egiladi, pikselni ko‘taradi va orqasiga joylaydi. Oq va to‘q hoshiya yukni xuddi shu rangdagi tanadan ajratadi. Uya yaqinida kelayotgan va ketayotgan chumolilar orasida ko‘proq masofa bor.

Harakat yo‘ldagi masofaga bog‘langan. Piksel olingan paytda doskadan chiqadi. Uyaga kelganida zarrachalar, karta qoldig‘i va yuqoridagi hisob bir vaqtda yangilanadi. Tiklashda saqlovdagi yo‘l, masofa va yuk holati ishlatiladi. Darajalar, kartalar, yo‘l topish, jo‘nash intervali, yurish tezligi va faol chumolilar limiti saqlandi.

| Candy Heart, 390 × 740 | 1.1.1 | 1.2.0 |
|---|---|---|
| 1× video | [Oldin](Visual/before/heart-1x.mp4) | [Keyin](Visual/after/heart-1x.mp4) |
| 2× video | [Oldin](Visual/before/heart-2x.mp4) | [Keyin](Visual/after/heart-2x.mp4) |
| Yukni ko‘tarish | [Oldin](Visual/before/heart-390-1x-lift.png) | [Keyin](Visual/after/heart-390-1x-lift.png) |
| Tashish | [Oldin](Visual/before/heart-390-1x-carry.png) | [Keyin](Visual/after/heart-390-1x-carry.png) |
| Topshirish | [Oldin](Visual/before/heart-390-1x-delivery.png) | [Keyin](Visual/after/heart-390-1x-delivery.png) |
| Yuk bilan tiklanish | [Oldin](Visual/before/heart-1x-loaded-reload.png) | [Keyin](Visual/after/heart-1x-loaded-reload.png) |

## Kamera, emal va yog‘och

Bir xil yangi materiallar bilan [86°](Visual/overhead/heart-390-1x-board.png) va [72°](Visual/after/heart-390-1x-board.png) ko‘rinishlar solishtirildi. 72° da qirralar va yukning balandligi aniqroq ko‘rinadi. Ortografik kamera doska bilan uyani joylar ustiga sig‘diradi. [86° variant](http://127.0.0.1:8526/?view=overhead) ham ochiladi. Yordam chegaralari uchta katak markazining proyeksiyasidan hisoblanadi. Ikki burchakda ham Candy’dagi 24 tashqi nishon va Berry’dagi ochiq binafsha nishonlar haqiqiy kadr bo‘yicha tekshirildi.

Yog‘ochda iliq, xira yuza, romda cho‘zilgan aks, kataklarda yumaloq chet va kichik yaltiroq nuqta ishlatildi. Unity Standard materiali qoldi. Jilo rang xaritasiga bir marta chiziladi. Harakatdagi yorug‘lik va soya Standard orqali hisoblanadi. Qimirlamaydigan kataklarning kameraga teskari uchburchaklari nusxalashdan oldin chiqarib tashlanadi. Tashiladigan pikselning butun 3D shakli saqlanadi.

Telefon kadrida jilo va raqamlar aniq ko‘rindi. Quyidagi o‘lchovlar shu yechimga tegishli. Maxsus HLSL varianti yozilmadi, ikki shader orasidagi tezlik farqi o‘lchanmadi. Rang xaritasidagi kichik oq aks yuk burilganda ham u bilan birga buriladi.

## Kartalar va zich doska

Tayyor kartada yashil belgi, yopiq kartada qulf, joylar to‘lganda pauza, ishlayotgan kartada harakatlanuvchi uch nuqta bor. [Bosilganda](Visual/after/heart-1x-held.png) karta pastga botadi. Tanlanganda u o‘z joyida kattalashadi. Harakat yo‘li Yordam yozuvini kesib o‘tmaydi.

Star Rocket va Berry Swirl’da rasmni bosib ushlab, barmoq yoki sichqonchani suring. [Kattalashtirish oynasi](Visual/after/berry-390-1x-lens.png) 5 × 5 katakning rang va shakl belgilarini ko‘rsatadi. Qo‘yib yuborilganda yopiladi. Berry’da hamma katakka doimiy belgi qo‘yish taxminan 7 px li mozaikani o‘qishni qiyinlashtirardi. Yordam satrida tanlangan rang belgisi ham bor.

| Berry Swirl | 1.1.1 | 1.2.0 |
|---|---|---|
| 390 × 740, Yordam | [Oldin](Visual/before/berry-390-1x-hint.png) | [Keyin](Visual/after/berry-390-1x-hint.png) |
| 390 × 740, faol chumolilar | [Oldin](Visual/before/berry-390-1x-busy.png) | [Keyin](Visual/after/berry-390-1x-busy.png) |
| 907 × 510, faol chumolilar | [Oldin](Visual/before/berry-907-1x-busy.png) | [Keyin](Visual/after/berry-907-1x-busy.png) |

## WebGL o‘lchovlari

| Holat | Yuklanish, ms | Kadr/s | P95, ms |
|---|---:|---:|---:|
| Candy Heart, 390 × 740 | 345 → 358 | 114,3 → 110,4 | 13,9 → 13,9 |
| Berry Swirl, 390 × 740 | 391 → 384 | 60,9 → 57,2 | 20,9 → 20,9 |
| Berry Swirl, 907 × 510 | 368 → 392 | 62,0 → 60,6 | 20,9 → 20,9 |

**1.1.1 → 1.2.0.** ZIP hajmi 5 067 136 baytdan 5 073 695 baytga o‘sdi (+6 559 bayt, 0,13%). Kadr tezligi medianasi uch holatda ham biroz pasaydi. P95 bir xil qoldi. Yangi mobil o‘lchamdagi Berry sinovlarida 53,0–67,3 kadr/s kuzatildi. O‘lchov boshida va oxirida 23–24 faol chumoli bor edi. Bu sinov doimiy 60 kadr/s ni kafolatlamaydi.

Birinchi Candy yukining olinishi taxminan 0,80 s, topshirilishi 1,60 s da qayd etildi. 2× da mos ravishda 0,40 s va 0,80 s bo‘ldi. Vaqtlar kartani tanlagandan keyingi birinchi saqlovdan hisoblandi. Birinchi yetkazish kadrida hisob 1/49 bo‘ldi.

Bitta Windows kompyuterida Ryzen 7 6800H, Chrome 158.0.8127.108 va ANGLE D3D11 orqali AMD Radeon Graphics ishladi. Har bir satrda uchta urinish medianasi berilgan. Har urinish alohida brauzer kontekstida, lokal HTTP serverda, DPR 1 va 1× tezlikda bajarildi. Yuklanish navigatsiya boshlanishidan Unity yuklash oynasi yopilguncha o‘lchandi. Birinchi ishga tushirish va keyingi ishga tushirishlar farq qilishi mumkin. Internet orqali yuklash vaqti bunga kirmaydi.

Candy’da birinchi karta bosildi. Berry ikki versiyada ham aynan [bir xil saqlov](../Tests/Web/visual-berry.json) bilan boshlandi. 3,3 soniyalik tayyorgarlikdan so‘ng 8 soniya davomida WebGL chizgan brauzer kadrlari sanaldi. P95 kadrlar oralig‘ining 95 foizi oshmagan vaqtni bildiradi. Ushbu o‘lchov davomida video va skrinshot olinmadi. Faol Yordam va lupa alohida funksional sinovda tekshirildi. Xom JSON fayllari `Visual/before` va `Visual/after` papkalarida.

**Qamrov chegarasi.** Telefon o‘lchami va teginish brauzerda taqlid qilindi. Ulangan Android qurilma aniqlanmadi. Qurilmaning qizishi, batareya sarfi, mobil GPU va CrazyGames serveridagi natijalar tekshirilmadi. Mahalliy build nashr qilinmadi.

## O‘yin qoidalari va tiklash

Olti daraja uchun C# yechim testlari o‘tdi. Edge’da 390 × 740 sensorli oynada birinchi rasm boshidan [otkritkagacha](Visual/qa/phone-postcard.png) o‘ynaldi. [Yopiq rang](Visual/qa/phone-blocked.png), [to‘la joylar](Visual/qa/phone-full.png), keyingi rasm va albom tekshirildi. Chrome’da 320 × 568, 390 × 740 va 907 × 510 da Yordam, bir xil rangli kartalar va Qayta oynasi sinaldi. Eski saqlov, band nishon, navbat va yuk bilan qayta yuklashdan keyingi holatlar tekshirildi. 1× va 2× videolarni yozish sinovida bir xil to‘rtta yuk manzili qayta yuklashdan keyin ham qaytayotgan chumolilarda topildi.

Berry’da ko‘p chumoli ishlagan bo‘limlar va alohida tayyorlangan oxirgi piksel holati sinaldi. Bu sprintda Berry boshidan oxirigacha qayta o‘ynalmadi. [Oldingi to‘liq sinov](PixelHunt-1.1.1-QA.md) 1.1.1 ga tegishli.

## Tekshiruvlarni takrorlash

Loyiha ildizidan asosiy server uchun `python Tools/preview_pixelhunt.py`, avvalgi versiya uchun esa alohida terminalda `python Tools/preview_pixelhunt.py --port 8525 --directory Builds/Visual/before/PixelHunt-Web` ishlating. Brauzer testlariga Playwright, Chrome va Edge, kadr tahliliga Pillow kerak. Zarur bo‘lsa `PLAYWRIGHT_PATH` orqali modul yo‘lini bering.

```powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
python Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
node Tests/Web/check-campaign.cjs phone
node Tests/Web/check-update.cjs
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-storage-boundaries.cjs
python Tests/Web/check-visual-captures.py
python Tools/visual_report.py
node Tests/Web/check-visual-report.cjs
```

Yangi kadrlar uchun `node Tests/Web/visual-sprint.cjs after cycle`, so‘ng oxirgi argumentni `berry` va `bench` ga almashtiring. Video uchun `node Tests/Web/record-cycle.cjs after` ishlating. Eski build uchun `PIXELHUNT_ORIGIN` ni 8525 portdagi manzilga sozlab `before` nomini bering. Kamera sinovi uchun 8523 portda `PIXELHUNT_VIEW=view=overhead` va `overhead` nomidan foydalaning. Shu nomlar bilan qayta ishlatish tegishli sinov fayllarini yangilaydi.

