# PixelHunt 2.16.0 · CrazyGames Basic Launch

## Title

PixelHunt

## Description

PixelHunt is a color puzzle where ants carry a picture home one pixel at a time. You have five slots for boxes of ants. Send the right color to clear a path, or let one box wait while you uncover the color behind it. Collect 50 mosaic postcards, from a slice of watermelon to a castle with a golden tree, and aim for three stars on each one.

## How to play

1. Choose the top box in a column. Its ants pick up matching pixels they can reach from the edges of the picture.
2. Watch the slots. A blocked box waits until another color opens a path. Keep your last slot free for a color that can get moving.
3. Deliver every pixel to earn the postcard. Finish without losing energy or using a hint to earn all three stars.

Hints and 2× boosts refill for free until you complete level 3. Save any remaining charges for later puzzles. On every level, sending the last box automatically doubles the ants’ speed without spending a boost. If you run out of energy, choose Free Retry.

## Controls

- **Mouse or touch** — Click or tap a top box to send it. Use the on-screen buttons for hints, speed and pause.
- **1–5** — Send the top box in the corresponding column, counting from the left.
- **H** — Hint. **F** — 2× speed.
- **P / Esc** — Pause. **R** — Restart prompt. **A** — Album. **E** — Energy.

## Suggested metadata

| Field | Value |
| --- | --- |
| Category | Puzzle |
| Tags | Logic, Color, Pixel Art, Strategy |
| Players | Single player |
| Languages | English, Russian, Uzbek |

---

## Yuklash uchun fayllar

| Portal maydoni | Tayyor fayl | Hajmi, bayt |
| --- | --- | ---: |
| HTML5 | [PixelHunt-Web.zip](../Builds/PixelHunt-Web.zip) | 8 102 704 |
| Landscape cover | [1920×1080 PNG](Covers/landscape.png) | 568 420 |
| Portrait cover | [800×1200 PNG](Covers/portrait.png) | 295 659 |
| Square cover | [800×800 PNG](Covers/square.png) | 194 403 |
| Landscape preview | [1920×1080 MP4](Videos/landscape.mp4) | 5 958 548 |
| Portrait preview | [1080×1620 MP4](Videos/portrait.mp4) | 4 703 231 |

Ikkala video 18 soniya, 30 kadr/soniya va ovozsiz. Har birining birinchi kadri tegishli muqovadan olingan. [Texnik tekshiruv va SHA-256](../Builds/PixelHunt-QA.md)

## CrazyGames Developer Portal’da tekshirish

- [ ] [HTML5](https://docs.crazygames.com/resources/optimization-tips/#indexhtml-and-your-custom-javascript) turini tanlab, [WebGL arxivini](../Builds/PixelHunt-Web.zip) yuklang. SDK arxiv ildizidagi `index.html` orqali ishga tushadi.
- [ ] [Progress Save](https://docs.crazygames.com/sdk/data/) bo‘limida **Yes, using the Data Module from the CrazyGames SDK** variantini tanlang. [Basic Launch](https://docs.crazygames.com/resources/basic-launch-metrics/) vaqtida reklama o‘chiq qoladi.
- [ ] [Muqovalar va videolarni](https://docs.crazygames.com/requirements/game-covers/) ZIPdan alohida yuklang. Inglizcha tavsif va boshqaruvlar yuqorida berilgan.
- [ ] [Preview](https://docs.crazygames.com/requirements/intro/#quality-assurance-tool) orqali kompyuter va telefonda o‘yinni oching. Yuklash tugaganini, birinchi bosish bilan o‘yin boshlanishini va pauzada `gameplayStop` kelishini tekshiring. Platformadan ovozni o‘chirib yoqing, tilni almashtiring va ekranni aylantiring.
- [ ] Mehmon sifatida birinchi qutini yuboring va sahifani yangilang. Keyin hisobga kiring, o‘yinni saqlang va ikkinchi qurilmada shu hisobdagi natijani tekshiring.
- [ ] 2× ni ikki marta bosing va birinchi otkritkadan keyingi rasmga o‘ting. Reklama taklifi yoki so‘rovi chiqmasligi kerak. Preview’dagi QA natijasini tekshirgach, arizani yuborish haqida qaror qiling.

## Materiallarga oid huquqlar

- [x] [Chumoli modeli](../Art3D/create_ant.py) va [ovozlar](../Tools/make_audio.py) uchun yaratish skriptlari repoda bor. ZIPdagi [Lilita One](../Unity3D/Assets/WebGLTemplates/MosaicBurrow/Licenses/LilitaOne-OFL.txt) va [Nunito](../Unity3D/Assets/WebGLTemplates/MosaicBurrow/Licenses/Nunito-OFL.txt) litsenziyalari manba nusxalariga mos.
- [x] Qayta boshlash strelkasi ImageGen orqali o‘yindagi energiya va eski qayta boshlash belgilari asosida tayyorlandi.
- [x] Muqovalar ImageGen orqali [PixelHunt yozuvi](../Unity3D/Assets/Burrow/Resources/MenuTitle.png) va [menyu tasviri](../Unity3D/Assets/Burrow/Resources/MenuDiorama.png) asosida tayyorlandi. Asosiy sahnada kubiklardan qurilgan tarvuz va piksel olib ketayotgan ikki chumoli bor. Har formatda yozuv va qahramonlar kadrga alohida joylashtirildi. Videolarda 2.15.0 WebGL o‘yinidan tabiiy tezlikda yozilgan lavhalar ishlatildi.
- [ ] [Nashr shartlari](https://files.crazygames.com/documents/developer_terms_20250818.pdf) bo‘yicha menyudagi korgi, mozaikalar, muqovalar va videolardan tijoriy foydalanish hamda ularni tarqatish huquqini tasdiqlang. Repo barcha manbalar bo‘yicha bunday huquqlarni mustaqil tasdiqlamaydi.
