# PixelHunt 2.1.1 · CrazyGames SDK v3 va UI/UX yangilanishlari

[O‘ynash](http://127.0.0.1:8523/) · [WebGL ZIP](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [Oldingi hisobot](PixelHunt-2.0.0-QA.md)

2026-yil 9-dekabr. Unity 6000.3.10f1, lokal WebGL (`productVersion: "2.1.1"`, Gzip siqilgan).

## 2.1.1 UI/UX yangilanishlari

- **Suzuvchi ko‘rsatma banneri olib tashlandi ([BurrowHud.cs](Unity3D/Assets/Burrow/BurrowHud.cs), [BurrowHints.cs](Unity3D/Assets/Burrow/BurrowHints.cs)):** 5 ta slot to‘lganda chiqadigan `"The ants are working"` banneri olib tashlandi.
- **Ko‘zga qulay fon va mat maydon ([make_cobalt_ui.py](Art3D/make_cobalt_ui.py), [GladeArt.cs](Unity3D/Assets/Burrow/GladeArt.cs), [BurrowGame.cs](Unity3D/Assets/Burrow/BurrowGame.cs), [MenuUI.cs](Unity3D/Assets/Burrow/MenuUI.cs), [index.html](Unity3D/Assets/WebGLTemplates/MosaicBurrow/index.html)):** Yorqin elektr-ko‘k fon sokin **Muted Dusk Slate-Blue** palitrasiga, o‘yin maydoni esa yaltiroqsiz mat marvarid-alabastrga o‘tkazildi.
- **3D chaqmoq va markazlashgan energiya kapsulasi ([make_cobalt_ui.py](Art3D/make_cobalt_ui.py), [MenuUI.cs](Unity3D/Assets/Burrow/MenuUI.cs), [BurrowHud.cs](Unity3D/Assets/Burrow/BurrowHud.cs)):** Yangi 3D oltin chaqmoq ikonkasi barcha energiya kapsulalari ichida markazga joylashtirildi.
- **Ixcham 3D progress paneli ([make_cobalt_ui.py](Art3D/make_cobalt_ui.py), [BurrowHud.cs](Unity3D/Assets/Burrow/BurrowHud.cs)):** Level + Progress bloki ixcham `148 × 44` o‘lchamga va `0%–100%` silliq to‘ladigan 3D oltin chiziqqa o‘tkazildi.

## CrazyGames SDK v3 Integratsiyasi

- **Yuklash va initsializatsiya ([index.html](Unity3D/Assets/WebGLTemplates/MosaicBurrow/index.html)):** Rasmiy `https://sdk.crazygames.com/crazygames-sdk-v3.js` skripti yuklanib, `await window.CrazyGames.SDK.init()` chaqiriladi (offline/bloklangan muhitda 3–4 s taymaut bilan xatosiz zaxira rejimiga o‘tadi). `createUnityInstance` atrofida `SDK.game.loadingStart()` va `loadingStop()` ishlaydi.
- **O‘yin hayot sikli (`gameplayStart`, `gameplayStop`, `happytime`) ([CrazyPortal.cs](Unity3D/Assets/Burrow/CrazyPortal.cs), [BurrowGame.cs](Unity3D/Assets/Burrow/BurrowGame.cs), [BurrowAnts.cs](Unity3D/Assets/Burrow/BurrowAnts.cs)):** Faqat faol o‘ynalayotgan doskada (`initialized && !OverlayOpen && !NoMoves && !AdWatching`) `gameplayStart()` yuboriladi; Bosh menyu, Pauza, Sozlamalar, Albom, Qayta boshlash, Energiya oynasi, `NoMoves`, Yakun va reklama paytida `gameplayStop()` chaqiriladi. Daraja yutilganda `SDK.game.happytime()` ishga tushadi.
- **Reklama (`rewarded` va `midgame`) ([BurrowEnergy.cs](Unity3D/Assets/Burrow/BurrowEnergy.cs), [PostcardUI.cs](Unity3D/Assets/Burrow/PostcardUI.cs)):** Energiya `0/5` bo‘lganda `SDK.ad.requestAd("rewarded")` orqali `+1 ⚡` beriladi (`adError` bo‘lsa foydalanuvchiga xabar ko‘rsatiladi); darajalar orasida («Keyingi rasm») 60 soniya sovish oralig‘i bilan `SDK.ad.requestAd("midgame")` chaqiriladi. Reklama vaqtida audio va kiritish to‘liq bloklanadi.
- **Bulutli saqlash (`SDK.data`) va ovoz ustuvorligi ([PixelHuntProgress.jslib](Unity3D/Assets/Plugins/WebGL/PixelHuntProgress.jslib), [BurrowSound.cs](Unity3D/Assets/Burrow/BurrowSound.cs)):** O‘yin natijasi, til/ovoz sozlamalari va `5/5` energiya `SDK.data` + `localStorage` orqali saqlanadi (`Progress Save` yoqilishi kerak). `SDK.game.settings.muteAudio` va `?muteAudio=true` o‘yin ichidagi ovoz sozlamasidan ustun turadi.

## Tekshiruv va paket

- `Tools/test_rules.ps1` va `Tools/test_rules.ps1 -Pace` muvaffaqiyatli o‘tdi (`EnergyEconomy()` va barcha 10 ta bosqich).
- [2.1.1 manifesti](PixelHunt-manifest.json) bo‘yicha **205** ta Unity manba fayli va **7** ta WebGL eksport fayli tekshirildi. ZIP hajmi `7 977 158` bayt (`~7.6 MB`, CrazyGames 20 MB mobil talabidan ancha kichik).
- Avvalgi [2.0.0 hisoboti](Builds/PixelHunt-2.0.0-QA.md) arxivda saqlandi.

## CrazyGames Developer Portal’ga topshirish

1. `Builds/PixelHunt-Web.zip` faylini yuklang (`index.html` ZIP ildizida, faqat nisbiy yo‘llar).
2. Portal sozlamalarida **Progress Save** tugmasini yoqing.
