# PixelHunt 1.9.0 · Old qator va slot qoidalari

[O‘ynash](http://127.0.0.1:8523/) · [WebGL ZIP](PixelHunt-Web.zip) · [Manifest](PixelHunt-manifest.json) · [Oldingi hisobot](PixelHunt-1.8.0-QA.md)

2026-yil 9-dekabr. Unity 6000.3.10f1, lokal WebGL. Bosh menyu, albom va yakun ekrani avvalgi ko‘rinishda qoldi.

## Ko‘rinish va qoidalar

- **Toza kartalar va mozaika:** kartalardagi `✓` tasdiq, qulf, navbat (`≡`), o‘ngdagi ochiq piksel doiralari, 450 ms ushlab ko‘rish, slotdagi uch nuqta / qumsoat hamda bo‘sh slotdagi `+` tugmalari olib tashlandi; qolgan sig‘im soni karta markaziga joylandi. 3D mozaika piksellari va katta lupa ichidagi belgi ikonkalari olib tashlandi.
- **Barcha darajalarda old qator qoidasi:** `LevelCatalog.cs` da `frontOnly = true` barcha 7 daraja uchun standart qilindi va `Art3D/deal_berry_level.py` orqali `BerryDeck.cs` ortiqcha oldinga tortishlarsiz qayta generatsiya qilindi.
- **Slotga qo‘yish va tasdiqlash:** istalgan ustunning oldingi (1-qator) kartasini bo‘sh yuqori slotga qo‘yish mumkin (hozircha ochiq yo‘li bo‘lmasa, slotda yo‘l ochilishini kutadi). Slotga chiqqan karta barcha piksellarini yetkazmaguncha slotda qoladi (orqaga qaytarish o‘chirildi).
- **Undo olib tashlandi:** tepa paneldagi `Oxirgi yurish / Bekor qilish`, «Yurish qolmadi» oynasidagi `Oxirgi yurishni bekor qilish` va `Z` klaviatura tugmasi olib tashlandi.

## Tekshiruv va paket

- `Tools/test_rules.ps1` muvaffaqiyatli o‘tdi: Candy Heart (49), Sunny Daisy (90), Moon Cat (132), Coral Fish (272), Star Rocket (480), Berry Swirl (1584) va Ruby Cap (90) darajalari old qator qoidasi bilan yechildi.
- `Tools/test_rules.ps1 -Pace` Berry Swirl temp o‘lchovi (1× va 2× tezlikda) xatosiz o‘tdi.
- [1.9.0 manifesti](PixelHunt-manifest.json) bo‘yicha 163 ta Unity manba fayli va 7 ta WebGL eksport fayli tekshirildi. ZIP hajmi `7 093 020` bayt, `Builds/PixelHunt-Web/index.html` da `productVersion: "1.9.0"`.
- Avvalgi [1.8.0 hisoboti](PixelHunt-1.8.0-QA.md) arxivda saqlandi.

## Sinovlarni takrorlash

~~~powershell
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1 -Pace
python Tools/package_pixelhunt.py --check
~~~
