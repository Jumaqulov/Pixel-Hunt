# PixelHunt 2.5.1 (Arxiv)

2.5.1 versiyada `2.5.0` dagi Object Pool chumolilarining qayta ishlanganda yurish animatsiyasi faollashishi (`SetActive(true)` dan keyin `Animation.Play` + `Sample()` va 0-kadr burilish/o‘lcham), dock ustidagi bildirishnoma kapsulasining (`No free hints left.` / `Wait for a free slot`) markazlashgan hoshiyasi hamda pauza taymerlari sinxronligi tuzatildi. Shuningdek 2–10-darajalarda **3 ta bepul Hint** (`+2` Rewarded Ad), **4/5 slot** qizil xavf pulsi, **10/10** g‘alaba otkritkasi jilosi hamda barcha 10 ta darajada piksel mozaikalari (`Rows01..Rows10`) va quti tarkibi (`Order`, `Symbol`, `Size`) 100% saqlangan.

[Bosh sahifa](../README.md) · [Joriy QA hisoboti](PixelHunt-QA.md)

## Paket va manifest (2.5.1)

- `productVersion: "2.5.1"`, `AndroidBundleVersionCode: 16`
- `Builds/PixelHunt-Web.zip`: **8 034 158 bayt**, SHA-256 `b0e21b578ddb8535d8d812156da374860b97952b60d30b9e14fcdcaa7d6c14ee`
- Tekshiruv: `Tools/test_rules.ps1` (**O‘tdi**), `BurrowBuild.Web` (`UNITY_EXIT=0`), `package_pixelhunt.py --check --url http://127.0.0.1:8523` (`CHECK_EXIT=0`, 209 manba, 7 WebGL fayl)
