# PixelHunt 1.7.1 · Candy Heart otkritkasi

[WebGL ZIP](Release-1.7.1/PixelHunt-Web.zip) · [Manifest](Release-1.7.1/PixelHunt-manifest.json) · [1.7.0 hisoboti](PixelHunt-1.7.0-QA.md)

Candy Heart’da chumoli 49-pikselni uyaga topshirganda otkritka ustidan 320 ms davomida iliq oq jilo bir marta o‘tadi. [Yetkazish hodisasi](../Unity3D/Assets/Burrow/BurrowAnts.cs) vaqtni belgilaydi. [Otkritka](../Unity3D/Assets/Burrow/PostcardUI.cs) jiloni rasm ustida, sarlavha va muhr ostida chizadi. O‘yin tezligi jilo davomiyligiga ta’sir qilmaydi. Jilo saqlovga yozilmaydi. Natija oynasidan chiqilganda qolgan harakat bekor bo‘ladi.

## Chrome’da olingan kadrlar

| Oyna | Video | Ketma-ket kadrlar |
|---|---|---|
| 390 × 740, sensorli emulyatsiya | [MP4](Sheen/390/delivery.mp4) | [48/49](Sheen/390/arrival.png) · [Chap](Sheen/390/left.png) · [O‘rta](Sheen/390/middle.png) · [O‘ng](Sheen/390/right.png) · [Tayyor](Sheen/390/done.png) |
| 907 × 510, sichqoncha | [MP4](Sheen/907/delivery.mp4) | [48/49](Sheen/907/arrival.png) · [Chap](Sheen/907/left.png) · [O‘rta](Sheen/907/middle.png) · [O‘ng](Sheen/907/right.png) · [Tayyor](Sheen/907/done.png) |

Videolar brauzerdan yozilgan kadrlardan asl vaqt oralig‘iga moslab yig‘ildi. Ovoz yozilmadi. 907 piksel kenglikdagi videoga kodlash uchun o‘ngdan bir piksel qo‘shildi. PNG kadrlar asl o‘lchamda.

## Sinov natijasi

Ikkala oynada ham Candy Heart birinchi marta va «Qayta o‘ynash» orqali to‘liq tugatildi. Kartalar klaviaturadan yuborildi. Yakun tugmalari telefonda sensorli bosish emulyatsiyasi, ish stolida sichqoncha bilan tekshirildi.

| Oyna | «Kolleksiya» ochildi | «Keyingi rasm» Sunny Daisy’ni ochdi |
|---|---|---|
| 390 × 740 | 140 ms | 148 ms |
| 907 × 510 | 112 ms | 112 ms |

Jadvaldagi vaqt 49-piksel yetkazilgani qayd etilgan birinchi kadrdan tugma qo‘yib yuborilguncha o‘lchandi. Har ikki amal oldidan olingan oxirgi kadrda jilo ko‘rinib turdi.

- Birinchi g‘alabada jilo chapdan o‘ngga bir marta o‘tdi. Kadrlarni tayyor holat bilan solishtirganda otkritka tashqarisi va sarlavha harflarining to‘q qismi o‘zgarmadi.
- Takroriy g‘alabada jilo yana ishladi. Albomdagi otkritkada va yakun oynasiga qaytilganda rasm tayyor holatda qoldi.
- Sahifa yangilanganda odatdagidek bosh menyu ochildi. Saqlovda 49 piksel qoldi. Albomdan qayta ochilgan otkritkada jilo yo‘q edi.
- «Kamroq animatsiya» sozlamalar orqali yoqildi. [Mobil](Sheen/390/reduced-result.png) va [ish stoli](Sheen/907/reduced-result.png) yakunida otkritka birinchi ko‘ringan kadrdan boshlab tayyor holatda qoldi.

«Keyingi rasm» va «Kamroq animatsiya» sinovlari 48 piksel yetkazilgan saqlovdan boshlandi. Oxirgi pikselni o‘yindagi chumoli olib keldi. Haqiqiy telefon, Safari va CrazyGames muhiti sinovdan o‘tkazilmadi.

Yetti darajaning qoidalar sinovi o‘tdi. ZIP hajmi 7 096 295 bayt. Paket tekshiruvi 163 ta manba fayli va 7 ta WebGL faylini qamradi. 1.7.0 eksporti, ZIP va manifest lokal `Builds/Release-1.7.0` papkasida saqlandi.

## Takrorlash

[README](../README.md) bo‘yicha lokal serverni oching. Sinov uchun Chrome, Node.js, Playwright, Python, Pillow va NumPy kerak. MP4 uchun imageio-ffmpeg ishlatiladi. Faqat kadrlar kerak bo‘lsa, `--video` ni olib tashlang. Playwright boshqa joyda bo‘lsa, `PLAYWRIGHT_PATH` ga modul papkasini kiriting.

~~~powershell
$env:PIXELHUNT_TEST_OUTPUT = Join-Path $PWD "Builds/Sheen"
node Tests/Web/check-postcard-sheen.cjs
python -B Tests/Web/check-postcard-frames.py Builds/Sheen --video
powershell -ExecutionPolicy Bypass -File Tools/test_rules.ps1
python -B Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523
~~~
