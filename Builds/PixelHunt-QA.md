# PixelHunt 2.6.0

2.6.0 versiyada WebGL/mobil unumdorligi hamda **To‘lqin hissi (Wave Surge)** UX yangilandi: `Save()` chastotasi (`2.5 s`, ~20 yetkazish, quti qo‘yilishi, kutuvchi quti uyg‘onishi va pauza/fokus) bilan cheklandi; `BurrowHints` piksel yoritishi har kadrdagi 1024-hujayra siklidan `MosaicRoutes.Revision` bo‘yicha keshlangan 2 ta `Texture2D` maskaga (`2` draw call) o‘tkazildi; `MosaicRoutes.pathScratch` va `BurrowGame` `outPtsScratch`/`inPtsScratch` buferlari hamda `BurrowHud`/`MenuUI` satr/offsetlari qayta ishlatildi; `Route.Sample` binar qidiruvga va WebGL/mobil kamera `allowMSAA = false` ga o‘tkazildi; kutuvchi slot yo‘li ochilganda yalpiz (`#52FFB8`) chaqnash + tovush signali va uya yonida `+N` to‘lqin nishoni qo‘shildi. Barcha 10 ta darajada piksel mozaikalari (`Rows01..Rows10`) va quti tarkibi (`Order`, `Symbol`, `Size`) 100% saqlangan.

[Bosh sahifa](../README.md) · [O‘yin arxivi](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [2.5.1 QA arxivi](PixelHunt-2.5.1-QA.md)

## Keng qamrovli tekshiruvlar (2.6.0)

| Tekshiruv | Natija | Qamrov va dalillar |
| :--- | :--- | :--- |
| **Saqlash (Save) chastotasini optimallashtirish** | **O‘tdi** | `BurrowCampaign.cs`, `BurrowGame.cs`, `BurrowAnts.cs`: `Snapshot` sxemasi o‘zgarmadi (`version: 3`); `Save()` faqat `saveImmediate`, bo‘sh ishchi navbat, `deliveriesSinceSave >= 20` yoki `2.5 s` oraliqda ishlaydi |
| **Keshlangan Hint maskasi va GC/MSAA tozalovi** | **O‘tdi** | `MosaicRoutes.Revision` + `pathScratch`; `BurrowHints.RebuildHighlightStamps` (`2` draw call); `GladeArt`/`BurrowGame` WebGL `allowMSAA = false`; `Route.Sample` binar qidiruv; `BurrowHud` keshi & `OnGUI` yon ta’sirini tozalash |
| **To‘lqin hissi (`Wave Surge`) & `SyncPause`** | **O‘tdi** | `BurrowAnts.ActiveWaveCount` (`>= 4`), `BurrowHud` uya yonidagi `+N` nishoni, `SyncDock3D` yalpiz (`#52FFB8`) chaqnashi, `BurrowSound.SoundWaveUnlock`, `BurrowRestart.SyncPause` |
| **Qoida, solver va moslik testlari** | **100% O‘tdi** | `Tools/test_rules.ps1` (`MosaicRoutes.Revision`, non-aliasing `Delivery.Path`, `ChooseHintLane` 10/10), `V3_DEALS_OK` (`1..9`), `check-browser-config.cjs` (`PASS`) |
| **WebGL build & paketlash (`BurrowBuild.Web` + `--check`)** | **O‘tdi** | Unity `6000.3.10f1` (`UNITY_EXIT=0`), `package_pixelhunt.py --check --url http://127.0.0.1:8523` (`CHECK_EXIT=0`): **209** manba va **7** WebGL fayli mos |

## 10 ta daraja bo‘yicha boshqotirma va Hint natijalari (`Verify.cs`)

| Daraja | O‘lcham | Aktiv piksellar | Qutilar | Minimal/Solver natijasi (`TrySolve`) | Greedy (`first/most/largest`) | Tasodifiy mag‘lubiyat (`ready` / `blind`) | `ChooseHintLane` |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1. Juicy Watermelon | 26×26 | 322 | 15 | 1-slot o‘quv bosqichi | O‘tadi (o‘quv) | — | 100% to‘liq yechim |
| 2. Sweet Strawberry | 24×26 | 316 | 14 | `!1-slot`; `StrawberryTrace` 4 slotda | `first-ready` ≥3 slot ishlatadi | — | 100% to‘liq yechim |
| 3. Berry Kitty | 28×28 | 784 | 34 | `!1-slot`; 5 slotda to‘liq yechiladi | 3/3 deadlock @ 281 | 24/24 · 22/24 | 100% to‘liq yechim |
| 4. Happy Corgi | 28×28 | 784 | 31 | `!1-slot`; 3 slotda to‘liq yechiladi | 3/3 deadlock @ 81 | 10/24 · 18/24 | 100% to‘liq yechim |
| 5. Rainbow Husky | 28×28 | 784 | 32 | 4 slotda to‘liq yechiladi | 3/3 deadlock @ 124 | 12/24 · 12/24 | 100% to‘liq yechim |
| 6. Bamboo Panda | 28×28 | 784 | 34 | `!1-slot`; 3 slotda to‘liq yechiladi | 3/3 deadlock @ 98 | 7/24 · 17/24 | 100% to‘liq yechim |
| 7. Sunny Duckling | 28×28 | 784 | 34 | `!1-slot`; 2 slotda to‘liq yechiladi | 3/3 deadlock @ 43 | 14/24 · 10/24 | 100% to‘liq yechim |
| 8. Cozy Red Fox | 30×30 | 900 | 40 | `!1-slot`; 2 slotda to‘liq yechiladi | 3/3 deadlock @ 56 | 24/24 · 13/24 | 100% to‘liq yechim |
| 9. Ice Cream Bunny | 30×30 | 900 | 38 | `!1-slot`; 4 slotda to‘liq yechiladi | 3/3 deadlock @ 64 | 24/24 · 23/24 | 100% to‘liq yechim |
| 10. Tropical Parrot | 32×32 | 1024 | 39 | `!1-slot`; 3 slotda to‘liq yechiladi | 3/3 deadlock @ 180 | 16/24 · 6/24 | 100% to‘liq yechim |

## Paket va manifest

`productVersion: "2.6.0"`, `AndroidBundleVersionCode: 17`. Lokal qayta yig‘ilgan WebGL 2.6.0 paketi hajmi **8 042 528 bayt**, SHA-256 `008f2c5350cc0cb3d171742d5e4899dd8d870b99d2a44e3c995c8096c6c02953`. `package_pixelhunt.py --check --url http://127.0.0.1:8523` orqali **209** manba fayli va **7** WebGL fayli tekshirildi — lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [2.5.1 QA arxivi](PixelHunt-2.5.1-QA.md)
