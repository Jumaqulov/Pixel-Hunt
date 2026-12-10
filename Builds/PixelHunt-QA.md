# PixelHunt 2.5.1

2.5.1 versiyada `2.5.0` dagi Object Pool chumolilarining qayta ishlanganda yurish animatsiyasi faollashishi (`SetActive(true)` dan keyin `Animation.Play` + `Sample()` va 0-kadr burilish/o‘lcham), dock ustidagi bildirishnoma kapsulasining (`No free hints left.` / `Wait for a free slot`) markazlashgan hoshiyasi hamda pauza taymerlari sinxronligi tuzatildi. Shuningdek 2–10-darajalarda **3 ta bepul Hint** (`+2` Rewarded Ad), **4/5 slot** qizil xavf pulsi, **10/10** g‘alaba otkritkasi jilosi hamda barcha 10 ta darajada piksel mozaikalari (`Rows01..Rows10`) va quti tarkibi (`Order`, `Symbol`, `Size`) 100% saqlangan.

[Bosh sahifa](../README.md) · [O‘yin arxivi](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [2.4.2 QA arxivi](PixelHunt-2.4.2-QA.md)

## Keng qamrovli tekshiruvlar (2.5.1)

| Tekshiruv | Natija | Qamrov va dalillar |
| :--- | :--- | :--- |
| **Pool chumoli animatsiyasi & kapsula jilosi** | **O‘tdi** | `BurrowAnts.CreateAnt`: `SetActive(true)` -> `Play("Walk")` -> `Sample()`; `BurrowGame.Spawn`: 0-kadr chiqish burchagi/o‘lchami; `BurrowHud`: `stage.width - 48f` ichida markazlashgan `DockRim` + `Deep` kapsula; `BurrowRestart.SyncPause`: `slotHintUntil`/`noHintsUntil` siljishi |
| **3-Hint limiti va Rewarded Ad (`+2`)** | **O‘tdi** | `BurrowHints.cs`, `BurrowEnergy.cs`, `BurrowHud.cs`, `MenuUI.cs`, `Words.cs`: L2–L10 da `HintsLeft=3`, `Tool` badge (`3..0`/`AD`), tugaganda `No free hints left.` yoki `StartHintRewardedAd()` -> `GrantAdHints()` (`+2`) |
| **4/5 slot xavf ogohlantirishi** | **O‘tdi** | `BurrowGame.SyncDock3D`: `!NoMoves && occupied == 4 && waiting > 0` holatida `dockRimMat` va qolgan bo‘sh `slotRimMats[i]` `#FF5A4E` rangida puls beradi |
| **10/10 g‘alaba otkritkasi & Object Pool** | **O‘tdi** | `BurrowAnts.cs`: `PostcardSweep` barcha darajalarda yoqildi; `antPool` (`MeshRenderer[]` + `CargoRoot` + `Rim`), `particlePool` (`MaxActiveParticles=60`) va `ClearParticles()` qo‘shildi |
| **Qoida, solver va moslik testlari** | **100% O‘tdi** | `Tools/test_rules.ps1` (`ChooseHintLane` 10/10, `L05 peak=4`), `V3_ALL_9_DEALS_OK` (`1..9`), `check-browser-config.cjs` (`PASS`) muvaffaqiyatli o‘tdi |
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

`productVersion: "2.5.1"`, `AndroidBundleVersionCode: 16`. Lokal qayta yig‘ilgan WebGL 2.5.1 paketi hajmi **8 034 158 bayt**, SHA-256 `b0e21b578ddb8535d8d812156da374860b97952b60d30b9e14fcdcaa7d6c14ee`. `package_pixelhunt.py --check --url http://127.0.0.1:8523` orqali **209** manba fayli va **7** WebGL fayli tekshirildi — lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [2.4.2 QA arxivi](PixelHunt-2.4.2-QA.md)
