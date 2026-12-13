# PixelHunt 2.15.11 · Sozlamalar va albom

Sozlamalar oynasida beshta qator bir xil kenglikda. Til tanlash va ovoz tugmalari qator chegarasidan chiqmaydi. Albomda sahifa raqami uchun oxirgi qator bilan tugmalar orasida 33 birlik joy qoldirildi. Kartani kattalashtirish va bosqich natijasi oynalari 360 × 680 o‘lchamda qoldi.

### WebGL tekshiruvi

Jadvaldagi masofalar WebGL kadrining piksellarida o‘lchandi. Birinchi ustunda brauzerning ko‘rinadigan maydoni berilgan. Telefon va planshet uchun brauzerda mobil ko‘rinish sinovdan o‘tdi. 393 va 1917 pikselli enlar brauzerda bir piksel yuqoriga yaxlitlandi.

| Ekran | WebGL kadri | Qator chetidan ramkagacha eng kam och fon | Sahifa raqamidan tugmagacha |
|---|---|---:|---:|
| 320 × 568 | 360 × 639 | 8 | 11 |
| 394 × 695 | 443 × 782 | 9 | 14 |
| 844 × 390 | 950 × 439 | 7 | 12 |
| 768 × 1024 | 648 × 864 | 14 | 14 |
| 1024 × 768 | 864 × 648 | 10 | 12 |
| 907 × 510 | 907 × 510 | 9 | 11 |
| 1366 × 768 | 1366 × 768 | 13 | 19 |
| 1918 × 976 | 1918 × 976 | 16 | 25 |

2.15.10 dagi telefon va kompyuter kadrlarida qator bilan ramka orasida och fon qolmagan, sahifa raqamidan tugmagacha esa 1 piksel qolgan edi. 2.15.11 da uchta ekran o‘lchamida til, ovoz va animatsiya sozlamalari tekshirildi. Ikkinchi sahifaning tasviri «2 / 5» yozuvini bosgandan, otkritkani ochib qaytgandan va uchinchi sahifaga o‘tib qaytgandan keyin boshlang‘ich tasvir bilan pikselma-piksel mos keldi.

Ushbu hujjatdagi sinov kadrlari lokal `Builds` papkalarida saqlanadi. 2.15.11 uchun papka `Builds/UI-2.15.11`. Git’da hisobot va joylashuv sinovlari saqlanadi.

# PixelHunt 2.15.9 · Yukning ko‘rinishi

Mozaikadagi piksel ko‘tarila boshlaganda o‘z o‘lchamida qoladi. Ko‘tarilish oxirida hoshiyasi bilan birga 6- va 17-bosqichlarda 1,4 dona, 50-bosqichda 1,68 dona kenglikka yetadi. To‘q tashqi chiziq yorug‘ fonda, oqish ichki chiziq to‘q chumoli ustida yukning chegarasini ajratadi. Telefonning mayda kataklarida chiziqlar bir-biriga qo‘shilib ko‘rinishi mumkin.

### Kadrlar

Har bir juftlik bir xil sinov holatidan tiklandi. Telefon va planshet o‘lchamlari brauzerda taqlid qilindi. Fayllar lokal sinov papkasida. Telefon uchun 393 × 695, planshet uchun 768 × 1024, kompyuter uchun 1600 × 900 o‘lcham ishlatildi.

| Holat | WebGL o‘lchami | 2.15.8 | 2.15.9 |
|---|---|---|---|
| 6-bosqich, kam harakat rejimi | 648 × 864 | [Avval](Builds/Cargo-2.15.9/base-768-6-reduced.png) | [Keyin](Builds/Cargo-2.15.9/new-768-6-reduced.png) |
| 17-bosqich boshi | 443 × 782 | [Avval](Builds/Cargo-2.15.9/base-394-17-open.png) | [Keyin](Builds/Cargo-2.15.9/new-394-17-open.png) |
| 17-bosqich oxiri | 443 × 782 | [Avval](Builds/Cargo-2.15.9/base-394-17-late.png) | [Keyin](Builds/Cargo-2.15.9/new-394-17-late.png) |
| 50-bosqich boshi | 443 × 782 | [Avval](Builds/Cargo-2.15.9/base-394-50-open.png) | [Keyin](Builds/Cargo-2.15.9/new-394-50-open.png) |
| 50-bosqich oxiri | 443 × 782 | [Avval](Builds/Cargo-2.15.9/base-394-50-late.png) | [Keyin](Builds/Cargo-2.15.9/new-394-50-late.png) |
| 17-bosqich boshi | 1600 × 900 | [Avval](Builds/Cargo-2.15.9/base-1600-17-open.png) | [Keyin](Builds/Cargo-2.15.9/new-1600-17-open.png) |
| 17-bosqich oxiri | 1600 × 900 | [Avval](Builds/Cargo-2.15.9/base-1600-17-late.png) | [Keyin](Builds/Cargo-2.15.9/new-1600-17-late.png) |

# PixelHunt 2.15.8 · Qayta boshlash belgisi

**Natija.** O‘yin paneli, pauza va energiya tugaganda chiqadigan ikkala oynada bir xil oltin strelka ishlatiladi. Foydalanuvchi namunasi 177 × 171 pikselli kesma. To‘liq ekran o‘lchami va qurilma zichligi noma’lum. Yangi [128 × 128 tasvir](Unity3D/Assets/Burrow/Resources/TrayArt/restart.png) rang va yorug‘lik bo‘yicha [energiya belgisiga](Unity3D/Assets/Burrow/Resources/TrayArt/bolt.png) moslandi.

### Kadrlar

Har bir juftlik bir xil 17-bosqich holati, til va o‘lchamda olindi. WebGL kadrlari o‘z o‘lchamida solishtirildi. Telefon va planshet uchun qurilma piksel nisbati 3 deb berildi. O‘yin ichki aniqlikni cheklaydi. Telefonning 393 CSS pikselli eni brauzerda 394 ga yaxlitlandi. Fayllar lokal sinov papkasida.

| Holat | CSS o‘lchami | WebGL o‘lchami | 2.15.7 | 2.15.8 |
|---|---|---|---|---|
| O‘yin paneli, inglizcha | 1600 × 900 | 1600 × 900 | [Avval](Builds/Restart-2.15.8/base-1600-17-open.png) | [Keyin](Builds/Restart-2.15.8/new-1600-17-open.png) |
| O‘yin paneli, inglizcha | 393 × 695 | 443 × 782 | [Avval](Builds/Restart-2.15.8/base-394-17-open.png) | [Keyin](Builds/Restart-2.15.8/new-394-17-open.png) |
| Pauza, o‘zbekcha | 393 × 695 | 443 × 782 | [Avval](Builds/Restart-2.15.8/base-394-17-pause.png) | [Keyin](Builds/Restart-2.15.8/new-394-17-pause.png) |
| Bepul urinish, ruscha | 393 × 695 | 443 × 782 | [Avval](Builds/Restart-2.15.8/base-394-17-free.png) | [Keyin](Builds/Restart-2.15.8/new-394-17-free.png) |
| Bepul urinish, kengaytirilgan oyna, inglizcha | 768 × 1024 | 648 × 864 | [Avval](Builds/Restart-2.15.8/base-768-17-tall.png) | [Keyin](Builds/Restart-2.15.8/new-768-17-tall.png) |

### Kuzatuvlar

- **P2, 2.15.7.** Eski strelka uchi alohida uchburchakdek ko‘rinardi. Pauza va bepul urinish oynalaridagi oq belgi boshqa shaklda edi.
- **2.15.8.** Yaxlit egri strelka va yumaloq uchlar kichik o‘lchamda ham ajralib turadi. Ko‘k hoshiya oltin rangni ko‘k va yashil tugmalardan ajratadi. Strelka markazi shaffof.
- **Kadr tahlili.** O‘yin panelida farq faqat strelka sohasida. Kompyuterda 48 × 49, telefonda 26 × 27 piksel. Pauzada orqa fonning xiralashgan strelkasi ham yangilangan. Matn, shrift, chiziq oralig‘i, yozuvlar o‘lchami, tugmalar chegaralari va boshqa oltita menyu belgisida farq yo‘q.
- **Harakatlar.** Asosiy tugma va pauza menyusi tasdiqlash oynasini ochdi. Tasdiqlangach, band joy bo‘shadi. Har ikki bepul urinish tugmasi energiyani 0 dan 1 ga ko‘tardi. Kengaytirilgan variant lokal SDK sinovida ochildi. Brauzer konsolida xato qayd etilmadi. Jismoniy telefonlar sinovdan o‘tkazilmadi.

### Tekshiruv ro‘yxati

- [x] Bitta manba tasvirini barcha mavjud qayta boshlash belgilariga qo‘llash.
- [x] Eski generatordagi ikkinchi chizmani olib tashlash.
- [x] Panel va menyularni oldingi versiya bilan solishtirish, tugmalarni bosib ko‘rish.

final result: passed

---

# PixelHunt 2.15.7 · Pikselni ko‘tarish

**Natija.** 17-bosqichdagi firuza rangli yukning eni 32 pikseldan 14 pikselga tushdi. Mozaika eni taxminan 551 piksel, unda 38 ta ustun bor. Bir katak 14,5 pikselga to‘g‘ri keladi.

## Taqqoslash

Foydalanuvchi yuborgan 845 × 692 kadr o‘yinning bir qismini ko‘rsatadi. Asl ekran o‘lchami va piksel zichligi noma’lum. Namuna sifatida shu kadrdagi joyidan olinmagan piksel tanlandi. Ikki versiyani o‘lchash uchun ayni saqlovdan ochilgan WebGL kadrlarining o‘zaro mos juftliklari ishlatildi. PNG fayllari mahalliy sinov papkasida saqlangan.

| Bosqich va holat | Brauzer oynasi, CSS piksel | WebGL kadr, piksel | 2.15.6 | 2.15.7 |
|---|---|---|---|---|
| 17 · 13/1672 | 1600 × 900 | 1600 × 900 | [Avval](Builds/Cargo-2.15.7/base-1600-17-open.png) | [Keyin](Builds/Cargo-2.15.7/new-1600-17-open.png) |
| 17 · 13/1672 | 393 × 695 | 443 × 782 | [Avval](Builds/Cargo-2.15.7/base-394-17-open.png) | [Keyin](Builds/Cargo-2.15.7/new-394-17-open.png) |
| 50 · 2/3477 | 393 × 695 | 443 × 782 | [Avval](Builds/Cargo-2.15.7/base-394-50-open.png) | [Keyin](Builds/Cargo-2.15.7/new-394-50-open.png) |
| 6 · 7/784, kamroq animatsiya | 768 × 1024 | 648 × 864 | [Avval](Builds/Cargo-2.15.7/base-768-6-reduced.png) | [Keyin](Builds/Cargo-2.15.7/new-768-6-reduced.png) |

O‘lchovlar kadrning asl piksellarida olindi. Har bir juftlikda zichlik bir xil. Telefon sinovida brauzerning ichki eni 394 pikselga yaxlitlandi. Mobil rejim uchun qurilma piksel nisbati 3 qilib berildi. WebGL o‘yin sozlamalari orqali kadr o‘lchamini cheklaydi.

## Kuzatuvlar

- **P1, 2.15.6.** Yukning eni chumoli o‘lchamidan olingan. Kengayish, burilish va ikkita qo‘shimcha hoshiya mayda pikselni yanada yirik ko‘rsatgan.
- **2.15.7, qayta tekshiruv.** 17-bosqichning katta kadrida o‘ng tomondagi yuk markazidan o‘tuvchi y=535 satrida firuza rangli qism avval x=683–714, hozir x=693–706. Oq va qora hoshiya o‘lchovga kiritilmadi. Qirralar asl dona modeliga tegishli. Yuk ko‘tarilayotganda va burilishda tasvirning o‘lchami saqlanadi.
- **Umumiy ko‘rinish.** Matn, shrift, ko‘rsatkichlar, ranglar, qutilar soni, maydon va boshqaruv tugmalarining joylashuvi juftliklarda bir xil. Qo‘shimcha hoshiyasiz eng mayda yuklar xuddi o‘z rangidagi chumoli ustida kamroq ajraladi. Bu kutilgan natija.
- **Sinov.** Har bir holatda yuk bilan qaytayotgan chumolilar saqlovdan tiklandi. 17-bosqich Wi-Fi sinov havolasida ham beshta quti bilan ishga tushirildi. Brauzer konsolida xato qayd etilmadi. Jismoniy iPhone va Android qurilmalari tekshirilmadi.

## Tekshiruv ro‘yxati

- [x] Mozaika va yuk o‘lchamlarini tenglashtirish.
- [x] Kengayish va tashqi hoshiyalarni olib tashlash.
- [x] Tiklangan o‘yin, zich rasm va kamaytirilgan animatsiyani solishtirish.

final result: passed
