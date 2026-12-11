# PixelHunt 2.12.0 QA & Build Manifest

- `productVersion: "2.12.0"`
- `AndroidBundleVersionCode: 31`
- **Build Target** — WebGL (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive** — `Builds/PixelHunt-Web.zip` (`8128221` bayt)
- **Archive SHA-256** — `05b04185d30824fa03193f50e6eb1ba4e1a47a6db03fe25ca11a7d114de6c673`
- **Source Inventory** — `211` ta Unity manba fayli va `7` ta WebGL fayli

## 2.12.0 o‘zgarishlari

- Tasdiqlangan o‘nta mozaika 21–30-darajalarga kiritildi. Har bir doska avvalgisidan kattaroq. O‘yin qoidalari bilan tekshirilgan beshinchi slotdagi yutqazdiradigan tanlovlar 15 tadan 24 tagacha oshadi.
- Albom uch sahifada 30 ta otkritkani ko‘rsatadi va jami 90 tagacha yulduzni saqlaydi. Eski saqlovda 20 ta otkritka to‘plangan bo‘lsa, 21-daraja ochiladi. Avvalgi daraja qayta o‘ynalayotgan holat ham saqlanadi.
- v3 saqlovida `stars` 1–26-darajalarning yulduzlarini saqlaydi. `starsHigh` 27–30-darajalarni qamrab oladi. Ikkala son JavaScript orqali JSON qayta yozilganda aniq qoladi.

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
| 21 | Marjon toshbaqasi | 42 × 47 | 1974 | 15 |
| 22 | Kuzgi poyezd | 43 × 47 | 2021 | 16 |
| 23 | Qutb mayog‘i | 43 × 48 | 2064 | 17 |
| 24 | Sahro karvoni | 44 × 48 | 2112 | 18 |
| 25 | Zumrad tovus | 44 × 49 | 2156 | 19 |
| 26 | Osma bog‘lar | 45 × 49 | 2205 | 20 |
| 27 | Yulduz kiti | 45 × 50 | 2250 | 21 |
| 28 | Chiroqlar bozori | 46 × 50 | 2300 | 22 |
| 29 | Chaqmoq ko‘prigi | 46 × 51 | 2346 | 23 |
| 30 | Olovli feniks | 47 × 51 | 2397 | 24 |

21–30 yechimlari `390 × 740 / 60 FPS`, `907 × 510 / 30 FPS` va `320 × 568 / 45 FPS` harakat simulyatsiyalarida ham o‘tdi. Har bir sinovda 24 tagacha chumoli bir vaqtda yurdi va ikkala bonus slot qulflangan edi. 1–20-darajalarning doskalari, qutilari va palitrasi `HEAD` bilan solishtirildi.

2.12.0 WebGL yig‘ilmasida `late-five-slot-clear` 21-darajani boshidan oxirigacha beshta slot bilan o‘ynadi. `1974 / 1974` piksel uyaga yetdi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Sinovda tezlashtirilgan brauzer soati va bepul `2×` zaryadi ishlatildi. `late-endings` barcha o‘nta yangi darajada oxirgi pikselni yetkazishni, keyingi rasmga hamda yakuniy albomga o‘tishni tekshirdi.

2.11.0 WebGL yig‘ilmasida 11-daraja boshidan oxirigacha o‘ynaldi. `1224 / 1224` piksel yig‘ildi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Faqat beshta asosiy slot va bepul `2×` zaryadi ishlatildi. Birinchi sinov quti tashilishi davom etayotganda 70 soniyalik chegaraga yetdi. Qayta sinovda piksellar kelishi kuzatildi va daraja to‘liq yakunlandi.

## Slotlar joylashuvi va reklama sinovi

2.11.1 da Chrome `158.0.8127.108` va CrazyGames SDK maketi bilan `320 × 568`, `390 × 740` hamda `907 × 510` o‘lchamlarida sinov o‘tdi. Yetti slot bitta qatorda ko‘rindi. O‘ng slot birinchi bo‘lib ochildi, quti va chumolilar bilan birga saqlovdan tiklandi. Chap slot keyingi reklama bilan ochildi. Xato va takroriy SDK javoblari qo‘shimcha slot ochmadi. Raund qayta boshlanganda ikkala slot ham qulflandi. 2.12.0 da `390 × 740` sinovi qayta o‘tdi.

## Yulduz saqlovi va albom sinovi

- `album-expansion` va `album-expansion-30` eski 10 hamda 20 otkritkali saqlovlardan 11 va 21-darajaga o‘tishni tasdiqladi. `album-replay-migration` avvalgi daraja qayta o‘ynalayotganda doska va yulduzlar saqlanishini tekshirdi.
- `campaign-finale` WebGL’da 30-darajani oxirgi pikselidan yakunladi. O‘yin `30 / 30` otkritka va `90 / 90` yulduzni ko‘rsatdi, albomning uch sahifasi ochildi. Sahifa qayta yuklanib o‘yin davom ettirilganda yulduzlar qiymati saqlangan edi.

## Eksport tekshiruvi

- Unity `6000.3.10f1` orqali `MosaicBurrow.Editor.BurrowBuild.Web` muvaffaqiyatli yakunlandi.
- `Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` ZIP, manifest va lokal server fayllarining mosligini tasdiqladi.
- `Tests/Web/check-browser-config.cjs` Chrome va Edge test sozlamalarini tekshirdi.
- `Tests/Web/check-regressions.cjs` orqali 2.12.0 uchun tanlangan Chrome ssenariylarining 12/12 tasi o‘tdi.
- 2.11.1 uchun tanlangan Chrome ssenariylarining 9/9 tasi, jumladan bonus slotlar va albomning avvalgi ikki sahifasi o‘tgan.

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`, 2.12.0)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `5e6250ce0aa3dc7150f7b2fe20ed0185002aac80400a759550e6a2dc326ce084` |
| `Build/PixelHunt-Web.framework.js.gz` | `7b50fee1107b35de91bf1e023493602d5f4719f8551d62d607e1a86d78caa2c1` |
| `Build/PixelHunt-Web.loader.js` | `fee99c95861ef6d578d413ffb85521508d9130fd91c224e77a2a5f2f017c3abd` |
| `Build/PixelHunt-Web.wasm.gz` | `529c35ce5c3e4c96d9f11e02bd61f0b2342015cfd1108f925c8ede95b4e753e1` |
| `index.html` | `6ef06450560a0d7df60a1b09f00d2954cf896b816ae57d237b28bc45ed6e0918` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
