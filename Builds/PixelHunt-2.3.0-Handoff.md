# PixelHunt 2.3.0 — davom ettirish

2026-yil 10-dekabr. 2.3.0 manbasi, testlari va lokal WebGL build tayyor. To‘liq brauzer regressiyasi foydalanuvchi topshirig‘i bilan kampaniya paytida to‘xtatildi.

## Shu joygacha bajarilgan ish

- **Berry Kitty.** Bir vaqtda faqat bitta slot band bo‘la oladigan yettita qaror holatining hech biri yechimga olib bormadi. C# sinovi ikki slot bilan 784/784 pikselni yetkazdi. Yakuniy WebGL’da 390 × 740 va 907 × 510 o‘lchamda sariq quti 12 tadan 10 pikselni yig‘di, shu ustundagi qizil quti ikkinchi slotga yuborilgach ishni davom ettirdi. Ketma-ketlik 137 → 147 → 181 piksel bilan tasdiqlandi.
- **Tropical Parrot.** C# sinovida 1 024 pikselli ikkita to‘liq yechim bor. Ularda eng ko‘pi bilan 3 va 5 slot band bo‘ladi. Chapdan birinchi tayyor qutini va eng ko‘p ochiq pikselli qutini tanlash 180 pikselda tiqildi. Tasodifiy tanlovda 24 tadan 15 sinov tiqildi. Oldingi 2.3.0 build’ida brauzer orqali tiqilish, undan chiqish va 1 024/1 024 g‘alaba tasdiqlandi. Yakuniy build’da bu brauzer ssenariylari hali navbatda.
- **Saqlov.** Ikkala darajaga tegishli 2.2.4 v3 namunalari yakuniy build’da avvalgi quti tartibida ochildi. Yurish va sahifani qayta yuklash ishladi. Rasmlar, quti identifikatorlari, ranglari va miqdorlari saqlangan.
- **Paket.** Unity 6000.3.10f1, Android versiya kodi 11. ZIP **8 011 584 bayt**. SHA-256 `8f9a960490202a480b7bf1e5ab5b1e9f3e27a67157db270750802227d9758dd5`. Paket lokal HTTP va manifest bilan solishtirildi. Eksport, ZIP va xom QA dalillari lokal `Builds/` ostida. Yangi Git nusxasida eksportni [README’dagi tartib](../README.md#lokal-ishga-tushirish) orqali yig‘ing.

## Qolgan tekshiruvlar

Yakuniy WebGL’da 37 ta nomlangan brauzer ssenariysidan 32 tasi o‘tdi. Kampaniya Juicy Watermelon va Sweet Strawberry’ni to‘liq tugatdi, Berry Kitty 549/784 pikseldaligida sinov to‘xtatildi. Windows jurnalida yangi 4625 va 4740 qaydlari 0/0, sinov jarayonlari yopilgan. Qolgan beshta ssenariy quyidagicha.

| Ssenariy | Bajariladigan ish |
|---|---|
| `campaign` | Kampaniyani boshidan qayta ishga tushiring. Berry Kitty 784/784 bo‘lsin va ikki slot chegarasidan chiqmasin. |
| `endings` | 4–10-darajalarning oxirgi pikseli, keyingi rasmga o‘tish va 10/10 albomni tekshiring. |
| `tropical-trap` | Uzun qizil quti tanlanganda beshinchi slot band bo‘lib, yurish qolmasligini va energiya bir marta yechilishini tekshiring. |
| `tropical-win` | Qisqaroq qizil quti ochgan sariq qutini ishlatib, 1 024/1 024 pikselni tasdiqlang. |
| `energy-started` | SDK mock’ida reklama boshlanganidan keyingi 120 soniyalik chegarani, bepul urinishni va kechikkan javobning ta’sirini tekshiring. |

Lokal server `http://127.0.0.1:8523/` da ishlashi kerak. Serverni ishga tushirish va Unity eksporti buyruqlari [README’da](../README.md#lokal-ishga-tushirish). PowerShell’da repo ildizidan quyidagini bajaring.

~~~powershell
$env:PIXELHUNT_TEST_CASES = 'campaign,endings,tropical-trap,tropical-win,energy-started'
$env:PIXELHUNT_TEST_OUTPUT = 'Builds/QA-2.3.0/continuation'
node Tests/Web/check-regressions.cjs
~~~

Agar `continuation` papkasi mavjud bo‘lsa, yangi chiqish manzilini tanlang. Playwright standart joyda bo‘lmasa, [Windows sinov yo‘riqnomasi](../Tests/Web/Windows-Playwright.md) dagi `PLAYWRIGHT_PATH` ni sozlang. Windows sozlamalariga tegmang. Yangi 4625 yoki 4740 chiqsa, kuzatuvchi sinovni to‘xtatadi va brauzer sinovini qayta boshlamaslik kerak. Natijalarni `live/results.jsonl` va `live/result.json` dan tekshiring. Besh ssenariy yakunlangach, joriy QA hisobotidagi holatni yangilang.

[Joriy QA hisoboti](PixelHunt-QA.md)
