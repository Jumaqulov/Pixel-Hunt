# PixelHunt · Windows’da Playwright sinovlari

2026-yil 8-dekabr, Toshkent vaqti (UTC+5). O‘zgarishlar test jarayonlariga tegishli. Windows auditi, hisob bloklash siyosati, registr, parol, brauzer sozlamalari, shaxsiy profillar va Unity/WebGL paketi o‘zgartirilmadi.

## Ishga tushirish

[Umumiy modul](test-browser.cjs) Chrome va Edge’ni Playwright yaratadigan vaqtinchalik profilda ochadi. Windows’da faqat shu jarayon uchun `AutofillAiWalletPrivatePasses` va `AutofillAmbientAutofill` o‘chiriladi. Playwright’ning o‘rnatilgan nusxasidan standart parametrlar olinadi. Mavjud va qo‘shimcha nomlar bitta `--disable-features` ro‘yxatiga birlashadi. Boshqa standart parametrlar saqlanadi. Haqiqiy buyruq qatori va profil ishga tushgach CDP orqali tekshiriladi.

Playwright 1.58.2 da standart ro‘yxat ichki moduldan olinadi. Yangi versiyada modul topilmasa yoki ro‘yxat aniqlanmasa, ishga tushirish to‘xtaydi. Playwright yoki brauzer yangilanganda avval brauzersiz tekshiruvni takrorlash kerak.

[Jurnal tekshiruvi](windows-logon-events.cjs) Security jurnalini faqat o‘qiydi. Joriy hisob uchun oxirgi 10 daqiqada kamida bitta 4625 yoki 4740 bo‘lsa, navbatdagi start rad etiladi. Jurnalni o‘qib bo‘lmasa ham start to‘xtaydi. Hisoblash jarayon nomi bilan cheklanmaydi.

[Jarayonlararo qulf](launch-lock.cjs) bir hisobdagi alohida Node jarayonlarini dastlabki tekshiruvdan ishga tushgandan keyingi tekshiruvgacha navbatga qo‘yadi. Hatto start xato bilan tugaganda ham jurnal besh soniyadan keyin yana tekshiriladi. Qulf bo‘shagach navbatdagi jarayon jurnalni yangidan o‘qiydi. O‘yin sinovlari shu paytdan parallel ishlashi mumkin.

Qulf fayli `%LOCALAPPDATA%\PixelHunt-Playwright-start.lock` ichida jarayon raqami yoziladi. Jarayon keskin uzilsa, fayl qolishi mumkin. Kutish 90 soniyadan oshsa, test eski qulfni avtomatik olib tashlamaydi. Bunday holatda avval egasi ishlayotganini va jurnalni tekshirish kerak.

## Ko‘chirilgan 17 ta kirish nuqtasi

| Guruh | Tests/Web ichidagi .cjs skriptlari |
|---|---|
| O‘yin va boshqaruv | check-buttons, check-campaign, check-edge-input, check-menus, check-postcard-sheen, check-rules, check-sound |
| Til va saqlov | check-languages, check-menu-upgrade, check-storage-boundaries, check-update |
| Tasvir va tezlik | check-glade, check-visual-report, time-berry, visual-sprint |
| Video | record-buttons, record-cycle |

Avvalgi GPU, audio va vaqt o‘lchash parametrlari saqlandi. Kampaniya testi kompyuter uchun Chrome, telefon uchun Edge ishlatadi. Ikkalasi tanlanganda ular navbat bilan ochiladi. [Umumiy regressiya buyrug‘i](check-regressions.cjs) menyu, tugmalar, til, qoidalar va otkritka sinovlariga bitta Chrome jarayonini beradi. Har bir holat o‘z brauzer kontekstida ishlaydi.

## Mahalliy tekshiruv natijasi

Har bir qator undan oldingi 10 daqiqani qamraydi. 4625 muvaffaqiyatsiz kirishni, 4740 hisob bloklanganini bildiradi.

| Mahalliy vaqt | Holat | 4625 | 4740 |
|---|---|---:|---:|
| 20:50:02 | Dastlabki tekshiruv, brauzer ochilmadi | 2 | 0 |
| 20:50:56 | Eski hodisalar vaqt oralig‘idan chiqdi | 0 | 0 |
| 20:51:01 | Chrome oldidan | 0 | 0 |
| 20:51:28 | Chrome yopilgach | 0 | 0 |
| 20:51:38 | Edge oldidan | 0 | 0 |
| 20:52:06 | Edge yopilgach | 0 | 0 |
| 20:53:25 | Jarayonlararo qulf sinovidan keyin | 0 | 0 |
| 20:54:09 | Yakuniy tekshiruv | 0 | 0 |

Dastlabki ikki eski hodisa 20:40:31 va 20:40:50 da Chrome’dan yozilgan. Yangi sinovda Chrome 158.0.8127.108 va Edge 158.0.4370.61 bir martadan ochildi. Ikkalasida ham 14 ta standart va 2 ta qo‘shimcha nom bitta parametrda tasdiqlandi. Har birida ikkita alohida kontekst, inglizcha va ruscha til hamda localStorage izolatsiyasi o‘tdi. Sinov sahifasi lokal javob bilan ishladi. Parol kiritilmadi.

Jarayonlararo qulf shu ikki sinovdan keyin qo‘shildi. U ikkita haqiqiy Node jarayoni va sun’iy jurnal bilan tekshirildi. Birinchi startdan keyin xato qayd etilganda ikkinchi jarayon startgacha bormadi. Toza holatda ikkinchi start birinchi o‘yin sinovi tugashidan oldin o‘tdi. Start istisno tashlaganda ham qayta tekshiruv bajarilib, qulf bo‘shadi.

25 ta .cjs fayli sintaksisi va ikkala kanalning parametr sinovi o‘tdi. To‘liq o‘yin regressiyasi va haqiqiy brauzerlarning parallel starti bajarilmadi. Ikki yakka sinov kelajakdagi barcha Chromium versiyalarida xato bo‘lmasligini kafolatlamaydi.

## Buyruqlar

Repo ildizidan brauzer ochmasdan tekshirish mumkin. Playwright odatiy joydan tashqarida bo‘lsa, `PLAYWRIGHT_PATH` o‘sha modulga ishora qilishi kerak.

~~~powershell
node Tests/Web/check-browser-config.cjs
node Tests/Web/check-launch-lock.cjs
node Tests/Web/windows-logon-events.cjs
~~~

Bir martalik haqiqiy sinov uchun `node Tests/Web/check-browser-once.cjs chrome` ishlatiladi. Jurnalni qayta tekshirgach, faqat ikkala son ham nol bo‘lsa, Edge alohida `node Tests/Web/check-browser-once.cjs msedge` bilan sinalishi mumkin. Yangi 4625 yoki 4740 paydo bo‘lsa, keyingi brauzer startlarini to‘xtating. Mavjud lokal o‘yin uchun beshta sinov guruhini birlashtirgan buyruq `node Tests/Web/check-regressions.cjs`.
