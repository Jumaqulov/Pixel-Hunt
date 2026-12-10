# PixelHunt 2.4.2

2.4.2 versiyada `Out of energy` oynasidagi matn kartasi va shrift o‘lchami modalning ichki oq maydoniga (`x = 40..320`, `wordWrap`) moslashtirildi. Shuningdek `2.4.0–2.4.1` dan `No moves left` lupa tuzatishi, 2–9-darajalardagi progressiv ko‘p slotli navbatlar, `PuzzleSolver` aqlli `Hint` tizimi hamda barcha 10 ta darajada piksel mozaikalari (`Rows01..Rows10`) va quti tarkibi (`Order`, `Symbol`, `Size`) 100% saqlangan.

[Bosh sahifa](../README.md) · [O‘yin arxivi](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [2.3.0 QA arxivi](PixelHunt-2.3.0-QA.md)

## Keng qamrovli tekshiruvlar (2.4.2)

| Tekshiruv | Natija | Qamrov va dalillar |
| :--- | :--- | :--- |
| **`Out of energy` modal matn kartasi** | **O‘tdi** | `MenuUI.cs` da karta eni `280` (`x = 40..320`) ga moslandi, `15/13` shrift va `NoteText` (`wordWrap`) bilan barcha tillarda modal chetidan chiqmasligi ta’minlandi |
| **`No moves left` lupa tuzatishi (`InspectBeads`)** | **O‘tdi** | `BurrowHints.DrawHighlights()` da `!NoMoves` va `Layout.Stage` ichida bosish tekshiruvi qo‘shildi; `Free Retry` / `Restart` / `Main menu` tugmalarini bosib ushlab turganda lupa ochilmaydi |
| **Piksel va quti invarianti** | **10 / 10 (O‘tdi)** | `BerryDeck.cs` `HEAD` bilan solishtirildi: `Rows01..Rows10`, `Deal01`, `Deal10` va barcha tartiblangan `(Order, Symbol, Size)` to‘plamlari 100% bir xil; `BerryPicture.cs` va `LevelCatalog.cs` o‘zgarmagan |
| **Qoida va solver testlari (`Tools/test_rules.ps1`)** | **100% O‘tdi** | `Catalog validated` (10 daraja, 16 rang), L2–L4/L6–L10 da 1-slot yechilmasligi, L3–L10 da `TrySolve(cap=5)` 100% yutuq va barcha 3 greedy strategiyaning (`first-ready`, `most-open`, `largest-ready`) tiqilib qolishi, 10/10 bosqichda `ChooseHintLane` to‘liq yechim berishi tasdiqlandi |
| **V3 deal & browser config check** | **O‘tdi** | `validatePreviousDeals()` barcha 9 ta puzzle daraja (`1..9`, `V3_ALL_9_DEALS_OK`), `check-browser-config.cjs` (`PASS`), `check-launch-lock.cjs` (`PASS`) va 29 ta `.cjs` sintaksisi o‘tdi |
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

`productVersion: "2.4.2"`, `AndroidBundleVersionCode: 14`. Lokal qayta yig‘ilgan WebGL 2.4.2 paketi hajmi **8 031 040 bayt**, SHA-256 `319f96721f530e74021b860dc1b125cf048a038b313a1e21aef3ba0af6f7d3df`. `package_pixelhunt.py --check --url http://127.0.0.1:8523` orqali **209** manba fayli va **7** WebGL fayli tekshirildi — lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [2.3.0 QA arxivi](PixelHunt-2.3.0-QA.md)
