# PixelHunt 2.7.0 (Arxiv)

2.7.0 versiyada **3 Yulduz (★★★) ustalik tizimi** hamda **5 ta ko‘zga qulay daraja muhiti (mood)** qo‘shildi: har bir daraja uchun `1..3` yulduz (`1★` — tugatish, `+1★` — energiya yo‘qotmasdan yutish, `+1★` — yordamsiz yutish) `StarLedger` (`EnergyWallet.cs`) va `pixelhunt.progress.v3` orqali saqlanadi; protsedural `64×64` SDF `starGold`/`starEmpty` teksturalari bilan G‘alaba otkritkasi, Detal ko‘rinishi va Albom kartalari hamda `TotalStars/30` hisoblagichi bezaldi; daraja juftliklari uchun 5 ta sokin yorug‘lik/ohang muhiti qo‘shildi.

[Bosh sahifa](../README.md) · [Joriy QA hisoboti](PixelHunt-QA.md)

## Paket va manifest (2.7.0)

- `productVersion: "2.7.0"`, `AndroidBundleVersionCode: 18`
- `Builds/PixelHunt-Web.zip`: **8 037 704 bayt**, SHA-256 `df00baed5602d69c4756f53455d19daa5049d1a688f9b201ffcc33fb7d6a3caa`
- Tekshiruv: `Tools/test_rules.ps1` (**O‘tdi**), `BurrowBuild.Web` (`UNITY_EXIT=0`), `package_pixelhunt.py --check --url http://127.0.0.1:8523` (`CHECK_EXIT=0`, 209 manba, 7 WebGL fayl)
