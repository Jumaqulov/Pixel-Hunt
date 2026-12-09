# PixelHunt 2.0.0 · Cobalt-Blue 3D UI, 10 ta mozaika, Settings/Pause va 5/5 Energiya

[O‘ynash](http://127.0.0.1:8523/) · [WebGL ZIP](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [Oldingi hisobot](PixelHunt-1.9.0-QA.md)

2026-yil 9-dekabr. Unity 6000.3.10f1, lokal WebGL (`productVersion: "2.0.0"`).

## Yangilanishlar va qoidalar

- **Royal Cobalt-Blue & Oltin 3D interfeys:** Bosh menyuda Korgi orolcha dioramasi (`MenuDiorama.png`), yoy egilgan uchqunli logotip (`MenuTitle.png`), `LEVEL X · PLAY` tugmasi, pastki `Albom | O‘ynash | Sozlamalar` paneli; o‘yinda 3D yog‘och qutilar (`box00..15.png`), ikki qavatli `Level` paneli, yumshoq ko‘k-oq 3D arena va 4 ta oltin medalyon (`Hint`, `2x`/`1x`, `Album`, `Restart`) joriy qilindi.
- **Sozlamalar va Pauza kabineti:** Oltin-kobalt 3D modal kabinet (`modal_cabinet.png`), sarlavha lentasi (`modal_ribbon.png`), qizil `✕` yopish tugmasi (`close_btn.png`) va sovuq ko‘k shader (`EnamelKey.shader`).
- **10 ta yuqori pikselli mozaika darajasi:** 16 rangli yagona palitra (`BerryPicture.cs`), 322 dan 1024 gacha piksel (Tarvuz, Qulupnay, Mushukcha, Korgi, Xaski, Panda, O‘rdakcha, Tulkicha, Quyoncha, To‘tiqush), barcha darajalarda `frontOnly = true` va 5 ta slot.
- **5/5 Energiya va reklama tiklash (`EnergyWallet.cs`, `BurrowEnergy.cs`):** O‘yinchi `5/5` energiya bilan boshlaydi; har bir yutqazilgan urinish (`NoMoves`) `-1 ⚡` energiya ayiradi (`pixelhunt.energy.v1`). Energiya `0/5` ga tushganda yangi o‘yin/qayta boshlash bloklanadi va `Reklama · +1` tugmasi orqali qisqa reklama ko‘rib `+1 ⚡` energiya olinadi (tashqi SDK uchun `window.pixelHuntRewardedAd` hooki bilan).

## Tekshiruv va paket

- `Tools/test_rules.ps1` muvaffaqiyatli o‘tdi: 10 ta daraja yechilishi, `frontOnly` va `EnergyEconomy()` (`5/5 -> 0/5 -> reklama +1 -> 1/5`) tasdiqlandi.
- `Tools/test_rules.ps1 -Pace` 1× va 2× tezlik temp sinovlari xatosiz o‘tdi.
- [2.0.0 manifesti](PixelHunt-manifest.json) bo‘yicha **203** ta Unity manba fayli va **7** ta WebGL eksport fayli tekshirildi. ZIP hajmi `7 962 144` bayt.
- Avvalgi [1.9.0 hisoboti](PixelHunt-1.9.0-QA.md) arxivda saqlandi.

## Sinovlarni takrorlash

~~~powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1 -Pace
python Tools/package_pixelhunt.py --check
~~~
