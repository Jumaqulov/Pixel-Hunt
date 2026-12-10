# PixelHunt 2.7.0

2.7.0 versiyada **3 Yulduz (★★★) ustalik tizimi** hamda **5 ta ko‘zga qulay daraja muhiti (mood)** qo‘shildi: har bir daraja uchun `1..3` yulduz (`1★` — tugatish, `+1★` — energiya yo‘qotmasdan yutish, `+1★` — yordamsiz yutish) `StarLedger` (`EnergyWallet.cs`) va `pixelhunt.progress.v3` (`stars`, `failedMask`, `hintUsed`) orqali saqlanadi; Unicode glif muammolarisiz protsedural `64×64` SDF `starGold`/`starEmpty` teksturalari bilan G‘alaba otkritkasi, Detal ko‘rinishi va Albom kartalari hamda yuqori o‘ng `TotalStars/30` hisoblagichi bezaldi; shuningdek `GladeArt.ApplyMood` va `BurrowSound` orqali daraja juftliklari uchun 5 ta sokin yorug‘lik/ohang muhiti qo‘shildi. Barcha 10 ta darajada piksel mozaikalari (`Rows01..Rows10`) va quti tarkibi (`Order`, `Symbol`, `Size`) 100% saqlangan.

[Bosh sahifa](../README.md) · [O‘yin arxivi](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [2.6.0 QA arxivi](PixelHunt-2.6.0-QA.md)

## Keng qamrovli tekshiruvlar (2.7.0)

| Tekshiruv | Natija | Qamrov va dalillar |
| :--- | :--- | :--- |
| **`StarLedger` va `pixelhunt.progress.v3` saqlovi** | **O‘tdi** | `EnergyWallet.StarLedger`, `BurrowCampaign.cs` (`BoardUntouched` replay himoyasi, `Restore` -> `LastEarnedStars`), `BurrowEnergy.cs`, `BurrowHints.cs` (`hintUsed`), `BurrowAnts.cs` |
| **Protsedural yulduz UI & 3 tilli matnlar** | **O‘tdi** | `PostcardUI.cs` (`MakeStarTexture`, `TotalStars/30` pill, `LargeCard` pastki qatori `y=459`, `Album` kartasi nishoni), `Words.cs` (`StarNote` `uz`/`en`/`ru`, nol Unicode `★`) |
| **5 ta daraja muhiti (mood) & tovush bo‘yog‘i** | **O‘tdi** | `GladeArt.ApplyMood` (Orchard Dusk, Cobalt Glade, Jade Mist, Amber Twilight, Starlight Lagoon), `BurrowSound` (`ThemeSfx`, `ThemeFinale`) |
| **Qoida, solver va moslik testlari** | **100% O‘tdi** | `Tools/test_rules.ps1` (`VerifyStarLedger` + `MosaicRoutes.Revision` + `ChooseHintLane` 10/10), `V3_DEALS_OK` (`1..9`), `check-browser-config.cjs` (`PASS`) |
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

`productVersion: "2.7.0"`, `AndroidBundleVersionCode: 18`. Lokal qayta yig‘ilgan WebGL 2.7.0 paketi hajmi **8 037 704 bayt**, SHA-256 `df00baed5602d69c4756f53455d19daa5049d1a688f9b201ffcc33fb7d6a3caa`. `package_pixelhunt.py --check --url http://127.0.0.1:8523` orqali **209** manba fayli va **7** WebGL fayli tekshirildi — lokal HTTP, diskdagi eksport va ZIP tarkibi mos. [2.6.0 QA arxivi](PixelHunt-2.6.0-QA.md)
