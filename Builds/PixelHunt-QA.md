# PixelHunt 2.11.1 QA & Build Manifest

- `productVersion: "2.11.1"`
- `AndroidBundleVersionCode: 30`
- **Build Target** — WebGL (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive** — `Builds/PixelHunt-Web.zip` (`8091908` bayt)
- **Archive SHA-256** — `db5fb4c34d6a23b15da85b3dfb1b91c36587ceb1b43d97a1465f0a2461daac8e`
- **Source Inventory** — `211` ta Unity manba fayli va `7` ta WebGL fayli

## 2.11.1 o‘zgarishlari

- 11-darajadan boshlab beshta asosiy slot kichraytirildi va reklama slotlari qatorning ikki chetiga joylashtirildi. Yettita slot bir xil o‘lchamda va bitta ramkada ko‘rinadi.

## 2.11.0 o‘zgarishlari

- Kampaniyaga 11–20-darajalar va o‘nta original otkritka qo‘shildi. Albom ikki sahifa bo‘ldi.
- 11-darajadan boshlab har raundda beshta asosiy va ikkita qulflangan slot mavjud. Muvaffaqiyatli mukofotli reklama bosilgan slotni ochadi. Slot raundni davom ettirganda saqlanadi va yangi urinishga o‘tmaydi.
- 2.10.0 da yakunlangan albom saqlovi 11-darajadan davom etadi. Yulduzlar hisobi 20-darajagacha saqlanadi.

## Qiyinchilik va beshta slot bilan sinov

`Tools/test_rules.ps1` o‘yin ishlatadigan `ColorTray` va `MosaicRoutes` orqali har bir yangi darajani boshidan oxirigacha beshta slotda yechdi. Taxtadagi barcha piksellar uyaga yetdi. Sinov Yordamni ochilishda va to‘rtta slot band bo‘lgandagi tanlovda ham tekshirdi.

Qiyinchilik ko‘rsatkichi yechim davomida to‘rtta slot band turganda beshinchi slotga qo‘yilsa doskani tiqib qo‘yadigan turli qutilar soni. 10-darajada bu ko‘rsatkich 4 ta edi.

| Daraja | Mozaika | Doska | Piksellar | Yutqazdiradigan tanlovlar |
|---:|---|---:|---:|---:|
| 11 | Chiroqchi tipratikan | 34 × 36 | 1224 | 5 |
| 12 | Nilufar ko‘prigi | 34 × 38 | 1292 | 6 |
| 13 | Qo‘ziqorin qishlog‘i | 36 × 38 | 1368 | 7 |
| 14 | Shamol tegirmoni | 36 × 40 | 1440 | 8 |
| 15 | Suvosti g‘ori | 36 × 42 | 1512 | 9 |
| 16 | Billur koni | 38 × 42 | 1596 | 10 |
| 17 | Bulut kemasi | 38 × 44 | 1672 | 11 |
| 18 | Soat bog‘i | 40 × 44 | 1760 | 12 |
| 19 | Yulduz rasadxonasi | 40 × 46 | 1840 | 13 |
| 20 | Ajdar minorasi | 42 × 46 | 1932 | 14 |

Yechimlar bir vaqtda 24 tagacha chumoli ishlaydigan uchta taxminiy harakat jadvalida ham to‘liq o‘tdi. 1–10-darajalardagi mozaika va qutilar `HEAD` bilan tekshirildi.

2.11.0 WebGL yig‘ilmasida 11-daraja boshidan oxirigacha o‘ynaldi. `1224 / 1224` piksel yig‘ildi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Faqat beshta asosiy slot va bepul `2×` zaryadi ishlatildi. Birinchi sinov quti tashilishi davom etayotganda 70 soniyalik chegaraga yetdi. Qayta sinovda piksellar kelishi kuzatildi va daraja to‘liq yakunlandi.

## Slotlar joylashuvi va reklama sinovi

Chrome `158.0.8127.108` va CrazyGames SDK maketi bilan `320 × 568`, `390 × 740` hamda `907 × 510` o‘lchamlarida sinov o‘tdi. Yetti slot bitta qatorda ko‘rindi. O‘ng slot birinchi bo‘lib ochildi, quti va chumolilar bilan birga saqlovdan tiklandi. Chap slot keyingi reklama bilan ochildi. Xato va takroriy SDK javoblari qo‘shimcha slot ochmadi. Raund qayta boshlanganda ikkala slot ham qulflandi.

## Eksport tekshiruvi

- Unity `6000.3.10f1` orqali `MosaicBurrow.Editor.BurrowBuild.Web` muvaffaqiyatli yakunlandi.
- `Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` ZIP, manifest va lokal server fayllarining mosligini tasdiqladi.
- `Tests/Web/check-browser-config.cjs` Chrome va Edge test sozlamalarini tekshirdi.
- `Tests/Web/check-regressions.cjs` orqali tanlangan Chrome ssenariylarining 9/9 tasi o‘tdi. Browser ko‘nikmasi mavjud bo‘lmagani uchun loyiha Playwright sinovi ishlatildi.
- Brauzer sinovi eski o‘nta otkritkali saqlovdan 11-darajaga o‘tish, albomning ikkala sahifasi hamda 20-darajaning yakuni va yulduzlari qayta yuklanganda saqlanishini tasdiqladi.

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`, 2.11.1)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `52c6d3c0861a66f921ff92e4b8eec0dff5d5f68e69b6e96cf92697bb3e046549` |
| `Build/PixelHunt-Web.framework.js.gz` | `05828df90230212fd61f8365f67249a1d41ed0052d83da98ebb937373462ac55` |
| `Build/PixelHunt-Web.loader.js` | `527f2690ef1cac73af6bcfa192d9089367b3e0649817597af52dbeb453c06ca9` |
| `Build/PixelHunt-Web.wasm.gz` | `4b1491100975f8a5cb7afb79b847aac641c16b80397135bf46f530d3cb6ea57f` |
| `index.html` | `e60e57b0ca0a9b1222c329909ea24d9cd551b0b4b88164e4a85c5ab5d808e31e` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
