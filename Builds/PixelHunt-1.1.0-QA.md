# PixelHunt 1.1.0

[Mahalliy o‘yin](http://127.0.0.1:8524/?play=1.1.0) · [Unity WebGL paketi](QA-1.1.1/old/PixelHunt-Web.zip) · [Fayllar nazorat yig‘indilari](QA-1.1.1/old/PixelHunt-manifest.json)

Server ishlamayotgan bo‘lsa, loyiha papkasida `python Tools/preview_pixelhunt.py --port 8524 --directory Builds/QA-1.1.1/old/PixelHunt-Web` buyrug‘ini ishga tushiring. Brauzerda yuqoridagi havolani oching. Saqlangan o‘yinni davom ettirish uchun o‘sha brauzer profili, manzil va portdan foydalaning.

## 1. Boshlang‘ich darajalar

| Tartib | Rasm | Piksel | Karta | Joy | O‘yinchi o‘rganadigan qoida |
|---|---|---:|---:|---:|---|
| 1 | Candy Heart | 49 | 3 | 2 | Yoritilgan kartani tanlang. Birinchi piksel olingach, ichkaridagi qizil rang ochiladi. |
| 2 | Sunny Daisy | 90 | 6 | 2 | Sariq kartani erta tanlasangiz, ikki burchakdan so‘ng markaz yopiq qoladi. Gulbarglar uchun bo‘sh joy kerak. |
| 3 | Moon Cat | 132 | 9 | 3 | Bir nechta joyni va takroriy ranglarni boshqaring. |
| 4 | Berry Swirl | 1 584 | 70 | 5 | Uchta otkritkadan so‘ng katta rasm ochiladi. |

Har bir rasm uchun avtomatik test kamida bitta to‘liq yechimni tekshiradi. Birinchi rasmning 45–60 soniyalik mo‘ljali inson qatnashgan o‘yin sinovi bilan hali tasdiqlanmagan.

## 2. Kartalar va boshqaruv

[Yoritilgan birinchi yurish](Campaign/phone-tutorial.png) · [Yordam](Campaign/phone-hint-live.png) · [Yopiq karta](Campaign/phone-blocked.png) · [Band joylar](Campaign/phone-full.png)

Yashil belgi kartani ishlatish mumkinligini ko‘rsatadi. Qulf turganida unga mos bo‘sh nishonga yo‘l yo‘q. Barcha joylar band bo‘lsa, kartalarda pauza belgisi chiqadi. Yordam karta va yo‘li ochiq piksellarni yoritadi. Hisobdagi birinchi son boshqa chumolilar band qilmagan ochiq piksellarni bildiradi. Ikkinchi son shu rangdan doskada qancha qolganini ko‘rsatadi.

Istalgan ko‘rinib turgan qatordan yo‘li ochiq rangni bosish mumkin. Klaviaturadagi 1–5 yuqori qatordagi tegishli ustunni tanlaydi. Band joyni bossangiz, hali topshirilmagan ishning bo‘sh qismi kartaga qaytadi. Yo‘lga chiqqan chumolilar yukini olib keladi. 390 × 740 oynada karta bosish maydoni balandligi darajaga qarab taxminan 45 yoki 61 CSS piksel.

## 3. Otkritkalar va saqlash

[Birinchi otkritka](Campaign/phone-postcard.png) · [Albom](Campaign/phone-album.png)

Oxirgi piksel inga kelganda rasm albomga qo‘shiladi. «Keyingi rasm» navbatdagi darajani ochadi. «Albom» orqali yig‘ilgan otkritkalarni kattalashtirib ko‘rish mumkin.

Progress brauzerning `localStorage` xotirasida `pixelhunt.progress.v1` kaliti ostida saqlanadi. Bitta yozuvda ochilgan darajalar, albom, kartalar, band joylar, yetkazilgan piksellar, navbatdagi va yo‘ldagi chumolilar saqlanadi. O‘yin holati o‘zgarganda va harakat paytida taxminan soniyasiga bir marta yoziladi. Qayta yuklanganda harakat oxirgi saqlangan nuqtadan davom etadi. Brauzer yozishni rad etsa, «Saqlanmadi» chiqadi. Brauzer ma’lumotlarini tozalash bu nusxani ham o‘chiradi. CrazyGames Data SDK loyihaga ulanmagan. Bulut sinxronizatsiyasi va platformada nashr qilish amalga oshirilmagan.

## Tarixiy tekshiruvlar

Quyidagi buyruqlar 1.1.0 chiqarilgan paytdagi holatni tasvirlaydi. Bugungi testlar va 8523 portidagi paket [joriy versiyaga](PixelHunt-QA.md) tegishli. Eski versiyani alohida portda ochish saqlovlarni ajratadi.

Loyiha ildizida Unity o‘rnatilgan Windows uchun `./Tools/test_rules.ps1` yoki .NET 8 SDK bilan `dotnet run --project Tests/BerryTray` ishlaydi. Brauzer sinovlari Node.js, Playwright, Chrome va Edge bilan ishlaydi. Zarur bo‘lsa `PLAYWRIGHT_PATH` orqali Playwright moduli papkasini ko‘rsating. Har bir sinov yangi brauzer profilidan foydalanadi.

```powershell
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-campaign.cjs
node Tests/Web/check-storage-boundaries.cjs
python Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
```

Birinchi uchta rasm brauzerda ketma-ket o‘ynaldi. Berry Swirl to‘liq yechimi C# testida tekshirildi. Brauzerda uning ochilishi va davom etishi tekshirildi. Yakuniy otkritka uchun alohida sinov profilida bitta piksel qolgan sun’iy holatdan foydalanildi. Telefon tekshiruvi sensorli ekran emulyatsiyasida o‘tkazildi.

## 1.1.0 sinov natijalari

- 390 × 740 Edge sinovida Candy Heart 1x rejimida birinchi bosishdan boshlab 54,8 soniyada tugadi. Avtomatik sinov paytida sahifa ham yangilandi. Bu inson o‘yin tezligi bo‘yicha o‘lchov hisoblanmaydi.
- 907 × 510 Chrome iframe ichida klaviatura, joy tanlash, yopiq kartani rad etish, rangni qaytarish va qayta boshlash tekshirildi. Alohida bir xil yo‘l sinovida birinchi piksel 1x rejimida taxminan 1,63 soniyada, 2x rejimida 0,89 soniyada keldi.
- Ochiq yo‘l, bir pikselni ikki marta band qilishdan himoya, karta miqdori, inventar va har to‘rt darajaning yechimlari C# sinovlaridan o‘tdi. Berry Swirl bitta va beshtagacha joy ishlatilgan ikki tartibda tekshirildi.
- [Xotira to‘la bo‘lgandagi ekran](Campaign/quota.png) va [oxirgi piksel sinovi](Campaign/fixture-final.png) alohida brauzer profillaridan olindi.
- Paket 5 061 084 bayt. SHA-256 qiymati `d15deda42cbf717c92c6b3c7fa198aefb37e4edac5174bd9c052b4e637e97cc1`. ZIP ichidagi fayllar ochib tekshirildi. Serverdagi 6 faylning baytlari ham paket bilan bir xil.
- [Uchta otkritka yig‘ilgan albom](Campaign/desktop-three-collected.png) va [ochilgan Berry Swirl](Campaign/desktop-berry.png) ketma-ket brauzer sinovidan olindi. Oxirgi qayta yuklashda ikki piksel yetkazilgan, oltitasi yo‘lda edi.
