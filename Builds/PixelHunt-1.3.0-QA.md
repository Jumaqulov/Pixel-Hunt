# PixelHunt 1.3.0 · Menyu, pauza va sozlamalar

[Lokal o‘yin](http://127.0.0.1:8527/?play=1.3.0) · [WebGL ZIP](Release-1.3.0/PixelHunt-Web.zip) · [Manifest](Release-1.3.0/PixelHunt-manifest.json) · [Oldingi 1.2.0 hisoboti](PixelHunt-1.2.0-QA.md)

1.3.0 arxivini `python Tools/preview_pixelhunt.py --directory Builds/Release-1.3.0/PixelHunt-Web --port 8527` orqali oching. Quyidagi sinovlar shu versiya chiqarilgan paytga tegishli.

## Brauzerdan olingan kadrlar

[Barcha kadrlarni yonma-yon ko‘rish](Menus/index.html)

| Oyna | Bosh menyu | Saqlov bilan | Pauza | Sozlamalar |
|---|---|---|---|---|
| 320 × 568 | [O‘ynash](Menus/320-home.png) | [Davom etish](Menus/320-continue.png) | [Pauza](Menus/320-pause.png) | [Sozlamalar](Menus/320-settings.png) |
| 390 × 740 | [O‘ynash](Menus/390-home.png) | [Davom etish](Menus/390-continue.png) | [Pauza](Menus/390-pause.png) | [Sozlamalar](Menus/390-settings.png) |
| 907 × 510 | [O‘ynash](Menus/907-home.png) | [Davom etish](Menus/907-continue.png) | [Pauza](Menus/907-pause.png) | [Sozlamalar](Menus/907-settings.png) |

[Klaviaturada tanlangan tugma](Menus/907-focus.png) ikki rangli hoshiya bilan ajraladi. Telefon sinovida sensorli kiritish va 2× ekran zichligi emulyatsiya qilindi. Kadrlar CSS piksel o‘lchamida saqlandi.

## O‘yin oqimi

- **Bosh menyu.** Birinchi tashrifda Albomni ochish yoki sozlamani almashtirish kampaniyani boshlamaydi. Asosiy tugma o‘yinni bir bosishda ochadi. Qaytgan o‘yinchiga rasm nomi va raqami ko‘rinadi. Menyudagi Candy Heart va Copper Ant tasviri [Blender sahnasidan](../Art3D/render_menu.py) olingan. Doskada avvalgi 3D model ishlaydi.
- **Albom va otkritka.** Albom yopilganda uni ochgan ekran qaytadi. Tugallangan rasmda Keyingi rasm yoki Bosh menyu tanlanadi. Bosh menyuga chiqilganda keyingi yig‘ilmagan rasm taklif qilinadi. Barcha rasmlar yig‘ilgan bo‘lsa, oxirgi o‘ynalgan rasmni takrorlash mumkin.
- **Pauza.** Yuqori chapdagi tugma, P yoki Esc doskani to‘xtatadi. Pauzadan ochilgan sozlamalar va qayta boshlash tasdig‘i ham vaqtni to‘xtatib turadi. Tasdiq bekor qilinsa pauzaga qaytiladi. Bosh menyuga chiqishda yo‘ldagi yuklar va slotlar saqlanadi.
- **Sozlamalar.** 1× va 2× tanlovi doskadagi tezlik tugmasi bilan bog‘langan. Kamroq animatsiya rejimi kartalarning silkinishi, yaltirash, yuk tebranishi va uchqunlarni kamaytiradi. Pikselning yuk bo‘lib ko‘tarilishi, uyaga yetishi va hisob o‘zgarishi ko‘rinadi. Loyihada musiqa yoki ovoz effektlari yo‘q.
- **Klaviatura.** Strelkalar, Tab va Shift+Tab tanlovni o‘zgartiradi. Enter yoki bo‘sh joy tugmasi tanlovni ochadi. Esc ortga qaytaradi.

## Saqlov

Brauzerda kampaniya `pixelhunt.progress.v1`, sozlamalar `pixelhunt.settings.v1` kalitida. Yangi sozlama mavjud bo‘lmasa, eski saqlovdagi tezlik olinadi. Keyinchalik alohida sozlama ustun turadi. Saqlov brauzer profili va sayt manziliga bog‘liq. Sahifa yangilanganda avval bosh menyu ochiladi. Davom etish oxirgi izchil holatni tiklaydi.

## Tekshiruvlar

- [Menyu sinovi](../Tests/Web/check-menus.cjs) uch o‘lchamda yangi o‘yin, Albomdan qaytish, ikkala sozlama, yuk bilan pauza, tasdiqni bekor qilish, bosh menyuga chiqish, tiklash va qayta boshlashni tekshiradi. Pauza paytida yo‘llar, vaqt, yuk, navbat, kartalar va yetkazilgan piksellar solishtiriladi.
- [Versiyalararo sinov](../Tests/Web/check-menu-upgrade.cjs) 1.2.0 o‘yinida haqiqiy yukli saqlov yaratadi va uni 1.3.0 iframe oynasida ochadi. Eski tezlikni olish, yangi sozlamaning ustunligi va klaviaturada pauza tekshirildi.
- [Kampaniya](../Tests/Web/check-campaign.cjs), [eski saqlovlar](../Tests/Web/check-update.cjs), [oxirgi piksel](../Tests/Web/check-storage-boundaries.cjs) va [boshqaruv](../Tests/Web/check-edge-input.cjs) sinovlari yangi menyudan kirishni hisobga oladi.
- Edge’da 390 × 740 sensorli emulyatsiyada Candy Heart boshidan [otkritkagacha](Menus/390-postcard.png) o‘ynaldi. Albomdan qaytib Keyingi rasm orqali Sunny Daisy ochildi. Berry Swirl uchun oxirgi piksel qolgan sinov saqlovi ishlatildi. Tugallangan rasmdan bosh menyuga qaytganda [birinchi yetishmayotgan rasm](Menus/390-next.png) taklif qilindi. Saqlash bloklanganda o‘yin davom etdi va ogohlantirish chiqdi.
- C# qoidalar testida olti daraja yechildi. 142 ta Unity manba fayli manifestga kiritildi. ZIP 5 903 698 bayt. Lokal server, eksport va ZIP ichidagi olti fayl solishtirildi. [Eski taqqoslash sahifasidagi](Visual/compare.html) juft rasm va videolar brauzerda ochildi.

## Takrorlash

[Loyiha papkasidan](../README.md) joriy serverni ishga tushiring. Versiyalararo sinov uchun boshqa terminalda 8526 portidagi 1.2.0 serveri ham kerak. Node sinovlari Playwright paketini ishlatadi. Paket boshqa joyda bo‘lsa, PLAYWRIGHT_PATH orqali yo‘lini bering.

~~~powershell
python Tools/preview_pixelhunt.py
python Tools/preview_pixelhunt.py --directory Builds/Release-1.2.0/PixelHunt-Web --port 8526
~~~

Serverlar ishlayotganda alohida terminalda bajaring.

~~~powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
python Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
node Tests/Web/check-menus.cjs
node Tests/Web/check-menu-upgrade.cjs
node Tests/Web/check-campaign.cjs phone
node Tests/Web/check-edge-input.cjs
node Tests/Web/check-storage-boundaries.cjs
node Tests/Web/check-update.cjs
~~~

Haqiqiy Android va iPhone, Safari, turli qurilmalar orasida sinxronlash va CrazyGames saytida ishlash tekshirilmadi. Oltita darajaning hammasi brauzerda boshidan oxirigacha qayta o‘ynalmadi. Paket lokal foydalanish uchun tayyorlandi.
