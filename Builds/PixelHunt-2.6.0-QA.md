# PixelHunt 2.6.0 (Arxiv)

2.6.0 versiyada WebGL/mobil unumdorligi hamda **To‘lqin hissi (Wave Surge)** UX yangilandi: `Save()` chastotasi (`2.5 s`, ~20 yetkazish, quti qo‘yilishi, kutuvchi quti uyg‘onishi va pauza/fokus) bilan cheklandi; `BurrowHints` piksel yoritishi `MosaicRoutes.Revision` bo‘yicha keshlangan 2 ta `Texture2D` maskaga (`2` draw call) o‘tkazildi; `MosaicRoutes.pathScratch`, `Spawn` va `HUD` buferlari qayta ishlatildi; `Route.Sample` binar qidiruvga va WebGL/mobil kamera `allowMSAA = false` ga o‘tdi; kutuvchi slot yo‘li ochilganda yalpiz (`#52FFB8`) chaqnash + tovush signali va uya yonida `+N` to‘lqin nishoni qo‘shildi.

[Bosh sahifa](../README.md) · [Joriy QA hisoboti](PixelHunt-QA.md)

## Paket va manifest (2.6.0)

- `productVersion: "2.6.0"`, `AndroidBundleVersionCode: 17`
- `Builds/PixelHunt-Web.zip`: **8 042 528 bayt**, SHA-256 `008f2c5350cc0cb3d171742d5e4899dd8d870b99d2a44e3c995c8096c6c02953`
- Tekshiruv: `Tools/test_rules.ps1` (**O‘tdi**), `BurrowBuild.Web` (`UNITY_EXIT=0`), `package_pixelhunt.py --check --url http://127.0.0.1:8523` (`CHECK_EXIT=0`, 209 manba, 7 WebGL fayl)
