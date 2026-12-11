# PixelHunt 2.10.0 QA & Build Manifest

- **productVersion**: `"2.10.0"`
- **AndroidBundleVersionCode**: `26`
- **Build Target**: `WebGL` (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive**: `Builds/PixelHunt-Web.zip` (`8094566` bytes)
- **Archive SHA-256**: `552ca8f0b5415eb5a9b00b6d90a21b27792b017553417f2742a78960fedb91b6`
- **Source Inventory**: `211` Unity source files, `7` WebGL build files

## 2.10.0 Change Summary

- **10 ta yangi HD mozaika darajalari (`11–20`)**:
  - `Art3D/levels_11_20_data.json` va `Art3D/Previews-11-20/` (`Moonlit Hedgehog` `38×46` / `1748 px` dan `Royal Dragon King` `48×58` / `2784 px` gacha);
  - `Art3D/generate_10_levels.py` 1–10-darajalarni bit-aniqlikda saqlab qolgan holda 11–20-darajalarni hamda `TrySolve` + `ChooseHintLane` bilan tasdiqlangan `PUZZLE_QUEUES[11..20]` navbatlarini `BerryPicture.cs`, `BerryDeck.cs` va `LevelCatalog.cs` ga yozdi.
- **Kengaytirilgan progress, Albom va tungi studiya muhiti**:
  - `EnergyWallet.StarLedger`: 64-bit (`long`) yulduz maskasi (`MaxLevels = 30`, 20 daraja uchun `60 ★`);
  - `BurrowCampaign`: `Snapshot.stars` `long` formati va eski `10/10` (`unlocked == 9`) saqlovlarni 11-darajaga uzluksiz ko‘chirish;
  - `PostcardUI` & `BurrowRestart`: 2 sahifali Albom (`1–10` / `11–20`) va `SyncPage(LevelIndex)`, `1–10` sahifasi geometriyasi o‘zgarmagan;
  - `GladeArt` (`ApplyMood` `% 10`, `Tun 1–5`), `BurrowSound` (10 ta audio ohang), `Words` (11–20-darajalar uchun UZ/EN/RU nomlar) va `PuzzleSolver.ChooseHintLane` (`maxVisited = 4500`).

## Verification Log (`2.10.0`)

1. `Tools/test_rules.ps1`: **PASS** — 20/20 levels validated (`ChooseHintLane` full-clear verified across L01–L20, greedy 3/3 deadlock on L03–L20, `16` pigments, 64-bit `StarLedger` passed).
2. `Tests/Web/player.cjs` (`validatePreviousDeals()`): **PASS** (`V3_DEALS_OK 20` — Levels 1–10 bit-identical to `v3-2.2.4-deals.json`).
3. `Tests/Web/player.cjs` & `Tests/Web/check-campaign.cjs`: JS syntax check (`node -c`) **PASS** (`Tests/Web/check-browser-config.cjs` requires `playwright` package, not installed on this host).
4. `MosaicBurrow.Editor.BurrowBuild.Web`: **PASS** (`UNITY_EXIT=0`, `2m33s`).
5. `Tools/package_pixelhunt.py` & `--check --url http://127.0.0.1:8523`: **PASS** (`8094566` bytes, `211` source + `7` WebGL files).

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `7ea436b5bd79644f9fe2ab5990e5ff954bc7331aa8a0a542bf035d871bf67f13` |
| `Build/PixelHunt-Web.framework.js.gz` | `93618b4313e43dc5ab59744634b7665ea0c21ff2767ad0184c0126714e594930` |
| `Build/PixelHunt-Web.loader.js` | `9d376358332ecbedc56935cc9419887b3fdc37ea25207b356d39ba4278d3228c` |
| `Build/PixelHunt-Web.wasm.gz` | `e46a04a8acc07b5edcf0bec225d0afc4c845374e391bfa4c1c9f7994c360d90f` |
| `index.html` | `400e103da0c5aac7811c28aeea30b600356893dd9531a59b18a395a08d0b47c6` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
