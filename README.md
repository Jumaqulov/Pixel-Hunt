# PixelHunt 2.10.0

Unity 6.3 va C# da yaratilgan WebGL boshqotirmasi. Chumolilar o‘z rangidagi piksellarni bittadan uyaga tashiydi. Yo‘l ochib, yigirmata mozaika otkritkasini yig‘ing.

[O‘ynash](http://127.0.0.1:8523/) · [Kadrlar va sinovlar](Builds/PixelHunt-QA.md) · [Grafik taqqoslash](Builds/Visual/compare.html)

## 2.10.0

**10 ta yangi HD mozaika darajalari (`11–20`), 2 sahifali Albom (`1–10` / `11–20`), 64-bitli yulduz rekordi (`60 ★`) va 5 ta tungi studiya muhiti**:
- **11–20 HD darajalar (`Art3D/levels_11_20_data.json`, `Art3D/Previews-11-20/`)**: `38×46` (1748 piksel, `Moonlit Hedgehog`) dan `48×58` (2784 piksel, `Royal Dragon King`) gacha tobora murakkablashuvchi 10 ta yangi mozaika va solver-tasdiqlangan (`PUZZLE_QUEUES`) 5-slotli quti navbatlari;
- **2 sahifali Albom va 60 yulduz (`PostcardUI`, `EnergyWallet`, `BurrowCampaign`)**: `StarLedger` 64-bit (`long`, 30 darajagacha / `60` yulduz), `10/10` eski saqlovlardan 11-darajaga uzluksiz migratsiya hamda `1–10` / `11–20` sahifa tugmalari (`SyncPage`);
- **Tungi studiya ohanglari va 3 tilda nomlar (`GladeArt`, `BurrowSound`, `Words`)**: juft darajalar uchun 5 ta yangi tungi rang va tovush ohangi (`Tun 1–5`) hamda UZ/EN/RU daraja nomlari; oldingi `2.9.5` vertikal modal markazlash va blur dizayni saqlandi.

[Yakuniy regressiya va topshirish qaydlari (2.3.0, 37/37 o‘tdi)](Builds/PixelHunt-2.3.0-Handoff.md) · [2.7.0 QA arxivi](Builds/PixelHunt-2.7.0-QA.md)

## Saqlov

- Yangi kampaniya `pixelhunt.progress.v3` kalitiga yoziladi. `pixelhunt.progress.v1` o‘zgarishsiz qoladi. Undagi v1 yoki v2 eski kolleksiya bo‘lsa, menyu yangi rasmlar birinchi darajadan boshlanishini tushuntiradi. Eski albomni avvalgi mos versiyada ochish mumkin.
- Eski kalitdagi v3 holati tekshirilib, yangi kalitga nusxalanadi. Keyingi ochilishda yangi kalit ustuvor. Eski energiya qiymati birinchi ochilishda o‘qiladi. Keyingi saqlovlarda doska va energiya bitta yozuvga tushadi, shu sabab qayta boshlash saqlanmasa, eski doska o‘zining energiya holati bilan qaytadi.
- Berry Kitty yoki Tropical Parrot eski saqlovdan davom ettirilganda, qutilar saqlangan tartibda ochiladi. Daraja yangidan boshlanganda 2.3.0 tartibi ishlatiladi.
- Lokal serverda oddiy o‘yin brauzer xotirasidan foydalanadi. CrazyGames’da mehmon va hisobga kirgan o‘yinchining ma’lumotlari faqat [SDK Data Module](https://docs.crazygames.com/sdk/data/) orqali olinadi. Portalda **Progress Save** yoqilishi kerak. O‘qish amalga oshmasa, sahifani qayta oching. Lokal mock sinovlari natijalari hisobotda berilgan.

## O‘yin

Yigirmata rasm, 16 rang va beshta ishchi slot mavjud. Pastda uch qator ko‘rinadi. Har ustunning faqat oldingi kartasini bosing yoki klaviaturadagi **1**–**5** tugmalaridan foydalaning. Keyingi karta yuqoriga siljiydi.

Yo‘l yopiq bo‘lsa, yuborilgan karta slotda kutadi. Boshqa rangdagi chumolilar yo‘l ochgach, u ishlay boshlaydi. **Yordam** keyingi kartani va mos ochiq piksellarni yoritadi. Besh slot ham tiqilib qolsa, bitta energiya sarflanadi.

Birinchi rasm **Juicy Watermelon** tugaganda otkritkadan bir marta jilo o‘tadi. **Kamroq animatsiya** yoqilsa, rasm darhol tayyor ko‘rinadi.

**Sozlamalar** orqali o‘zbek, ingliz yoki rus tilini tanlang. Til tanlanmagan bo‘lsa, brauzer tili ishlatiladi. Qo‘llanmagan til uchun inglizcha ochiladi.

Birinchi bosishdan keyin fon musiqasi boshlanadi. **Sozlamalar** ichida **Musiqa** va **Effektlar** balandligini alohida o‘zgartiring. Foizni bosish ovozni o‘chiradi, **O‘chiq** tugmasi avvalgi balandlikni qaytaradi.

Yangi o‘yinni **O‘ynash** bilan boshlang. Saqlangan rasm **Davom etish** orqali ochiladi. O‘yin paytida yuqori chapdagi **Pauza**, klaviaturada **P** yoki **Esc** ishlaydi. Menyuda strelkalar yoki Tab bilan tanlang, Enter yoki bo‘sh joy tugmasi bilan oching. Esc oldingi oynaga qaytaradi.

## Lokal ishga tushirish

Unity Hub’da **6000.3.10f1** va **Web Build Support** modulini o‘rnating. Editor’da ishlash uchun `Unity3D` papkasini loyiha sifatida oching va `Assets/Burrow/LanternGlade.unity` sahnasini tanlang.

Git’dan yangi nusxa olganda WebGL eksportini yarating. Unity Editor’da shu loyihani yopib, Windows PowerShell’da repo ildizidan quyidagi buyruqlarni bajaring. Unity boshqa joyga o‘rnatilgan bo‘lsa, manzilni moslang. Paketlash va lokal server uchun Python 3 kerak.

~~~powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.10f1\Editor\Unity.exe"
& $unity -batchmode -nographics -quit -projectPath "$PWD\Unity3D" -buildTarget WebGL -executeMethod MosaicBurrow.Editor.BurrowBuild.Web -logFile "$PWD\webgl.log" | Out-Host
if ($LASTEXITCODE -ne 0) { throw "Unity build xatosi. webgl.log faylini tekshiring." }
python Tools/package_pixelhunt.py
~~~

Eksport `Builds/PixelHunt-Web` ichiga, paket `Builds/PixelHunt-Web.zip` fayliga yoziladi. [Lokal o‘yin manzili](http://127.0.0.1:8523/) har doim shu papkadagi joriy WebGL eksportini ochadi. Yangi build tayyor bo‘lgach, ochiq sahifani oddiy yangilang. Manzilga versiya qo‘shish yoki serverni qayta ishga tushirish shart emas.

Server ishlamayotgan bo‘lsa, loyiha papkasida quyidagi buyruqni bajaring. Terminalni ochiq qoldiring. Server Unity fayllari uchun gzip va WebAssembly sarlavhalarini yuboradi.

~~~powershell
python Tools/preview_pixelhunt.py
~~~

Windows regressiyasi uchun Playwright, Chrome, 64 bitli Python 3, Pillow, NumPy va mavjud Security jurnalini o‘qish huquqi kerak. Playwright odatiy modul yo‘lida bo‘lmasa, `PLAYWRIGHT_PATH` orqali uning manzilini bering. Server ishlab turganida boshqa terminaldan bajaring.

~~~powershell
node Tests/Web/check-browser-config.cjs
node Tests/Web/check-regressions.cjs
~~~

Ikkinchi buyruq Windows’da qoidalar, paket, lokal HTTP va brauzer sinovlarini bajaradi. Dalillar yangi vaqtinchalik papkaga yoziladi. Boshqa joy kerak bo‘lsa, `PIXELHUNT_TEST_OUTPUT` uchun yangi papka tanlang. [Windows kuzatuvi](Tests/Web/Windows-Playwright.md) jurnalni o‘qiy olmasa yoki yangi 4625 yoki 4740 chiqsa, sinovni to‘xtatadi.

## Loyiha xaritasi

Git’da manba, sinovlar, hisobotlar va avval qo‘shilgan media saqlanadi. Yangi sinov kadrlari lokal qoladi. Ularni yaratish tartibi [joriy hisobotda](Builds/PixelHunt-QA.md) berilgan. Tayyor eksportlar, ZIP paketlari, manifestlar, ish qaydlari va eski versiya arxivlari lokal qoladi. Tarixiy hisobotlardagi shu fayllarga hamda lokal serverlarga havolalar tegishli arxiv mavjud bo‘lganda ishlaydi.

| Joy | Vazifasi |
|---|---|
| [Unity3D](Unity3D/) | Unity 6.3 va C#. LanternGlade sahnasi, BurrowGame, HUD, chumoli modeli va animatsiyasi. WebGL eksporti uchun MosaicBurrow.Editor.BurrowBuild.Web ishlatiladi. |
| [Art3D](Art3D/) | [Blender manbasi](Art3D/Copper%20Ant.blend), model, yog‘och, kartalar va Berry Swirl rasmini tayyorlash skriptlari. |
| [Builds](Builds/) | Joriy eksport, ZIP, `Builds/PixelHunt-manifest.json`, QA hisobotlari va brauzer kadrlari. |
| [Tests](Tests/) va [Tools](Tools/) | Qoidalar, temp, saqlov namunalari, brauzer sinovlari, lokal server, paket va taqqoslash sahifasini tayyorlash. |
| [1.1.0 hisoboti](Builds/PixelHunt-1.1.0-QA.md) | Eski eksport Builds/QA-1.1.1/old ichida. Oldingi va yangi temp o‘lchovlari saqlandi. |
| [1.1.1 hisoboti](Builds/PixelHunt-1.1.1-QA.md) | Eksport Builds/Visual/before ichida. Taqqoslash sahifasini media papkalari bilan birga saqlang. |
| [1.2.0 hisoboti](Builds/PixelHunt-1.2.0-QA.md) | Menyu qo‘shilishidan oldingi `Builds/Release-1.2.0/PixelHunt-Web.zip` va manifest saqlandi. |
| [1.3.0 hisoboti](Builds/PixelHunt-1.3.0-QA.md) | Ovoz qo‘shilishidan oldingi `Builds/Release-1.3.0/PixelHunt-Web.zip` va menyu kadrlari. |
| [1.4.0 hisoboti](Builds/PixelHunt-1.4.0-QA.md) | Musiqa va effektlar, 3D tugmalardan oldingi `Builds/Release-1.4.0/PixelHunt-Web.zip`. |
| [1.5.0 hisoboti](Builds/PixelHunt-1.5.0-QA.md) | 3D tugmalar, yangi qoidalardan oldingi `Builds/Release-1.5.0/PixelHunt-Web.zip`. |
| [1.6.0 hisoboti](Builds/PixelHunt-1.6.0-QA.md) | Ruby Cap, qaytarish va bekor qilish sinovlari. Eski eksport `Builds/Release-1.6.0/PixelHunt-Web.zip` ichida. |
| [1.6.1 hisoboti](Builds/PixelHunt-1.6.1-QA.md) | Slot belgilari va kartani oldindan ko‘rish. Til tanlovi qo‘shilishidan oldingi eksport `Builds/Release-1.6.1/` ichida. |
| [1.7.0 hisoboti](Builds/PixelHunt-1.7.0-QA.md) | Uch tildagi interfeys va til tanlash sinovlari. Eski eksport `Builds/Release-1.7.0/` ichida. |
| [1.7.1 hisoboti](Builds/PixelHunt-1.7.1-QA.md) | Candy Heart jilosi. Avvalgi eksport, ZIP va manifest `Builds/Release-1.7.1/` ichida. |
| [1.8.0 hisoboti](Builds/PixelHunt-1.8.0-QA.md) | Lantern Glade ko‘rinishi, 38 ta WebGL regressiya sinovi va FPS o‘lchovlari. |
| [1.9.0 hisoboti](Builds/PixelHunt-1.9.0-QA.md) | Old qator va slot qoidalari, check/qulf/Undo olib tashlanishi (`pixelhunt.progress.v1` v2). |
| [2.0.0 hisoboti](Builds/PixelHunt-2.0.0-QA.md) | Cobalt-Blue 3D UI, Settings/Pause kabineti, 10 ta yangi mozaika va `5/5` energiya tizimi. |
| [2.2.1 hisoboti](Builds/PixelHunt-2.2.1-QA.md) | Avvalgi menyu, energiya, 3D qutilar va SDK bo‘yicha tarixiy qaydlar. |
| [2.2.2 hisoboti](Builds/PixelHunt-2.2.2-QA.md) | Kampaniya va SDK saqlovi sinovlari. Eksport `Builds/Release-2.2.2/` ichida. |
| [2.2.3 hisoboti](Builds/PixelHunt-2.2.3-QA.md) | Energiya tiklash, reklama javobi va doska saqlovi sinovlari. Eksport `Builds/Release-2.2.3/` ichida. |
| [2.4.2 hisoboti](Builds/PixelHunt-2.4.2-QA.md) | 2–9-daraja boshqotirma navbatlari, `PuzzleSolver` Hint, `No moves left` va `Out of energy` tuzatishlari. |
| [2.5.1 hisoboti](Builds/PixelHunt-2.5.1-QA.md) | 3-Hint limiti (+2 Ad), 4/5 xavf pulsi, 10/10 otkritka jilosi va chumoli/yuk/zarra Object Pool. |
| [2.6.0 hisoboti](Builds/PixelHunt-2.6.0-QA.md) | `Save()` chastotasi, keshlangan Hint maskalari, bufer/GC tozalovi va `+N` to‘lqin nishoni. |
| [2.7.0 hisoboti](Builds/PixelHunt-2.7.0-QA.md) | 3 Yulduz (`★★★`) ustalik tizimi, Albom nishonlari va 5 ta sokin daraja muhiti. |
| [2.3.0 hisoboti](Builds/PixelHunt-2.3.0-QA.md) | 2.3.0 WebGL relizi va 37/37 Playwright regressiya natijalari. |
| [2.2.4 hisoboti](Builds/PixelHunt-2.2.4-QA.md) | Quti belgisi olib tashlangan versiya. Eksport `Builds/Release-2.2.4/` ichida. |
| Lokal `progress.md` va loyiha tashqarisidagi arxiv | Canvas va ilk Unity prototiplari, eski loglar, tiklash tartibi va fayllar ro‘yxati. |

## Tarjimalar va shrift

O‘yin matnlari [Words.cs](Unity3D/Assets/Burrow/Words.cs) ichida, yuklanish va brauzer ko‘rsatmalari [WebGL shablonida](Unity3D/Assets/WebGLTemplates/MosaicBurrow/index.html). Ruscha matn va til tugmalari uchun [Nunito](https://github.com/google/fonts/tree/main/ofl/nunito) shriftining 900 vazni ishlatiladi. [OFL litsenziyasi](Unity3D/Assets/WebGLTemplates/MosaicBurrow/Licenses/Nunito-OFL.txt) WebGL paketiga kiradi. [Til sinovi](Tests/Web/check-languages.cjs) uchun Chrome va Playwright kerak.

## 2026-12-07 inventari

Unity Assets ichidagi 58 ta .meta GUID noyob. Fayl juftlari va loyiha ichidagi GUID bog‘lanishlari tekshirildi. Resources orqali nom bilan olinadigan 25 ta resurs, jumladan box00–14, Maple, shrift va belgilar saqlandi. WebGL shabloni, plaginlar va litsenziyalar ham eksportga kerak. CherryPicture.cs uchun faol chaqiriq topilmadi. U va .gitkeep manba manifestiga kirgani uchun joyida qoldi.

Bir xil SHA-256 ga ega bo‘lgan versiya kadrlari, test namunalari va litsenziyalar alohida yo‘llardan ishlatiladi. Faqat mustaqil havolasi topilmagan 15 ta takroriy kadr arxivga olindi. Unity sozlamalari saqlandi. Bee keshi keyingi yig‘ishda yana yaratilishi mumkin.

Tozalashdan keyin olti daraja qoidalari, uch versiyaning ZIP va eksportlari, joriy server fayllari tekshirildi. Chrome’da 390 × 740 sensorli emulyatsiya va 907 × 510 oynada o‘yin sinovdan o‘tdi. Taqqoslash sahifasida 41 ta PNG ochildi va 4 ta MP4 ijro etildi. Mavjud 1.2.0 eksporti o‘zgarishsiz qoldi.
