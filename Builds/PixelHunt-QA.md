# PixelHunt 2.10.0 QA & Build Manifest

- `productVersion: "2.10.0"`
- `AndroidBundleVersionCode: 28`
- **Build Target** — WebGL (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive** — `Builds/PixelHunt-Web.zip` (`8070248` bayt)
- **Archive SHA-256** — `fb5f1d0c4b276bfbe0802bcdeb4ca5f61b966c993828dc56f8ccbd66d5d6357d`
- **Source Inventory** — `211` ta Unity manba fayli va `7` ta WebGL fayli

## 2.10.0 Change Summary

- Hint va `2×` tugmalari qoldiqni ko‘rsatadi. Qoldiq tugaganda `+` chiqadi. Har bir muvaffaqiyatli reklama tanlangan turdan bitta foydalanish huquqini beradi va uni saqlaydi.
- `2×` bir zaryadni sarflab joriy raund oxirigacha ishlaydi. Yangi urinish va keyingi raund `1×` dan boshlanadi. Kampaniya bo‘yicha zaxiradagi zaryad saqlanadi.
- Oxirgi quti qo‘yilganda `AUTO 2×` bepul ishga tushadi. Sozlamalar joriy tezlikni ko‘rsatadi.

## Verification Log (`2.10.0`)

1. `Tools/test_rules.ps1` **PASS** — barcha 10 daraja, jo‘nash va slotni qayta ishlatish qoidalari tekshirildi.
2. `Tests/Web/check-browser-config.cjs` **PASS** — Chrome va Edge parametrlari hamda vaqtinchalik profillar tekshirildi.
3. Unity `6000.3.10f1` orqali `MosaicBurrow.Editor.BurrowBuild.Web` **PASS** (`exit 0`).
4. `Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` **PASS** — lokal server, eksport fayllari, ZIP va manifest o‘zaro mos.
5. Lokal `?cgMock=1` reklama maketi **PASS** — `390 × 740` ekranda ikkala `+` nishoni, bittadan mukofot va alohida bosish orqali foydalanish tekshirildi.
6. `node Tests/Web/check-regressions.cjs` **PASS** — Chrome `158.0.8127.108` da tanlangan 23/23 ssenariy.
   - `hint-persistence` va `hint-no-ad` — bir martalik `+1` mukofot, keyingi bosishda sarflanish, qoldiqning tiklanishi va eski ogohlantirishning olib tashlanishi tekshirildi.
   - `speed-boost` — zaryad sarflangach `2×` faol qoldi. Qayta ochilgan raundda tezlik tiklandi, keyingi raund `1×` dan boshlandi. Saqlangan zaryad keyingi raundga o‘tdi.
   - `speed-auto-finale` — oxirgi qutidagi avtomatik tezlik o‘lchovi `2,005×` bo‘ldi, zaxira `1` bo‘lib qoldi.
   - Eski saqlovlar, energiya mukofoti, quti jo‘nashi, menyular va SDK javoblari ham tekshirildi.

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `a359503502b8c785d0714b889695555c04633f982e052724f49856db40875f93` |
| `Build/PixelHunt-Web.framework.js.gz` | `9a83862bd875fe083ee6a4cf8e8569c921279a342a9bbd336975a402069852e5` |
| `Build/PixelHunt-Web.loader.js` | `da0b0f538ba8806c173a6db0f682c68aac7b44a29369af7ac448c485da8d0a8c` |
| `Build/PixelHunt-Web.wasm.gz` | `2085604395b47e770ebc852316c8981685de3a33f7080d8189917614ca687d78` |
| `index.html` | `400e103da0c5aac7811c28aeea30b600356893dd9531a59b18a395a08d0b47c6` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
