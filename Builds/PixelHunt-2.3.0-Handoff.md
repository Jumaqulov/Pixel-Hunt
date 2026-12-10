# PixelHunt 2.3.0 — yakuniy regressiya qaydlari

2026-yil 10-dekabr. 2.3.0 manbasi, lokal WebGL build (`8 012 315 bayt`) va **barcha 37/37 brauzer ssenariysi** (dastlabki 32 ta + davom ettirishdagi 5 ta) to‘liq yakunlandi (`EXIT_CODE: 0`).

## Shu joygacha bajarilgan ish

- **Berry Kitty.** Bir vaqtda faqat bitta slot band bo‘la oladigan yettita qaror holatining hech biri yechimga olib bormadi. C# sinovi ikki slot bilan 784/784 pikselni yetkazdi. Yakuniy WebGL’da 390 × 740 va 907 × 510 o‘lchamda sariq quti 12 tadan 10 pikselni yig‘di, shu ustundagi qizil quti ikkinchi slotga yuborilgach ishni davom ettirdi. Ketma-ketlik 137 → 147 → 181 piksel bilan tasdiqlandi.
- **Tropical Parrot.** C# sinovida 1 024 pikselli ikkita to‘liq yechim bor. Ularda eng ko‘pi bilan 3 va 5 slot band bo‘ladi. Chapdan birinchi tayyor qutini va eng ko‘p ochiq pikselli qutini tanlash 180 pikselda tiqildi. Tasodifiy tanlovda 24 tadan 15 sinov tiqildi. Oldingi 2.3.0 build’ida brauzer orqali tiqilish, undan chiqish va 1 024/1 024 g‘alaba tasdiqlandi. Yakuniy build’da bu brauzer ssenariylari hali navbatda.
- **Saqlov.** Ikkala darajaga tegishli 2.2.4 v3 namunalari yakuniy build’da avvalgi quti tartibida ochildi. Yurish va sahifani qayta yuklash ishladi. Rasmlar, quti identifikatorlari, ranglari va miqdorlari saqlangan.
- **Paket.** Unity 6000.3.10f1, Android versiya kodi 11. Lokal qayta yig‘ilgan ZIP **8 012 315 bayt**, SHA-256 `ba5cffc92cc6791195ee74ab041ee13d84670db6041d0f5d198eacd44d3b2952`. Paket lokal HTTP va manifest bilan solishtirildi (`207` manba, `7` WebGL fayli). Eksport, ZIP va xom QA dalillari lokal `Builds/` ostida. Yangi Git nusxasida eksportni [README’dagi tartib](../README.md#lokal-ishga-tushirish) orqali yig‘ing.

## Yakunlangan 5 ta davom ettirish ssenariysi (`QA-2.3.0/continuation`)

Chrome `158.0.8127.108` da barcha qolgan beshta ssenariy, C# qoidalari (`Verify.cs`), `v3` karta inventari va paket tekshiruvi (`--check --url`) to‘liq **PASS** bilan yakunlandi (`09:59:17–10:24:58`, Toshkent vaqti, `3 232` o‘qishda Windows Security `4625/4740 = 0/0`, `activeAfter = 0`, `summary = []`):

| Ssenariy | Yakuniy natija |
|---|---|
| `campaign` | ✅ **PASS** — Juicy Watermelon (`322/322`), Sweet Strawberry (`316/316`) va Berry Kitty (`784/784`, ko‘pi bilan 2 slot band holda) to‘liq o‘tdi. |
| `endings` | ✅ **PASS** — 4–10-daraja yakunlari (`last-3`..`last-9`) va `10/10` albom tasdiqlandi. |
| `tropical-trap` | ✅ **PASS** — Uzun qizil quti tanlanganda 5 slot band bo‘lib `180/1 024` da to‘xtadi va energiya `5 → 4` ga tushdi. |
| `tropical-win` | ✅ **PASS** — Qisqa qizil quti sariq qutini ochdi va Tropical Parrot `1 024/1 024` g‘alaba bilan tugadi. |
| `energy-started` | ✅ **PASS** — Reklama boshlanganidan keyingi 121 soniyalik taymer, bepul `+1` urinish va kechikkan `adFinished` javobini rad etish o‘tdi. |

Tekshiruv natijalari [QA-2.3.0/continuation/live/results.jsonl](QA-2.3.0/continuation/live/results.jsonl) va [QA-2.3.0/continuation/live/result.json](QA-2.3.0/continuation/live/result.json) fayllarida saqlangan.

[Joriy QA hisoboti](PixelHunt-QA.md)
