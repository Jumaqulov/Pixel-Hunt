# PixelHunt 2.13.10

Unity 6.3 va C# da yaratilgan WebGL boshqotirmasi. Chumolilar o‘z rangidagi piksellarni bittadan uyaga tashiydi. Yo‘l ochib, qirqta mozaika otkritkasini yig‘ing.

[Lokal o‘yin](http://127.0.0.1:8523/) · [Kadrlar va sinovlar](Builds/PixelHunt-QA.md) · [Grafik taqqoslash](Builds/Visual/compare.html)

## 2.13.10

- 3- va 7-bosqichning dastlabki yurishlarida so‘nggi bo‘sh joy uchun yagona ochiq rang bepul ko‘rsatiladi. Ish tugagan va so‘nggi joyga mos rang yo‘q bo‘lsa, Yordam reklama taklif qilmaydi.
- Ekran aylansa eski bosish bekor qilinadi. O‘yin telefonning kamera kesigi va tizim tugmalaridan chekinadi. Pauza fonini tayyorlashda ikkita vaqtinchalik tekstura qaytariladi.
- Otkritkaning 320 millisoniyalik jilosi rasm ilk marta chizilgandan keyin boshlanadi. Shu bilan rasmni tayyorlashga ketgan vaqt animatsiyaga ta’sir qilmaydi.
- CrazyGames’da til, ovoz, mehmon saqlovi va hisob almashishi tekshiriladi. Reklamani ko‘rish va o‘tkazib yuborish tugmalari teng. Reklama o‘chirilgani haqida SDK javob bersa, takliflar shu seansda yopiladi.
- Paketlashda HTML sahifasi, Unity resurslari, SDK chaqiruvlari, arxiv tarkibi va manifest tekshiriladi. [Joriy sinovlar va Preview tartibi](Builds/PixelHunt-QA.md)

## 2.13.9

- 11–40-bosqichlarda qutilar tanlanganda nishonlar rejalashtiriladi. Chumoli yo‘l ochilganda jo‘naydi. Tayyor yechimlar 1× va 2× tezlikda hamda yurishlar orasida kutib o‘ynalganda ishlaydi.
- 1–3-bosqichlarda hisoblagich, kutayotgan quti va ochiladigan ranglar tushuntiriladi. Dars Yordam sarflamaydi. Ishlayotgan va kutayotgan qutilar alohida belgilanadi.
- Keng ekranda mozaika chapda, boshqaruvlar o‘ngda. Albomda uzun nomlarga ikki qator ajratiladi. Joriy urinishni albomdan davom ettirish mumkin.
- Qayta boshlashda faol bonuslar himoyalanadi. Reklama oldidan mukofot sharti va saqlov tekshiriladi. Saqlov vaqtincha ishlamasa o‘yin yozishni qayta urinadi.

## 2.13.8

- Ishlatilmayotgan `CherryPicture` jadvali, to‘rtta eski tekstura va ularni yuklashga oid ortiqcha kod olib tashlandi. Endi grafik skriptlar o‘chirilgan rasmlarni qayta yaratmaydi.
- Avvalgi daraja va menyu dizayniga tegishli to‘rtta eskirgan skript va ikkita rasm olib tashlandi. 40 ta daraja, o‘yin qoidalari va saqlov formati o‘zgarmadi.

## 2.13.7

- Kampaniya sinovi ikkinchi darajada yashil qutini bo‘sh joyga qo‘yib, ortidagi jigarrang qutiga yo‘l ochadi. Sinov sahifani qayta yuklaganda yo‘ldagi chumolilarning yuklari saqlanishini ham tekshiradi. O‘yin qoidalari o‘zgarmadi.

## 2.13.6

- Birinchi qutini yuborishdan oldin albomdan joriy rasmni yana ochsangiz, 2× tezlik, Yordam qoldig‘i, ochilgan bonus slotlar va avvalgi mag‘lubiyat belgisi saqlanadi. Raundni yangilash uchun **Qayta boshlash** tugmasidan foydalaning.
- O‘yin yechimga olib boradigan yurishni topolmasa, **Yordam** sarflanmaydi va sabab ekranda ko‘rsatiladi.
- Albom endi kichik rasmlarni alohida tayyorlaydi. Katta ko‘rinish va g‘alaba oynasi uchun bir vaqtda bitta to‘liq o‘lchamdagi rasm saqlanadi.
- 10-darajaning tezlik sinovi qutilarning amaldagi tartibi va chumolilarning borish hamda qaytish yo‘llarini hisobga oladi. Brauzer sinovlari Playwright 1.62.1 bilan ishlashga moslandi.

## 2.13.5

- Lokal WebGL reklama SDK’siga tugma bosilganda qayta ulana oladi. 2× zaryadi tugagach, muvaffaqiyatli reklama +1 zaryad beradi. 2× joriy raundda faol bo‘lsa, zaryad keyingi raund uchun saqlanadi.
- 2×, yordam, energiya va qo‘shimcha slot reklamalari xato kelganda aniq xabar beradi. Mukofot reklama muvaffaqiyatli yakunlanganda beriladi.

## 2.13.4

- Lokal WebGL’da CrazyGames sinov reklamalari ishlaydi. Qo‘shimcha slot reklama tugaganda bittadan ochiladi va joriy raundga saqlanadi.

## 2.13.3

- Chumoli ko‘targan jigarrang va qora piksellar doskadagi tusini saqlaydi. Yukning ichki cheti ham piksel rangiga moslandi.

## 2.13.2

- Tezlik tugmasida doim 2× yozuvi ko‘rinadi. Tezlashtirish faol bo‘lganda oltin halqa bo‘ylab yaltirash aylanadi.

## 2.13.1

- Chumolilar 1× va 2× rejimlarida 5 foiz tezroq yuradi. Saqlov ochilganda yo‘ldagi chumolilar avvalgi joyidan davom etadi.

## 2.13.0

- 31–40-darajalarga lolazor uzra havo sharidan quyosh tutilishigacha o‘nta yangi mozaika qo‘shildi. Har darajada doska kattalashadi va beshinchi slotga qo‘yilganda yurishni to‘xtatadigan quti tanlovlari ko‘payadi. Beshta asosiy slot bilan barcha darajalarni yakunlash mumkin.
- Albom to‘rt sahifada 40 ta otkritka va 120 tagacha yulduzni saqlaydi. Avvalgi 30 ta otkritkani yig‘gan o‘yinchilar 31-darajadan davom etadi.

## 2.12.0

- 21–30-darajalarga o‘nta yangi mozaika qo‘shildi. Har darajada doska kattalashadi va beshinchi slotni tiqib qo‘yadigan quti tanlovlari ko‘payadi. Barcha darajalarni beshta asosiy slot bilan yechish mumkin.
- Albom uch sahifada 30 ta otkritka va 90 tagacha yulduzni saqlaydi. Eski saqlovda 20 ta otkritka to‘liq yig‘ilgan bo‘lsa, 21-daraja ochiladi.

## 2.11.1

- 11-darajadan boshlab beshta asosiy va ikkita reklama sloti bitta qatorda, bir xil o‘lchamda ko‘rinadi. Reklama slotlari qatorning ikki chetida turadi.

## 2.11.0

- 11–20-darajalarda o‘nta yangi mozaika bor. Doskalar yiriklashadi va bir-biriga bog‘liq ranglarni ochish uchun qutilarni tanlash qiyinlashadi.
- 11-darajadan boshlab ikkita qo‘shimcha slotning har biri bitta mukofotli reklama bilan joriy raundga ochiladi. Barcha darajalarni asosiy beshta slot bilan yakunlash mumkin.
- Albom yigirmata otkritkani ikki sahifada ko‘rsatadi. Avvalgi o‘nta rasm to‘plangan bo‘lsa, kampaniya 11-darajadan davom etadi.

## 2.10.0

- **Yordam** va **2× tezlik** nishonlari qolgan miqdorni ko‘rsatadi. `+` bosilganda mukofotli reklama ochiladi. Muvaffaqiyatli reklama keyin ishlatish uchun bittadan yordam yoki tezlik zaryadi beradi.
- Kampaniya bitta `2×` tezlik zaryadi bilan boshlanadi. Ishlatilganda tezlik raund oxirigacha saqlanadi. Keyingi raund `1×` dan boshlanadi va zaxiradagi zaryad o‘tadi. Oxirgi qutidan keyingi `AUTO` tezlik zaryad sarflamaydi.

## 2.9.7

- Oq piksellarni tashiydigan chumolilarning boshi va tanasi oq rangda ko‘rinadi.
- Chumoli qutidan chiqqanda uning soni bittaga kamayadi. Oxirgi chumoli chiqishi bilan uyacha bo‘shaydi va keyingi tanlangan quti shu joyga qo‘yilishi mumkin.
- Chumolilar `1×` va `2×` rejimlarida 12 foiz tezroq yuradi.

## 2.9.6

- Daraja qayta ochilganda **Yordam** qoldig‘i, jumladan 0 ta qolgan holat ham saqlanadi. Qoldiq yozilmagan eski saqlovlar darajaning standart miqdoridan davom etadi.
- Mukofotli reklama paytida energiya avtomatik tiklansa, reklama tugagach **+2 ⚡** joriy balansga qo‘shiladi. Balansning yuqori chegarasi **5 ⚡**.

## 2.9.5

**Barcha ekran o‘lchamlarida modallarni vertikal markazlash (Vertical Center)** va **2.9.4 – 2.8.0** yaxshilanishlari:
- «No moves left», «Restart?», «Pause», «Settings», «Energy», «Ad overlay», «Picture complete!», «Album» va «Detail» modallarining geometriyasi barcha ekran kengligi va balandligiga (`l.Height * 0.5f`) nisbatan matematik jihatdan aniq vertikal markazga (`Vertical Center`) keltirildi (`BurrowHud`, `MenuUI`, `PostcardUI`, `Tests/Web/player.cjs`);
- Har qanday modal ortida `ModalBlur.shader` 4 bosqichli Gaussian blur hamda yarim shaffof quyuq ko‘k shisha parda va qirollik kabineti dizayni;
- Oltin hoshiyali 3D kapsula tugmalar (`EnamelKey.shader`), otkritkalardagi `18×18` 3D emalli piksellar, `TrayArt/star.png` 3D yulduzlar, avtomatik `2×` (`AUTO`) yakuniy tezlik va 10 daqiqada `+1 ⚡` tiklanish.

[Yakuniy regressiya va topshirish qaydlari (2.3.0, 37/37 o‘tdi)](Builds/PixelHunt-2.3.0-Handoff.md) · [2.7.0 QA arxivi](Builds/PixelHunt-2.7.0-QA.md)

## Saqlov

- 11–40-bosqichlar uchun v3 saqloviga ixtiyoriy `dispatchPlan` maydoni qo‘shildi. Eski v3 faylida bu maydon bo‘lmasa, avval yo‘ldagi chumolilar va ular band qilgan piksellar tiklanadi. So‘ng qolgan yuk uchun navbat tuziladi.
- «Saqlanmadi» ko‘rinsa, o‘yinni ochiq qoldiring. Vaqtinchalik yozish xatosida o‘yin qayta urinadi. Boshqa oynada holat o‘zgargan bo‘lsa, amaldagi saqlov ustiga yozilmaydi. Bunday holatda oxirgi saqlangan o‘yinni qayta ochish kerak.

- Yangi kampaniya `pixelhunt.progress.v3` kalitiga yoziladi. `pixelhunt.progress.v1` o‘zgarishsiz qoladi. Undagi v1 yoki v2 eski kolleksiya bo‘lsa, menyu yangi rasmlar birinchi darajadan boshlanishini tushuntiradi. Eski albomni avvalgi mos versiyada ochish mumkin.
- `stars` 1–26-darajalardagi, `starsHigh` 27–40-darajalardagi eng yaxshi natijalarni saqlaydi. Eski v3 albomlar va davom etayotgan raundlar shu kalit orqali tiklanadi.
- Eski kalitdagi v3 holati tekshirilib, yangi kalitga nusxalanadi. Keyingi ochilishda yangi kalit ustuvor. Eski energiya qiymati birinchi ochilishda o‘qiladi. Keyingi saqlovlarda doska va energiya bitta yozuvga tushadi, shu sabab qayta boshlash saqlanmasa, eski doska o‘zining energiya holati bilan qaytadi.
- Berry Kitty yoki Tropical Parrot eski saqlovdan davom ettirilganda, qutilar saqlangan tartibda ochiladi. Daraja yangidan boshlanganda 2.3.0 tartibi ishlatiladi.
- Lokal serverda oddiy o‘yin brauzer xotirasidan foydalanadi. CrazyGames’da mehmon va hisobga kirgan o‘yinchining ma’lumotlari faqat [SDK Data Module](https://docs.crazygames.com/sdk/data/) orqali olinadi. Portalda **Progress Save** yoqilishi kerak. O‘qish amalga oshmasa, sahifani qayta oching.

### CrazyGames uchun eksport

[Developer Portal](https://developer.crazygames.com/) uchun `Builds/PixelHunt-Web.zip` ni **HTML5** turida tanlang. Arxiv ildizidagi `index.html` SDK v3 ni yuklaydi va saqlovni tekshirgach Unity WebGL’ni ishga tushiradi. [CrazyGames’ning Unity yuklovchisi](https://docs.crazygames.com/resources/optimization-tips/#indexhtml-and-your-custom-javascript) maxsus sahifani chetda qoldiradi. Shu sababli portal uchun HTML5 tanlovi muhim.

Progress Save bo‘limida [Data Module](https://docs.crazygames.com/sdk/data/) ni tanlang. [Preview](https://docs.crazygames.com/sdk/intro/#development-testing) orqali hisobga kirish, boshqa qurilmada saqlovni tiklash, ovoz va reklama javoblarini alohida tekshiring. [Basic Launch](https://docs.crazygames.com/requirements/ads/) vaqtida reklama o‘chiq bo‘ladi. Barcha 40 rasmni beshta asosiy joy bilan yakunlash mumkin.

## O‘yin

Qirqta rasm, 16 rang va beshta asosiy ish joyi mavjud. Uch qator quti ko‘rinadi. Har ustunning yuqori qutisini bosing yoki klaviaturadagi **1**–**5** tugmalaridan foydalaning. Keyingi quti yuqoriga siljiydi.

Yo‘l yopiq bo‘lsa, quti kutadi. Boshqa rangdagi chumolilar yo‘l ochgach, u ishlay boshlaydi. **Yordam** tavsiya etilgan qutini va unga mos ochiq piksellarni yoritadi. Bo‘sh joy tugab, hech bir chumoli yo‘l ocha olmasa, bitta energiya sarflanadi.

- **Bonus slotlar.** 11-darajadan boshlab ikkita qo‘shimcha slot bor. Har biri bitta mukofotli reklama tugagach joriy raund uchun ochiladi. Barcha darajalarni beshta asosiy slot bilan ham yakunlash mumkin.
- **Yordam va 2×.** Zaxira tugaganda reklama mavjud bo‘lsa, tugmada `+` chiqadi. Taklifni ochgach, reklamani ko‘rish yoki ortga qaytish mumkin. Reklama tugagach, tanlangan vositaga `+1` Yordam yoki `+1` tezlik zaryadi qo‘shiladi. Ishlatilgan 2× raund oxirigacha faol bo‘ladi. Shu paytda olingan yangi zaryad keyingi raund uchun saqlanadi.
- **Energiya.** Energiya tugaganda muvaffaqiyatli reklama `+2` energiya beradi. Balans `5` energiyadan oshmaydi.

Birinchi rasm **Juicy Watermelon** tugaganda otkritkadan bir marta jilo o‘tadi. **Kamroq animatsiya** yoqilsa, rasm darhol tayyor ko‘rinadi.

**Sozlamalar** orqali o‘zbek, ingliz yoki rus tilini tanlang. Saqlangan tanlov bo‘lmasa, avval `lang` parametri, so‘ng platforma va brauzer tili tekshiriladi. Mos keladigan til topilmasa, inglizcha ochiladi.

Birinchi bosishdan keyin fon musiqasi boshlanadi. **Sozlamalar** ichida **Musiqa** va **Effektlar** balandligini alohida o‘zgartiring. Foizni bosish ovozni o‘chiradi, **O‘chiq** tugmasi avvalgi balandlikni qaytaradi.

Yangi o‘yinni **O‘ynash** bilan boshlang. Saqlangan rasm **Davom etish** orqali ochiladi. O‘yin paytida yuqori chapdagi **Pauza**, klaviaturada **P** yoki **Esc** ishlaydi. Menyuda strelkalar yoki Tab bilan tanlang, Enter yoki bo‘sh joy tugmasi bilan oching. Esc oldingi oynaga qaytaradi.

O‘yinda **H** Yordamni, **F** tezlikni, **A** albomni, **R** qayta boshlashni, **E** energiya oynasini boshqaradi. **Q** va **W** ikki qo‘shimcha joyni tanlaydi. Tasdiqlash oynasidan **Esc** bilan chiqish mumkin.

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

## Sinovlar

Unity bilan kelgan C# kompilyatori yordamida `Tools/test_rules.ps1` 40 bosqichning qoidalarini va 45 ekran o‘lchamini tekshiradi. `Tools/test_rules.ps1 -Pace` asosiy 10 tezlik sinoviga qo‘shimcha ravishda 160 ta yurish ketma-ketligi va 30 ta saqlovdan tiklashni tekshiradi. `node Tests/Web/check-reward-bridge.cjs` saqlov, reklama va klaviaturani brauzersiz sinaydi. Eksportdan keyin `--build` bilan WebGL sahifasini ham solishtiring.

`python Tests/test_package_pixelhunt.py -v` vaqtinchalik fayllar bilan paketlashdagi xatolarni sinaydi. Joriy ZIP va manifestni qayta yozmasdan tekshirish uchun `python Tools/package_pixelhunt.py --check` buyrug‘ini bajaring. Lokal server ishlayotganda `--url http://127.0.0.1:8523` qo‘shilsa, HTTP sarlavhalari va javobdagi baytlar ham tekshiriladi.

[Android WebView sinovi](Tests/Android/README.md) shu eksportni alohida emulyatorda ochadi. U 65 ta umumiy ssenariyni Playwright orqali bajaradi. [Windows brauzer sinovlari](Tests/Web/Windows-Playwright.md) uchun jurnal kuzatuvi va ishga tushirish himoyasi saqlangan.

`Art3D/make_cobalt_ui.py` odatda tayyor `MenuDiorama.png` faylini saqlab qoladi. Korgi rasmini yangilash uchun `--mascot-source PATH` orqali asl rangli fonli tasvirni ko‘rsating. `time-berry.cjs` va `check-visual-captures.py` tarixiy 1.1.x va 1.2.0 versiyalardagi 36×44 rasmga mo‘ljallangan.

Windows regressiyasi uchun Node.js 20 yoki yangirog‘i, Chrome, 64 bitli Python 3, Pillow, NumPy va Security jurnalini o‘qish huquqi kerak. Birinchi buyruq Playwright 1.62.1 ni faqat sinovlar papkasiga o‘rnatadi. `PLAYWRIGHT_PATH` berilgan bo‘lsa, o‘sha nusxa ustuvor. Server ishlab turganida boshqa terminaldan bajaring.

~~~powershell
npm ci --prefix Tests/Web --ignore-scripts
node Tests/Web/check-browser-config.cjs
node Tests/Web/check-regressions.cjs
~~~

Oxirgi buyruq Windows’da qoidalar, paket, lokal HTTP va brauzer sinovlarini bajaradi. Dalillar yangi vaqtinchalik papkaga yoziladi. Boshqa joy kerak bo‘lsa, `PIXELHUNT_TEST_OUTPUT` uchun yangi papka tanlang. [Windows kuzatuvi](Tests/Web/Windows-Playwright.md) jurnalni o‘qiy olmasa yoki yangi 4625 yoki 4740 chiqsa, sinovni to‘xtatadi.

## Loyiha xaritasi

Git’da manba, sinovlar, hisobotlar va avval qo‘shilgan media saqlanadi. Yangi sinov kadrlari lokal qoladi. Ularni yaratish tartibi [joriy hisobotda](Builds/PixelHunt-QA.md) berilgan. Tayyor eksportlar, ZIP paketlari, manifestlar, ish qaydlari va eski versiya arxivlari lokal qoladi. Tarixiy hisobotlardagi shu fayllarga hamda lokal serverlarga havolalar tegishli arxiv mavjud bo‘lganda ishlaydi.

| Joy | Vazifasi |
|---|---|
| [Unity3D](Unity3D/) | Unity 6.3 va C#. LanternGlade sahnasi, BurrowGame, HUD, chumoli modeli va animatsiyasi. WebGL eksporti uchun MosaicBurrow.Editor.BurrowBuild.Web ishlatiladi. |
| [Art3D](Art3D/) | [Blender manbasi](Art3D/Copper%20Ant.blend), [40 ta daraja generatori](Art3D/generate_10_levels.py), daraja ma’lumotlari va [interfeys grafikasi](Art3D/make_cobalt_ui.py). |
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

Unity Assets ichidagi 58 ta .meta GUID noyob. Fayl juftlari va loyiha ichidagi GUID bog‘lanishlari tekshirildi. Resources orqali nom bilan olinadigan 25 ta resurs, jumladan box00–14, Maple, shrift va belgilar saqlandi. WebGL shabloni, plaginlar va litsenziyalar ham eksportga kerak. O‘sha paytda saqlangan `CherryPicture.cs` va `.gitkeep` fayllari 2.13.8 da olib tashlandi.

Bir xil SHA-256 ga ega bo‘lgan versiya kadrlari, test namunalari va litsenziyalar alohida yo‘llardan ishlatiladi. Faqat mustaqil havolasi topilmagan 15 ta takroriy kadr arxivga olindi. Unity sozlamalari saqlandi. Bee keshi keyingi yig‘ishda yana yaratilishi mumkin.

Tozalashdan keyin olti daraja qoidalari, uch versiyaning ZIP va eksportlari, joriy server fayllari tekshirildi. Chrome’da 390 × 740 sensorli emulyatsiya va 907 × 510 oynada o‘yin sinovdan o‘tdi. Taqqoslash sahifasida 41 ta PNG ochildi va 4 ta MP4 ijro etildi. Mavjud 1.2.0 eksporti o‘zgarishsiz qoldi.
