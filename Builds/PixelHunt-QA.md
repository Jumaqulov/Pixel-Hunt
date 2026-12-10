# PixelHunt 2.9.6 QA & Build Manifest

- `productVersion: "2.9.6"`
- `AndroidBundleVersionCode: 26`
- **Build Target** — WebGL (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive** — `Builds/PixelHunt-Web.zip` (`8069753` bayt)
- **Archive SHA-256** — `4d54524de295f8418c1522abab9527c4170edbdf805d07d904647940e3969609`
- **Source Inventory** — `211` ta Unity manba fayli va `7` ta WebGL fayli

## 2.9.6 Change Summary

- Yordam ishlatilganda yoki reklama orqali to‘ldirilganda qoldiq darhol saqlanadi. Daraja davom ettirilganda `0` ham tiklanadi. `hintsLeft` maydoni yo‘q eski v3 saqlovi standart 3 ta yordam bilan ochiladi.
- Muvaffaqiyatli reklama joriy energiyaga `+2` qo‘shadi. Reklama davomida taymerdan olingan energiya va keyingi tiklanishgacha o‘tgan vaqt saqlanadi. Balans `5/5` bilan chegaralanadi.

## Verification Log (`2.9.6`)

1. `Tools/test_rules.ps1` **PASS** — 10/10 daraja. Mukofot va taymerning bir vaqtdagi ishlashi, energiya chegarasi va tiklanish vaqti ham tekshirildi.
2. `Tests/Web/check-browser-config.cjs` **PASS** — Chrome va Edge parametrlari hamda vaqtinchalik profillar tekshirildi.
3. 2.9.5 WebGL’da `hint-persistence` yo‘qolgan yordam qoldig‘ini, `energy-regen-during-ad` esa taymer +1 bergach reklama mukofoti qo‘shilmaganini qayta ko‘rsatdi.
4. Unity `6000.3.10f1` orqali `MosaicBurrow.Editor.BurrowBuild.Web` **PASS** (`exit 0`).
5. `Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` **PASS** — lokal server, eksport fayllari, ZIP va manifest o‘zaro mos.
6. `node Tests/Web/check-regressions.cjs` **PASS** — Chrome `158.0.8127.108` da tanlangan 18/18 ssenariy. Eski va buzilgan saqlovlar, SDK javoblari, bepul qayta urinish va Berry Kitty ochilishi ham tekshirildi.
   - `hint-persistence` — qoldiq `3 → 2 → 1 → 0` bo‘yicha kamaydi va har safar sahifa qayta yuklanganda tiklandi. Reklamadan qolgan yordam ham saqlandi.
   - `energy-regen-during-ad` — sinov reklamasi paytida balans `0 → 1 → 3` bo‘ldi. Taymerning boshlanish vaqti saqlandi va takroriy reklama javobida balans `3/5` bo‘lib qoldi.

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `94aa709c39c558cf39a76dce3a7c29d55db5b4bae621e9d3686d60cfb46ad487` |
| `Build/PixelHunt-Web.framework.js.gz` | `61c45ba3c015451568eae9af6087a1e96503ed158012ca3e07a925bc767c5525` |
| `Build/PixelHunt-Web.loader.js` | `633771a6cda8fe7d809eef178f37adb3a31afba7e45618fb3a6cbd88031aa8b2` |
| `Build/PixelHunt-Web.wasm.gz` | `f6d21c477ef1fc790b7dbaea568c546f4b9ba6f7c0cf943ec348e4215536a71e` |
| `index.html` | `4b962cdeea04e419fba81f4a9c19977bf6e6b17f7926ad39838dc4aa134ce868` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
