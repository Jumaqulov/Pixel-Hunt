# PixelHunt 2.13.10 QA & Build Manifest

- `productVersion: "2.13.10"`
- `AndroidBundleVersionCode: 42`
- **Build Target** — Unity 6000.3.10f1 WebGL, `MosaicBurrow.Editor.BurrowBuild.Web`
- **Archive** — `Builds/PixelHunt-Web.zip` (`8162775` bayt)
- **Archive SHA-256** — `2391d07c415dc1932f64190aa6762504f032d6c3722ced6c7172bf6881b1c190`
- **Manifest** — `Builds/PixelHunt-manifest.json`, 200 ta Unity manba fayli va 7 ta WebGL fayli

## 2.13.10 o‘zgarishlari va sinov natijalari

### CrazyGames uchun tayyorlangan paket

**HTML5** turida yuklash uchun ZIP ildizida `index.html` joylashgan. Unda til, mobil ekran chetlari, klaviatura, CrazyGames SDK v3 va saqlov ishga tushadi. [Unity yuklovchisi maxsus sahifani ishlatmaydi](https://docs.crazygames.com/resources/optimization-tips/#indexhtml-and-your-custom-javascript). Portalda Progress Save bo‘limidan [Data Module](https://docs.crazygames.com/sdk/data/) tanlanadi.

| Tekshiruv | Natija |
|---|---|
| Unity eksporti | 200 ta manba fayli SHA-256 bo‘yicha solishtirildi. Yig‘ish nusxasida faqat Unity qayta yaratgan sahnadagi ichki obyekt raqamlari farq qildi. |
| Mahalliy yuklash | HTML, yuklovchi, framework, WASM va ma’lumot fayli jami 8 259 458 bayt. [20 MB mobil mezon](https://docs.crazygames.com/requirements/technical/) bo‘yicha zaxira bor. SDK va boshqa tashqi trafik bilan yakuniy o‘lchovni portal birinchi `gameplayStart` gacha bajaradi. |
| Arxiv | `python Tools/package_pixelhunt.py --check` va `--url` orqali barcha fayllar, versiya, SHA-256, gzip va HTTP javoblari mos keldi. |
| Paketlash xatolari | `python Tests/test_package_pixelhunt.py -v` sinovlari 6/6. Yo‘qolgan, buzilgan, takrorlangan yoki ortiqcha fayllar hamda noto‘g‘ri server javoblari tekshirildi. Python `-O` bilan ham tekshiruv ishlaydi. |
| SDK | `node Tests/Web/check-reward-bridge.cjs --build` eksportni shablon bilan solishtirdi. Maketda hisob, til, ovoz, ishlamagan yozuv, boshqa sessiya, reklama javoblari va klaviatura tekshirildi. |

### O‘yin va boshqaruv

3- va 7-bosqichlarda dastlabki to‘rt tanlovdan keyin hali birorta piksel kelmagan va bitta joy qolgan bo‘lsa, o‘yin ochiq rangni tushuntiradi. Yagona mos quti bepul ajratiladi. Harakat tugab, oxirgi joyga mos rang qolmasa, Yordam mukofotli reklama ochmaydi. Besh asosiy joy, 40 rasm va qutilar tartibi saqlandi.

| Bosqich | Besh yurishli ketma-ketliklar | Beshinchi yurishda to‘xtab qolgan | To‘rt yurishdan keyin yagona ochiq rang uchun dars |
|---|---:|---:|---:|
| 1 | 243 | 0 | 0 |
| 2 | 232 | 0 | 0 |
| 3 | 243 | 32 | 16 |
| 7 | 3 125 | 1 250 | 140 |
| 30 | 3 125 | 420 | 0 |

`Tools/test_rules.ps1` har bir yurishdan keyin ish tugashini kutib, 6 968 ta besh yurishli ketma-ketlikni tekshirdi. Sonlar variantlar sonini bildiradi. Yangi o‘yinchilarning muvaffaqiyatini alohida kuzatish kerak. 30-bosqichda ochiq rang tanlansa ham 24 variant to‘xtab qoldi. Shu sababli dastlabki dars barcha rasmlarga tatbiq qilinmadi. 11–40-bosqichlardagi 750 ta ikki yurishli kombinatsiyadan 73 tasida hali birorta piksel yetkazilmagan edi.

- `Tools/test_rules.ps1 -Pace` bo‘yicha 10 tezlik sinovi, 160/160 ta tayyor yo‘l va 30/30 ta o‘rtadan tiklash o‘tdi. Ekran joylashuvi 45 o‘lcham va 40 bosqichda tekshirildi.
- Ekran o‘zgarsa yoki bir nechta barmoq tegsa, ushlab turilgan quti bekor qilinadi. Pauza fonida faqat oxirgi kichraytirilgan tekstura saqlanadi. Ikkita oraliq tekstura vaqtinchalik xotiraga qaytariladi.
- Reklamani ko‘rish va o‘tkazib yuborish tugmalari bir xil o‘lcham, rang va shriftda. Klaviaturaning dastlabki tanlovi reklamani o‘tkazib yuboradi. Reklama davomida Yordam vaqti saqlanadi. Takroriy yakun signali ikkinchi mukofot bermaydi. [Basic Launch](https://docs.crazygames.com/requirements/ads/) yoki bloklash signali kelgach, seansda boshqa taklif berilmaydi.
- Platformadagi bayram effekti birinchi rasm va har o‘nta rasmlik albom sahifasi ilk marta tugaganda chiqadi. [CrazyGames Happy time tavsiyasi](https://docs.crazygames.com/sdk/game/#happy-time)

### Android 16 WebView

Android 16 (API 36, x86_64) emulyatori va WebView 133.0.6943.137 da WebGL 2 ishladi. [Sinov vositasi](../Tests/Android/README.md) o‘yinni `127.0.0.1` orqali ochadi. 720 × 1440 ekran 360 × 720 CSS pikselga teng. Qurilma koeffitsiyenti 2 bo‘lsa ham o‘yin 1,5 chegarasi bilan 540 × 1080 piksel chizdi.

Yakuniy eksportda [65 ta WebGL ssenariysining](../Tests/Web/check-regressions.cjs) hammasi o‘tdi. Uchta seansda eksport yangilangandan keyin boshlangan sinovlar solishtirildi. Takroriy natijalar bir marta hisoblandi. Hisob, saqlov va reklama uchun SDK javoblari maketda berildi.

- `campaign` dastlabki uch rasmni 322/322, 316/316 va 784/784 bilan yakunladi. Ikkinchi rasmning o‘rtasida sahifa qayta yuklandi. `endings` 4–40-bosqichlarning har birida oxirgi qutidan boshlab g‘alaba oynasi, navbatdagi rasm yoki to‘liq albomni tekshirdi.
- 10-bosqichda 180 pikselga kelib qolgan ikkita yo‘l tekshirildi. Yechim qolmaganda Yordam kamaymadi. Boshqa tanlov 1 024/1 024 gacha yetdi. 11-bosqichda beshta joy va uchta yulduz bilan 1 224 piksel yig‘ildi.
- Eski albomdan 11-, 21- va 31-bosqichga o‘tish, 40 ta rasm va yulduzlar hisobi, 2× tezlik, bonus joylar, ovoz, klaviatura, uch til va SDK xatolari tekshirildi. Reklama boshlanganidan 121 soniya o‘tib kelgan kechikkan javob takroriy mukofot bermadi.

**Otkritka jilosi.** Birinchi rasmni tayyorlash 320 ms animatsiya vaqtining bir qismini egallardi. Taymer ilk chizish tugagach boshlanadi. Sinovda kadrlarni PNG ga o‘girish animatsiyadan keyinga ko‘chirildi. `sheen390` va `sheen907` odatiy tezlikda tekshirildi. Chap, markaz va o‘ngdagi yorug‘lik mos ravishda 97/181/233 hamda 78/131/209 ms da kuzatildi. Albom va keyingi rasm tugmalarini qo‘yib yuborish 390 pikselda 241 va 185 ms, 907 pikselda 261 va 307 ms da qayd etildi. Jilo yozuvlar hamda otkritkadan tashqaridagi tasvirga ta’sir qilmadi. Kamroq animatsiya rejimida jilo chiqmadi.

### Ekran aylanishi va yuklama

Quti bosilgan holda ekran yotiq holatga o‘tganda eski bosish bekor qilindi. Keyingi tanlov to‘g‘ri ishladi. Yo‘lda uchta chumoli borida pauza qilindi. Ekran tik holatga qaytganda ham, sahifa qayta yuklanganda ham saqlov to‘liq mos keldi.

Yakuniy eksportda har ikki bosqich navbat bilan uch martadan sinovdan o‘tdi. Har bir sinov yangi saqlovdan boshlandi. 1× tezlikda beshta asosiy joy ishlatildi. Bo‘sh joy paydo bo‘lganda navbatdagi quti tanlandi. 1-bosqichda har safar 8 ta, 40-bosqichda 7 ta quti yuborildi. Bir daqiqadan so‘ng ham ikkala rasmda tashish davom etayotgan edi.

| Bosqich | Uchta 60 soniyalik sinov, kadr/s | p95, ms | WASM eng ko‘p, MiB | Yuklash medianasi, ms | Yetkazilgan piksel |
|---|---|---|---:|---:|---:|
| 1 | 18,2 · 17,1 · 27,5 | 133,3 · 116,6 · 66,7 | 42,29 | 1 900 | 107 · 103 · 107 |
| 40 | 24,0 · 21,5 · 36,2 | 83,3 · 83,4 · 66,7 | 76,17 | 2 473 | 86 · 86 · 85 |

Kadrlar `requestAnimationFrame` chaqiruvlari orqali, p95 ular orasidagi vaqt bo‘yicha hisoblandi. Unity `usedWASMHeapSize` qiymati har soniyada o‘qildi. Bu faqat ishlatilgan WASM xotirasi. Yuklash vaqti avval ochilgan mahalliy sahifaga o‘tishdan yuklash paneli yopilguncha o‘lchandi.

**Ochiq masala.** Faol o‘yinda emulyator 30 kadr/s tezlikni barqaror ushlamadi. Dastlabki eksportdagi to‘rt yurishli sinovda 40-bosqich 7 piksel yetkazilgach kutib qolgan edi. O‘shanda olingan 53,9–58,1 kadr/s ko‘rsatkichi faol o‘yinni ifodalamaydi. Jismoniy telefonda ham bo‘sh joylarga yangi quti yuborib, ikkala bosqichni qayta o‘lchash kerak.

### Windows’dagi avvalgi uzilish

Avvalgi ikki seansni to‘xtatgan 4625 yozuvida jarayon `chrome.exe`, kirish turi `2`, holat `0xC000006D`, qo‘shimcha kod `0xC000006A` edi. [Microsoft izohiga ko‘ra](https://learn.microsoft.com/en-us/windows/security/threat-protection/auditing/event-4625) interaktiv kirishda noto‘g‘ri parol qayd etilgan. Bu yozuvlardan Chrome’ning aynan qaysi nusxasi yoki funksiyasi so‘rov yuborganini aniqlab bo‘lmaydi. Windows brauzeri qayta ochilmadi. `check-browser-config.cjs` va `check-launch-lock.cjs` brauzersiz o‘tdi.

### Portalda keyin tekshiriladigan holatlar

1. [Preview](https://docs.crazygames.com/sdk/intro/#development-testing) ichida mehmon o‘yinini ochish, hisobga kirish va saqlovni ikkinchi qurilmadan tiklash. SDK’dan qiymatning darhol qayta o‘qilishi bulutga sinxronlanganini kafolatlamaydi.
2. SDK ovoz sozlamasini almashtirish, reklamani ixtiyoriy o‘tkazish, rad javobida bepul davom etish va muvaffaqiyatli mukofotni bir marta olish. Basic Launch’da reklamalar o‘chiq.
3. Jismoniy telefonda 1- va 40-bosqichni tik va yotiq holatda ochish. Yangi o‘yinchilar bilan dastlabki uch rasmni qo‘shimcha izohsiz sinash.

## 2.13.9 QA & Build Manifest

- `productVersion: "2.13.9"`
- `AndroidBundleVersionCode: 41`
- **Build Target** — WebGL (`MosaicBurrow.Editor.BurrowBuild.Web`)
- **Archive** — `Builds/PixelHunt-Web.zip` (`8155090` bayt)
- **Archive SHA-256** — `ed865921fc66bf103cf46251739b28f8af979decf42774f9e1a8df54a76cc057`
- **Source Inventory** — `200` ta Unity manba fayli va `7` ta WebGL fayli

## 2.13.9 o‘zgarishlari va sinov natijalari

- 11–40-bosqichlarda quti tanlanganida tashish nishonlari rejalashtiriladi. Chumoli haqiqiy yo‘l ochilganda yo‘lga chiqadi. Yordam shu rejalashtirilgan yukni inobatga oladi. Besh asosiy joy, quti tartibi va barcha 40 rasm saqlandi.
- Birinchi rasmda tashish va hisob, ikkinchisida yashil 3 ortidagi jigarrang 33, uchinchisida chapdagi ochiq rang tushuntiriladi. 185/316 holatida darsdan oldin va Yordam bosilganidan keyin ham 3 ta Yordam qoldi. 7 va 30-bosqichlar boshida kutish qoidasi chiqdi.
- Albomdagi birinchi rasm ochiq, joriy rasmda hisob va «Davom etish» bor. Faol bonuslar, band joy yoki davom etayotgan tashish tasdiqsiz yo‘qolmaydi. 11-bosqich boshida tezlik va qo‘shimcha joy bilan qayta boshlash bekor qilingach ikkalasi ham saqlandi.
- Mukofotni olish taklifi, reklama oldidan saqlov, yozilgan holatni qayta o‘qish, vaqtinchalik xatoda takrorlash hamda boshqa sessiyaning yozuvini himoyalash tekshirildi. Qutilar tugaganda Yordam va qo‘shimcha joy taklif qilinmaydi. 2× zaryadi keyingi urinishga saqlanishi mumkin.
- Keng ekranda mozaika va boshqaruvlar alohida turadi. Albom 5 × 2 yoki 2 × 5 tartibga moslashadi. Klaviatura amallari, xato oynasidagi fokus va ko‘tarilayotgan qutini bosish hududi yangilandi. Bosh menyu ortidagi 3D kamera vaqtincha o‘chadi.

### O‘yin va saqlov

| Tayyor yechim | 2.13.8 | 2.13.9 | 2.13.9 o‘rtadan tiklab |
|---|---:|---:|---:|
| Tez 1× | 21/40 | 40/40 | 40/40 |
| Tez 2× | 22/40 | 40/40 | 40/40 |
| Kutib 1× | 29/40 | 40/40 | 40/40 |
| Kutib 2× | 29/40 | 40/40 | 40/40 |
| **Jami** | **101/160** | **160/160** | **160/160** |

- Unity 6000.3.10f1 Play Mode’da ajratilgan nusxa va xotiradagi profil ishlatildi. Qadam 1/60 s. Tez rejimda har 0,2 s da bo‘sh joy bo‘lsa quti jo‘natildi. Ikkinchi usulda oldingi tashish tugashi ham kutildi. 1–10 uchun `TrySolve`, 11–40 uchun `Win11…Win40` tanlandi. Har bir yo‘lda beshta oddiy joy ishlatildi. Ikkinchi sinovda qutilarning taxminan yarmi yuborilgach, ishchilar yo‘ldaligida JSON yozildi va o‘yinning o‘z yuklovchisi bilan o‘qildi.
- Windows o‘yinchisida 13-bosqichning 18 ta faol chumoli va 155 ta rejalashtirilgan nishonli yozuvi tiklandi. 11 qutidan keyin 316/1368 va bitta bo‘sh joy qoldi. 53 qutidan so‘ng 1368/1368 bo‘ldi.
- Dastlabki tik ekran tekshiruvidan keyin eski v3 yozuvida yo‘q `dispatchPlan` maydonini Unity bo‘sh obyektga aylantirishi aniqlandi. Moslik tuzatilib, 11–40-bosqichlarning 30 ta avvalgi shakldagi va 30 ta yangi JSON yozuvi muvaffaqiyatli tiklandi. Noto‘g‘ri nishonli navbat rad etilishi ham tekshirildi.
- `Tools/test_rules.ps1` 40 bosqich, 13 ekran o‘lchami, ikkala albom tartibi, bonus joylar, saqlovlar va yutqazuvchi beshinchi tanlov sinovlaridan o‘tdi. `Tools/test_rules.ps1 -Pace` 10 tezlik sinovi, 160 tayyor yo‘l va 30 ta qo‘shimcha o‘rtadan tiklashni yakunladi.

### Interfeys va qamrov

- Windows o‘yinchisida 390 × 844 o‘lchamda 34 ta va 907 × 510 o‘lchamda 8 ta kadr olindi. 40 nom × 3 til × 2 karta holati × 2 tartib bo‘yicha 480/480 matn Unity o‘lchoviga sig‘di. Ruscha 31 va 37-rasmlar ikkala o‘lchamda ko‘rildi.
- Intel UHD 730, Direct3D 11, 390 × 844. 1-bosqichda tinch holat va tashish, 40-bosqich boshida median 16,67 ms bo‘ldi. Tegishli p95 natijalari 16,68 / 16,92 / 16,68 ms, namunalar soni 150 / 105 / 150. Bu qisqa Windows o‘lchovi. Brauzer va mobil qurilma tezligi o‘lchanmadi.
- `node Tests/Web/check-reward-bridge.cjs --build` eksportni shablon bilan solishtirdi. SDK maketida vaqtinchalik xato, yozuvning jim rad etilishi, hisob almashishi, boshqa oynadagi yozuv, qayta ulanishda ovoz va klaviatura hodisalari tekshirildi. Windows profilida mukofot berilgach yozish xatosi taqlid qilindi. Qayta yozilganda bitta Yordam saqlandi. `check-browser-config.cjs` va `check-launch-lock.cjs` oflayn sinovlari o‘tdi.
- Unity Editor ishga tushishida `SearchInit.IndexationOnStartup` indeks xatosi va litsenziya tokenini yangilash xabari kuzatildi. Ikkala Play Mode sinovi ham yakun belgisini qaytardi. WebGL va Windows yig‘ishlari muvaffaqiyatli tugadi.
- Windows’dagi avvalgi 4625 hodisasi sabab Chrome regressiyasi ishga tushirilmadi. Android, jonli CrazyGames reklamasi, real o‘yinchilarning qiyinlikni sezishi hamda keyingi kunlarda qaytishi tekshirilmagan.

## 2.13.8 o‘zgarishlari va sinov natijalari

- 17 ta fayl olib tashlandi. Unity loyihasidan bo‘sh `.gitkeep`, `CherryPicture.cs`, `gold_pill.png`, `pigment-marks.png`, `speed.png`, `speed_1x.png` va ularga tegishli beshta `.meta` fayli chiqarildi. HUD endi ishlatilmaydigan pigment belgilarini yuklamaydi. `Art3D` ichidan avvalgi to‘rtta skript va ikkita rasm olib tashlandi.
- 94 ta `.meta` faylining har biri o‘z fayli yoki papkasiga mos keldi. Barcha GUID qiymatlari noyob. Unity yig‘ish hisoboti va Play Mode tekshiruvi 41 ta tekstura, 4 ta audio, 3 ta shader va 2 ta shrift borligini tasdiqladi. To‘rtta eski tekstura eksportga kirmadi.
- Alohida nusxada 40 ta daraja ma’lumotlaridan qayta yaratilgan uchta C# fayli amaldagi manbaga mos keldi. `make_cobalt_ui.py` orqali qayta yaratilgan 37 ta rasm va `make_tray_art.py` dagi `lock.png` asl nusxalari bilan pikselma-piksel bir xil chiqdi.
- `Tools/test_rules.ps1` 40 ta darajada, `-Pace` esa 10 ta tezlik sinovida o‘tdi. Unity Play Mode’da 1–3 va 10-darajalar yakunlandi. 2-darajada 16 ta chumoli yo‘lda bo‘lgan paytdagi saqlov qayta yuklanganda o‘zgarmadi. JavaScript tekshiruvi Unity yozgan 111 ta holatni brauzersiz tekshirdi.
- Avvalgi sinovlarda Windows 4625 hodisasi takrorlangani uchun Chrome qayta ishga tushirilmadi. Brauzer sozlamalari va ishga tushirish qulfini tekshiruvchi ikki oflayn test o‘tdi. Android va jonli CrazyGames portalida sinov o‘tkazilmadi.

## 2.13.7 o‘zgarishlari va sinov natijalari

- `campaign` sinovi Sweet Strawberry darajasida faqat darhol piksel yig‘a oladigan qutini tanlagani uchun 185/316 da kutib qolardi. Endi sinov `Tests/BerryTray/Verify.cs` dagi `StrawberryTrace` bo‘yicha 14 ta yurishni tekshiradi. 13-raqamli yashil quti bo‘sh joyga qo‘yilgach, 9-raqamli jigarrang quti ochiladi. O‘yin qoidalari o‘zgarmadi.
- Unity Play Mode’da 1–3-darajalar ketma-ket 322/322, 316/316 va 784/784 piksel bilan yakunlandi. 2-darajada 16 ta chumoli yo‘lda bo‘lganida o‘yin saqlandi. Qayta yuklashdan oldingi va keyingi saqlovlar baytma-bayt bir xil chiqdi. 10-darajadagi `TropicalWin` yo‘li 39 ta yurishda 1 024/1 024 pikselga yetdi.
- Sinov alohida Unity nusxasida, vaqtinchalik xotiradagi saqlov va soniyasiga 30 qadam bilan bajarildi. JavaScript tekshiruvlari Unity yozgan 111 ta holatda piksel va qutilar hisobini, 2-darajadagi tuzatilgan tanlovlarni, 3-darajadagi qolgan yurishlarni va 10-darajadagi yutuqli yo‘lni tasdiqladi.
- 2.13.6 sinovida Windows kuzatuvchisi yana to‘xtagani sababli 2.13.7 uchun Chrome ochilmadi. `campaign` va `tropical-win` ssenariylarining brauzerdagi yakuni hali tasdiqlanmagan. Android va jonli CrazyGames portalida sinov o‘tkazilmadi.

## 2.13.6 o‘zgarishlari

- Joriy, hali yig‘ilmagan otkritkani albomdan ochish avvalgi urinishni davom ettiradi. 2×, Yordam qoldig‘i, bonus slotlar va mag‘lubiyat belgisi saqlanadi. Yig‘ilgan rasmni qayta o‘ynash va raundni ataylab qayta boshlash alohida ishlaydi.
- Yordam yechim topolmaganda qutini taxminan tanlamaydi. Xabar uch tilda chiqadi, zaxira va yulduzlar uchun `hintUsed` belgisi o‘zgarmaydi. C# testi 10-darajada 32-qutidan keyin qolgan besh tanlovning hammasi mag‘lubiyatga olib kelishini, undan oldin esa xavfsiz tavsiya borligini tekshiradi.
- Albomdagi kichik rasmlarda har katak 3 × 3 piksel, katta rasmda 18 × 18 piksel. Piksel ma’lumotlari teksturaga to‘g‘ridan-to‘g‘ri yoziladi. Barcha 40 kichik rasm va eng katta otkritka uchun mip darajalari bilan hisoblangan hajm 8,50 MiB. Avval 40 ta katta rasm 93,93 MiB egallardi.
- `Tools/test_rules.ps1` barcha 40 darajada o‘tdi. `Tools/test_rules.ps1 -Pace` 10-darajaning 39 ta qutisini yechim tartibida yubordi. 1× va 2× rejimlaridagi 10 ta sinovda 1 024 tadan piksel yig‘ildi. 60 Hz simulyatsiyada ekranga bog‘liq chiqish nuqtasi o‘rniga qutining standart koordinatalari ishlatildi.
- `Tests/Web/package-lock.json` Playwright 1.62.1 ni belgilaydi. Chrome va Edge parametrlarini tekshirish 1.58.2 va 1.62.1 da o‘tdi. Jarayonlararo qulf, jurnal xatosi va kuzatuvchi uzilishi ham alohida sinovdan o‘tdi.

### 2.13.6 sinov natijalari

- Unity Play Mode’da 2-, 11- va 40-darajalarda albomdan joriy rasmga qaytilganda saqlov o‘zgarmadi. 10-darajada xavfsiz yurish bir martagina Yordam sarfladi. 32-qutidan keyin ikki marta bosilganda zaxira 3 ta bo‘lib qoldi, `hintUsed` belgisi yoqilmadi va uchala tilda ogohlantirish qaytdi. Yutuqli yo‘lda 1 024 piksel yig‘ildi.
- Unity Editor’da 2.13.5 va 2.13.6 tekstura keshlarini bir xil qurilmada taqqosladik. Alohida loyiha nusxasida ekran chizmasdan rasm yaratish va kesh funksiyalari chaqirildi. `Profiler.GetRuntimeMemorySizeLong` bo‘yicha 40 ta eski tekstura 219,21 MiB, 40 ta kichik tekstura va 40-darajaning katta rasmi 17,12 MiB egalladi. To‘rt sahifa ikkinchi marta ochilganda yangi kichik tekstura qo‘shilmadi. Katta rasm almashtirilganda 41 ta, kesh bo‘shatilganda 0 ta tekstura qoldi. Bu o‘lchov faqat Unity Editor’dagi albom teksturalariga tegishli.
- Chrome 158 da 59 ssenariydan 46 tasi o‘tdi. `album-resume` 2×, Yordam, mag‘lubiyat belgisi va bonus slotning saqlanishi, qayta yuklash va ataylab qayta boshlashni tekshirdi. Saqlov migratsiyasi, reklama maketlari, 40 otkritka va 120 yulduz, uch ekran o‘lchami, tillar, 390 va 907 piksel kenglikdagi otkritka kadrlari ham tekshirildi.
- `campaign` ikkinchi darajaga yetganda Windows Security jurnalida 4625 hodisasi qayd etildi. Kuzatuvchi jarayonlarni yopdi. Bitta ssenariy uzildi, qolgan 12 tasi, jumladan `tropical-trap`, brauzerda boshlanmadi. To‘liq regressiya yakunlanmadi. Android va jonli CrazyGames portali bu versiyada sinovdan o‘tkazilmadi.
- Keyingi nazoratli Chrome seansida 13 ta ssenariydan 11 tasi o‘tdi. Jumladan, `tropical-trap` da Yordam zaxirasi 3 ta bo‘lib qoldi, `endings` 4–40-darajalar yakunini tekshirdi va 11-daraja beshta joy bilan 1 224/1 224 pikselga yetdi. `campaign`da yuqoridagi tanlov xatosi aniqlandi. `tropical-win` 180/1 024 pikselga yetgach, Windows 4625 hodisasi qayd etildi. Kuzatuvchi barcha sinov jarayonlarini yopdi. Ikki seans bo‘yicha 59 ta ssenariyning 57 tasi Chrome’da o‘tdi.

## 2.13.5 o‘zgarishlari

- Lokal SDK dastlab ulanmasa, mukofot tugmasi bosilganda ulanish qayta sinaladi. 2× reklama tugagach +1 zaryad beradi. Faol 2× o‘yin oxirigacha davom etadi, yangi zaryad keyingi raund uchun saqlanadi.
- 2×, yordam, energiya va bonus slotlar reklama tugashi hamda xatosini bir xil qabul qiladi. SDK chaqiruvi rad etilganda o‘yin tiklanadi va xabar chiqadi.
- Rasmiy CrazyGames lokal SDK’sida 2× zaryadi, yordam, chap va o‘ng slot hamda energiya menyusi va yutqazish oynasidagi +2 mukofot tekshirildi. SDK birinchi yuklanishda bo‘lmagan holatda 2× tugmasi uni qayta yukladi. Reklama tugagach zaryad 0 dan 1 ga o‘tdi va sahifa yangilangach saqlandi.
- Production SDK maketi muvaffaqiyat, reklama xatosi, rad etilgan asinxron chaqiruv va kech kelgan yoki takrorlangan javoblarni sinadi. Mukofot muvaffaqiyatli yakunlangan so‘rov uchun bir marta berildi. Portal saqlovi qayta ochildi.

## 2.13.4 o‘zgarishlari

- Lokal WebGL CrazyGames SDK’ni sinov reklamalari uchun ishga tushiradi. Qo‘shimcha slot faqat muvaffaqiyatli reklama tugaganda ochiladi. Lokal saqlov brauzer xotirasida davom etadi.
- Chrome’da oddiy lokal manzildan 11-daraja ochildi. CrazyGames SDK har bir slot uchun taxminan besh soniyalik sinov reklamasini ko‘rsatdi. O‘ng slot reklama tugagach ochildi va sahifa yangilanganda saqlandi. Chap slot keyingi reklama tugagach ochildi.
- Tanlangan 9 ta Chrome ssenariysi o‘tdi. Reklama xatosidan keyin slot qulfligicha qoldi. Takroriy SDK javobi qo‘shimcha slotni ochmadi. Lokal va portal saqlovlari sinovdan o‘tdi.

## 2.13.3 o‘zgarishlari

- Chumoli pikselni ko‘targanda yuzaning yoritilishi doskadagi pikselga mos qoladi. Umber va Cocoa piksellarining ichki hoshiyasi o‘z pigmenti bilan bo‘yaladi.
- Chrome’da 390 × 740 va 907 × 510 o‘lchamlarida 1× va 2× tashish kadrlari solishtirildi. Jigarrang piksel yuzasining doskadagi tusidan median RGB farqi 255 ballik shkalada 23–25 dan 1–3 gacha kamaydi. Oq pikselning o‘lchangan rangi bir xil qoldi. 2.13.2 saqlovidan pikselni ko‘targan chumoli tiklandi va yukini uyaga yetkazdi.

## 2.13.2 o‘zgarishlari

- Tezlik tugmasi doim 2× belgisini ko‘rsatadi. 2× faol bo‘lganda oltin halqa bo‘ylab yaltirash aylanadi. Kamroq animatsiya sozlamasida faol holat tinch yaltirash bilan belgilanadi.
- Chrome’da 390 × 740 va 907 × 510 o‘lchamlaridagi kadrlar solishtirildi. Qo‘lda yoki avtomatik yoqilgan 2× holatida harakat sariq halqa ichida qoldi. Oddiy rejimda va raund qayta boshlanganda halqa tinch turdi. Tezlik zaryadi va 320, 390 hamda 907 piksel kenglikdagi tugmalar sinovdan o‘tdi.

## 2.13.1 o‘zgarishlari

- Chumolilarning yurish tezligi 1× va 2× rejimlarida 5 foiz oshirildi.
- v3 saqlovidagi yo‘l holati avvalgi birliklarda yoziladi. Saqlov qayta ochilganda chumoli o‘sha joydan yangi tezlikda yurishda davom etadi.
- Chrome’da 60 Hz sinov soati bilan bir xil qatnov 1× rejimida 27,88 soniyadan 26,55 soniyaga, 2× rejimida 13,95 soniyadan 13,27 soniyaga qisqardi. Har ikki rejimda 2.13.0 da yuk olib ketayotgan chumoli 2.13.1 da yo‘lning o‘sha joyidan davom etdi.
- 31–40-darajalar yangi tezlik bilan, ikkala bonus slot qulflangan holda, uchta 1× va bitta 2× harakat profilida yechildi. 39-daraja muqobil quti ketma-ketligi bilan WebGL’da ham boshidan oxirigacha o‘tildi. Beshta asosiy slot bilan 2 860 ta piksel yig‘ildi va reklama so‘rovi yuborilmadi.

## 2.13.0 o‘zgarishlari

- Tasdiqlangan o‘nta mozaika 31–40-darajalarga ko‘rsatilgan tartibda qo‘shildi. Doskalar 2 448 pikseldan 2 912 pikselgacha kattalashadi. Beshinchi slotni tiqib qo‘yadigan turli quti tanlovlari 25 tadan 34 tagacha oshadi.
- Albom to‘rt sahifada 40 ta otkritka va 120 tagacha yulduzni ko‘rsatadi. 30 ta otkritkali eski saqlov 31-darajani ochadi. Eski daraja qayta o‘ynalayotgan saqlov shu raunddagi doskadan davom etadi.
- v3 saqlovidagi `collection` va `failedMask` 40 darajani qamrab oladi. `stars` 1–26-darajalarni, `starsHigh` 27–40-darajalarni saqlaydi. Barcha to‘rtta maydon JavaScript orqali JSON qayta yozilganda aniq qoladi.

## 2.12.0 o‘zgarishlari

- Tasdiqlangan o‘nta mozaika 21–30-darajalarga kiritildi. Har bir doska avvalgisidan kattaroq. O‘yin qoidalari bilan tekshirilgan beshinchi slotdagi yutqazdiradigan tanlovlar 15 tadan 24 tagacha oshadi.
- Albom uch sahifada 30 ta otkritkani ko‘rsatadi va jami 90 tagacha yulduzni saqlaydi. Eski saqlovda 20 ta otkritka to‘plangan bo‘lsa, 21-daraja ochiladi. Avvalgi daraja qayta o‘ynalayotgan holat ham saqlanadi.
- v3 saqlovida `stars` 1–26-darajalarning yulduzlarini saqlaydi. `starsHigh` 27–30-darajalarni qamrab oladi. Ikkala son JavaScript orqali JSON qayta yozilganda aniq qoladi.

## 2.11.1 o‘zgarishlari

- 11-darajadan boshlab beshta asosiy slot kichraytirildi va reklama slotlari qatorning ikki chetiga joylashtirildi. Yettita slot bir xil o‘lchamda va bitta ramkada ko‘rinadi.

## 2.11.0 o‘zgarishlari

- Kampaniyaga 11–20-darajalar va o‘nta original otkritka qo‘shildi. Albom ikki sahifa bo‘ldi.
- 11-darajadan boshlab har raundda beshta asosiy va ikkita qulflangan slot mavjud. Muvaffaqiyatli mukofotli reklama bosilgan slotni ochadi. Slot raundni davom ettirganda saqlanadi va yangi urinishga o‘tmaydi.
- 2.10.0 da yakunlangan albom saqlovi 11-darajadan davom etadi. Yulduzlar hisobi 20-darajagacha saqlanadi.

## Qiyinchilik va beshta slot bilan sinov

`Tools/test_rules.ps1` o‘yin ishlatadigan `ColorTray` va `MosaicRoutes` orqali har bir yangi darajani boshidan oxirigacha beshta slotda yechdi. Taxtadagi barcha piksellar uyaga yetdi. Sinov Yordamni ochilishda va to‘rtta slot band bo‘lgandagi tanlovda ham tekshirdi.

Qiyinchilik ko‘rsatkichi yechim davomida to‘rtta slot band turganda beshinchi slotga qo‘yilsa doskani tiqib qo‘yadigan turli qutilar soni. 10-darajada bu ko‘rsatkich 4 ta edi.

| Daraja | Mozaika | Doska | Piksellar | Yutqazdiradigan tanlovlar |
|---:|---|---:|---:|---:|
| 11 | Chiroqchi tipratikan | 34 × 36 | 1224 | 5 |
| 12 | Nilufar ko‘prigi | 34 × 38 | 1292 | 6 |
| 13 | Qo‘ziqorin qishlog‘i | 36 × 38 | 1368 | 7 |
| 14 | Shamol tegirmoni | 36 × 40 | 1440 | 8 |
| 15 | Suvosti g‘ori | 36 × 42 | 1512 | 9 |
| 16 | Billur koni | 38 × 42 | 1596 | 10 |
| 17 | Bulut kemasi | 38 × 44 | 1672 | 11 |
| 18 | Soat bog‘i | 40 × 44 | 1760 | 12 |
| 19 | Yulduz rasadxonasi | 40 × 46 | 1840 | 13 |
| 20 | Ajdar minorasi | 42 × 46 | 1932 | 14 |
| 21 | Marjon toshbaqasi | 42 × 47 | 1974 | 15 |
| 22 | Kuzgi poyezd | 43 × 47 | 2021 | 16 |
| 23 | Qutb mayog‘i | 43 × 48 | 2064 | 17 |
| 24 | Sahro karvoni | 44 × 48 | 2112 | 18 |
| 25 | Zumrad tovus | 44 × 49 | 2156 | 19 |
| 26 | Osma bog‘lar | 45 × 49 | 2205 | 20 |
| 27 | Yulduz kiti | 45 × 50 | 2250 | 21 |
| 28 | Chiroqlar bozori | 46 × 50 | 2300 | 22 |
| 29 | Chaqmoq ko‘prigi | 46 × 51 | 2346 | 23 |
| 30 | Olovli feniks | 47 × 51 | 2397 | 24 |
| 31 | Lolazor uzra havo shari | 48 × 51 | 2448 | 25 |
| 32 | Kungaboqar va asalari | 48 × 52 | 2496 | 26 |
| 33 | Muzlikdagi pingvinlar | 49 × 52 | 2548 | 27 |
| 34 | Moviy koshinli ayvon | 49 × 53 | 2597 | 28 |
| 35 | Yomg‘irli ko‘cha | 50 × 53 | 2650 | 29 |
| 36 | Sharshara bo‘yidagi kapalak | 50 × 54 | 2700 | 30 |
| 37 | Oydagi robot ustaxonasi | 51 × 54 | 2754 | 31 |
| 38 | Marvaridli ahtapot | 51 × 55 | 2805 | 32 |
| 39 | Ko‘zgular zali | 52 × 55 | 2860 | 33 |
| 40 | Quyosh tutilishi | 52 × 56 | 2912 | 34 |

31–40-darajalar `390 × 740 / 60 FPS`, `907 × 510 / 30 FPS` va `320 × 568 / 45 FPS` o‘lchamlaridagi odatiy 1× harakat simulyatsiyalarida ham beshta slot bilan yechildi. Ikkala bonus slot qulflangan. 1–30-darajalarning mozaikalari, qutilari va palitrasi 2.12.0 bilan baytma-bayt solishtirildi.

Chrome `158.0.8127.108` da 2.13.0 WebGL yig‘ilmasi orqali o‘nta yangi daraja `390 × 740` o‘lchamida boshidan oxirigacha o‘ynaldi. Har bir darajada barcha piksellar yig‘ildi, beshta asosiy slot ishlatildi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Ikkala bonus slot qulflangan va reklama so‘rovlari soni nol edi. Sinovlarda bepul `2×` zaryadi va tezlashtirilgan brauzer soati ishlatildi. 40-darajadagi birinchi tezlashtirilgan urinishda sinov xavfsiz keyingi qutini topa olmadi. Boshlanishi odatiy kadr qadami bilan qayta sinovdan o‘tkazilganda barcha `2 912 / 2 912` piksel yetkazildi.

21–30 yechimlari `390 × 740 / 60 FPS`, `907 × 510 / 30 FPS` va `320 × 568 / 45 FPS` harakat simulyatsiyalarida ham o‘tdi. Har bir sinovda 24 tagacha chumoli bir vaqtda yurdi va ikkala bonus slot qulflangan edi. 1–20-darajalarning doskalari, qutilari va palitrasi `HEAD` bilan solishtirildi.

2.12.0 WebGL yig‘ilmasida `late-five-slot-clear` 21-darajani boshidan oxirigacha beshta slot bilan o‘ynadi. `1974 / 1974` piksel uyaga yetdi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Sinovda tezlashtirilgan brauzer soati va bepul `2×` zaryadi ishlatildi. `late-endings` barcha o‘nta yangi darajada oxirgi pikselni yetkazishni, keyingi rasmga hamda yakuniy albomga o‘tishni tekshirdi.

2.11.0 WebGL yig‘ilmasida 11-daraja boshidan oxirigacha o‘ynaldi. `1224 / 1224` piksel yig‘ildi, uchta yulduz olindi va energiya `5 / 5` bo‘lib qoldi. Faqat beshta asosiy slot va bepul `2×` zaryadi ishlatildi. Birinchi sinov quti tashilishi davom etayotganda 70 soniyalik chegaraga yetdi. Qayta sinovda piksellar kelishi kuzatildi va daraja to‘liq yakunlandi.

## Slotlar joylashuvi va reklama sinovi

2.11.1 da Chrome `158.0.8127.108` va CrazyGames SDK maketi bilan `320 × 568`, `390 × 740` hamda `907 × 510` o‘lchamlarida sinov o‘tdi. Yetti slot bitta qatorda ko‘rindi. O‘ng slot birinchi bo‘lib ochildi, quti va chumolilar bilan birga saqlovdan tiklandi. Chap slot keyingi reklama bilan ochildi. Xato va takroriy SDK javoblari qo‘shimcha slot ochmadi. Raund qayta boshlanganda ikkala slot ham qulflandi. 2.12.0 da `390 × 740` sinovi qayta o‘tdi.

## Yulduz saqlovi va albom sinovi

- `album-expansion-40` 30 ta eski otkritkadan 31-darajaga o‘tishni tasdiqladi. `album-replay-migration-40` 30 ta otkritka yig‘ilgan saqlovda qayta o‘ynalayotgan daraja, qutilar va yulduzlarning tiklanishini tekshirdi.
- `late-mastery` 40-darajadagi yutqazishni saqladi va qayta yuklaganda energiya ikkinchi marta yechilmasligini tekshirdi. Yordam ishlatilganidan keyingi yutuq bitta yulduz berdi, oldingi darajaning yozuvi saqlandi.
- `campaign-finale` 2.13.0 WebGL’da albomning to‘rt sahifasini, `40 / 40` otkritkani va qayta yuklanganda saqlanadigan `120 / 120` yulduzni tasdiqladi. `sdk-wide-album` kengaytirilgan qiymatlarni CrazyGames SDK maketi orqali yozib, qayta o‘qidi.
- `album-expansion` va `album-expansion-30` eski 10 hamda 20 otkritkali saqlovlardan 11 va 21-darajaga o‘tishni tasdiqladi. `album-replay-migration` avvalgi daraja qayta o‘ynalayotganda doska va yulduzlar saqlanishini tekshirdi.
- `campaign-finale` 2.12.0 WebGL’da 30-darajani oxirgi pikselidan yakunladi. O‘yin `30 / 30` otkritka va `90 / 90` yulduzni ko‘rsatdi, albomning uch sahifasi ochildi. Sahifa qayta yuklanib o‘yin davom ettirilganda yulduzlar qiymati saqlangan edi.

## Eksport tekshiruvi

- 2.13.9 uchun `Tools/package_pixelhunt.py --check` va `--check --url http://127.0.0.1:59125/` orqali 200 ta manba, manifest, ZIP va lokal serverdagi 7 ta WebGL fayli mosligi tasdiqlandi. Arxiv 2.13.8 ga nisbatan 8 687 baytga kattalashdi.

- Unity `6000.3.10f1` orqali `MosaicBurrow.Editor.BurrowBuild.Web` muvaffaqiyatli yakunlandi.
- `Tools/package_pixelhunt.py --check` va `--check --url http://127.0.0.1:53570/` 2.13.8 manbalari, ZIP, manifest va lokal serverdagi 7 ta WebGL fayli mosligini tasdiqladi. ZIP hajmi 2.13.7 ga nisbatan 18 359 baytga kamaydi.
- `Tools/package_pixelhunt.py --check --url http://127.0.0.1:28577/` 2.13.7 ZIP, manifest va lokal serverdagi 7 ta WebGL fayli mosligini tasdiqladi.
- `Tools/package_pixelhunt.py --check --url http://127.0.0.1:28576/` 2.13.6 ZIP, manifest va lokal server fayllarining mosligini tasdiqladi.
- `Tests/Web/check-browser-config.cjs` Chrome va Edge test sozlamalarini tekshirdi.
- `Tests/Web/check-regressions.cjs` orqali 2.13.5 uchun tanlangan 14 ta Chrome ssenariysi o‘tdi. Reklama javobi kechikkanda o‘yin davom etdi va reklama paytida taymer bergan energiyaga +2 mukofot qo‘shildi.
- `Tests/Web/check-regressions.cjs` orqali 2.13.1 uchun tanlangan 7/7 Chrome ssenariysi o‘tdi. Tezlik zaryadi, avtomatik tezlashish, yo‘ldagi saqlov, bonus slotlar va 40-darajalik albom tekshirildi.
- `Tests/Web/check-regressions.cjs` orqali 2.13.0 uchun tanlangan 20/20 Chrome ssenariysi o‘tdi. `level-31-to-40-endings` har bir yangi darajaning yakuni va keyingi darajaga yoki oxirgi albomga o‘tishini tasdiqladi.
- `Tests/Web/check-regressions.cjs` orqali 2.12.0 uchun tanlangan Chrome ssenariylarining 12/12 tasi o‘tdi.
- 2.11.1 uchun tanlangan Chrome ssenariylarining 9/9 tasi, jumladan bonus slotlar va albomning avvalgi ikki sahifasi o‘tgan.

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`, 2.13.9)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `29027670ab44c1e0a8a591be4939729becf3a35d64b20e07ef026dfbe7d32d8c` |
| `Build/PixelHunt-Web.framework.js.gz` | `9ccdd0ceeb46375233ef784ebcffd884d5786ad632b5613da9c72908c0729241` |
| `Build/PixelHunt-Web.loader.js` | `e1f2847ce908a0215a913a5f5112da3ed41dce2cc7b4db69e0e885048f0920fd` |
| `Build/PixelHunt-Web.wasm.gz` | `4b8ca34a5896fbba3f3fd4340ad89296c195c6763136ed008f4a06ce5ecaf5ab` |
| `index.html` | `43b6c32cdfa60aeaeb81730c8422a1014887c5670242238a3d41e2c1ed44462b` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
