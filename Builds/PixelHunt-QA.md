# PixelHunt 2.9.5 QA & Build Manifest

- **productVersion**: `"2.9.5"`
- **AndroidBundleVersionCode**: `25`
- **Build Target**: `WebGL` (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive**: `Builds/PixelHunt-Web.zip` (`8069487` bytes)
- **Archive SHA-256**: `17db2a40c7d0c0d526b11662bbc206706bd73b08fe2a0c0c5177d9cfd7fcc992`
- **Source Inventory**: `211` Unity source files, `7` WebGL build files

## 2.9.5 Change Summary

- **Barcha ekran o‘lchamlarida modallarni vertikal markazlash (`BurrowHud.cs`, `MenuUI.cs`, `PostcardUI.cs`, `Tests/Web/player.cjs`)**:
  - «No moves left» (`Retry`) va «Restart?» (`RestartDialog`) modallari `l.Stage.center.y` o‘rniga butun ekran markazi `l.Height * 0.5f` bo‘yicha (yuqori lenta uchi va kabinet pasti simmetrik joylashgan holda) markazlashtirildi.
  - `MenuUI.Panel` (Pauza, Energiya, Sozlamalar), `DrawAdOverlay` va `PostcardUI` (`Complete`, `Album`, `Detail`) kabinet hamda lenta koordinatalari `y = 250` (`360×500`) va `y = 340` (`360×680`) o‘qlari atrofida to‘liq vertikal simmetriyaga keltirildi.
- **Oldingi jamlanma yangilanishlar (`2.8.0` – `2.9.4`)**:
  - `2.9.4`: `ModalBlur.shader` 4 bosqichli Gaussian blur + yarim shaffof quyuq ko‘k parda + qirollik kabineti modallari.
  - `2.9.3`: Oltin hoshiyali 3D stadium-kapsula tugmalar (`EnamelKey.shader`, `EnamelKey.cs`).
  - `2.9.2`: `PostcardUI.MakePicture` Albom/Detal/G‘alaba otkritkalarida `18×18` 3D emalli piksellar (`FilterMode.Trilinear`).
  - `2.9.1`: `TrayArt/star.png` (`256×128`) bo‘rtma 3D oltin yulduz va uyalari.
  - `2.9.0`: Pastki ta’minot bo‘shaganda avtomatik `2×` (`AUTO`) yakuniy tezlik.
  - `2.8.0`: Har 10 daqiqada `+1 ⚡` avtomatik energiya tiklanishi va `+N` nishonini olib tashlash.

## Verification Log (`2.9.5`)

1. `Tools/test_rules.ps1`: **PASS** — 10/10 levels validated (`ChooseHintLane` full-clear verified across L01–L10, `16` pigments).
2. `Tests/Web/check-browser-config.cjs`: **PASS** — `chrome` & `msedge` Playwright defaults, profile restrictions, log gate, and entry point scan PASS.
3. `Tests/Web/player.cjs` (`validatePreviousDeals()`): **PASS** (`V3_DEALS_OK`).
4. `MosaicBurrow.Editor.BurrowBuild.Web`: **PASS** (`UNITY_EXIT=0`, 1m27s).
5. `Tools/package_pixelhunt.py`: **PASS** (`8069487` bytes, `211` source + `7` WebGL files).

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `5b23219946df1b5a11253de9f249c8815dc342161a4c1d3c19ffc95ec752eed2` |
| `Build/PixelHunt-Web.framework.js.gz` | `b624f7907bc75e4852845a7a90dcf8f95a8d0c62cec59c80b3a966d49e293278` |
| `Build/PixelHunt-Web.loader.js` | `0a68e23e9cdccf9263b587be9d9c1b1e4ae1dc6566add3e7ffc14a1e8a6c9220` |
| `Build/PixelHunt-Web.wasm.gz` | `71fe493c0dc1ca5e807e9f2fb5ce95c4b98308073908ca172ad5f99577bf731c` |
| `index.html` | `48ffc53ac8edc2208ed79d2ced4ae77f5a84b98b338f98992bdc68d0cbfdfa8e` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
