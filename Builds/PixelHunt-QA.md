# PixelHunt 2.16.1 QA & Build Manifest

- `productVersion: "2.16.1"`
- `AndroidBundleVersionCode: 57`
- **Build Target** — Unity 6000.3.10f1 WebGL, `MosaicBurrow.Editor.BurrowBuild.Web`
- **Archive** — [Builds/PixelHunt-Web.zip](PixelHunt-Web.zip) (`8102598` bayt)
- **Archive SHA-256** — `b5dcc348ea1784a9c4f5675eb4cb85841fed41b0e095183d3279e402ceaeb1a5`
- **Manifest 2.16.1** — [Builds/PixelHunt-manifest.json](PixelHunt-manifest.json), 205 ta Unity manba fayli va 7 ta WebGL fayli

## 2.16.1 · CrazyGames saqlovlari

Avval menyuda qolgan oyna fokus yo‘qolganda yoki albom ochilganda eski holatni SDK’ga qayta yuborishi mumkin edi. Endi o‘yin saqlashdan oldin avval o‘qilgan barcha kalitlarni tekshiradi. Hisob yoki saqlov o‘zgargan bo‘lsa, eski sessiya yozishni to‘xtatadi. O‘yinchining avvalgi v3 saqlovlari mos keladi.

- 2.15.11 (`68dc73f`) va 2.16.1 bir xil sun’iy SDK bilan solishtirildi. O‘zgarmagan holatni uch marta saqlash so‘ralganda SDK’ga yozuvlar soni 3 tadan 0 taga tushdi. Ikki alohida nusxa sinovida birinchi sessiya oldinga o‘tgach, ikkinchisidan eski holatni yuborish urinishlari 1 tadan 0 taga tushdi.
- [SDK sinovida](../Tests/Web/check-sdk.cjs) tiklangan o‘yin menyusida energiya oshdi, albom ochilib yopildi va oyna fokusni yo‘qotib qayta oldi. Shu orada SDK’ga hech narsa yozilmadi. O‘yin davom ettirilganda birinchi yurish va tiklangan energiya saqlandi.
- [WebGL ko‘prigi](../Tests/Web/check-reward-bridge.cjs) uchun hisob almashishi, eskirgan saqlov, Web Locks ishlamasligi va sahifa tarixidan qaytish tekshirildi. Chromium Headless Shell’da ikkita varaq bilan sinovda ikkinchi varaq SDK’ni ishga tushirmadi. Birinchi varaq yopilgach **Retry** orqali o‘yin ochildi.
- C# sinovlari 50 bosqich va 51 ekran o‘lchamida o‘tdi. Oltita paketlash sinovi, ZIP, manifest va mahalliy HTTP tekshiruvlari o‘tdi.
- Sinovlar mahalliy WebGL va sun’iy SDK hisoblarida bajarildi. Web Locks bir brauzerdagi umumiy saqlash muhitiga taalluqli. Boshqa qurilmadagi o‘zgarishlarni SDK qaytarmaguncha o‘yin ko‘ra olmaydi. 2.16.1 jonli Preview’da sinovdan o‘tkazilmadi.

## 2.16.0 · Yordam, 2× va qo‘shimcha joylar

3-bosqich ilk bor tugagach, sarflangan Yordam va 2× zaryadlari bepul tiklanmaydi. Qolgan zaryadlar saqlanadi. 25% va 50% da bepul joy ochish olib tashlandi. Eski saqlovdagi ochiq joy shu raundda ishlaydi. Barcha bosqichlarda oxirgi quti avtomatik 2× ni bepul yoqadi.

- [C# sinovlari](../Tests/BerryTray/Verify.cs) 50 ta bosqichning beshta joy bilan yechilishini, 51 ta ekran o‘lchamini va bonus qoidalarini tekshirdi.
- [WebGL sinovlarida](../Tests/Web/check-energy.cjs) 3- va 11-bosqichlarda 25%, 50%, 75% chegaralari, 3-bosqichdan 4-bosqichga o‘tish, qayta boshlash, albomdan qaytish va eski saqlovdagi joy tekshirildi. Oxirgi qutida 6-bosqichda bitta zaryad, 50-bosqichda nol zaryad saqlanib qoldi.
- AMD Radeon va Direct3D 11 bilan [4-bosqichdagi beshta band joy sinovi](../Tests/Web/check-rules.cjs) 1× tezlikda o‘tdi. 6- va 50-bosqichda oxirgi quti qo‘yilganda o‘lchangan tezlik taxminan 2,01× bo‘ldi. SwiftShader bilan 907 × 510 oynada birinchi sinov sekinroq ishladi va vaqt mezonidan o‘tmadi.
- SDK ko‘prigi, oltita paketlash sinovi, ZIP, manifest, mahalliy HTTP va Basic Launch fayllari tekshiruvdan o‘tdi. Windows Security jurnaliga kirish bo‘lmagani uchun Chrome va Edge sinovlari o‘rniga alohida Chromium Headless Shell ishlatildi. Haqiqiy qurilmalar, jonli reklama va portal Preview bu versiyada tekshirilmadi.

## 2.15.11 · Sozlamalar va albom

**2026-yil 13-dekabr.** [Sozlamalar qatorlari](../Unity3D/Assets/Burrow/MenuUI.cs) ramkaning ichida, «Orqaga» tugmasi bilan bir kenglikda joylashadi. [Albom sahifasi raqami](../Unity3D/Assets/Burrow/BurrowLayout.cs) kartalar va navigatsiya orasida alohida joy egallaydi. Albom ortidan bosh menyu belgilarining ko‘rinishi bartaraf etildi.

- [Joylashuv sinovi](../Tests/Layout.cs) 51 o‘lcham va 50 bosqichni qamradi. [WebGL sinovlari](../design-qa.md) uch tilda, sakkiz ekran o‘lchamida o‘tkazildi. Sahifa raqamini bosish, kartani ochib yopish va oldingi sahifaga qaytish tekshirildi.
- O‘yin qoidalari, SDK ko‘prigi, oltita paketlash sinovi, Basic Launch fayllari, lokal va Wi-Fi nusxalari hamda 50 ta havolaning oddiy va FPS variantlari tekshiruvdan o‘tdi.
- Windows Security jurnalini o‘qish imkoniyati bo‘lmagani uchun repodagi Playwright sinovlari ishga tushirilmadi. Sinovlar ichki brauzerda bajarildi. Haqiqiy mobil qurilmalar va CrazyGames Preview alohida tekshiriladi.

## 2.15.10 · TinyPNG orqali siqilgan rasmlar

**2026-yil 13-dekabr.** Chrome’da TinyPNG orqali o‘yinning 40 ta PNG va bitta JPEG rasmi, shuningdek uchta PNG muqova siqildi. Har bir natijaning hajmi kichraydi. Fayl nomlari, piksel o‘lchamlari, formatlar va Unity import sozlamalari saqlandi. Ranglar va yarim shaffof chetlar siqishda biroz o‘zgardi. Eski sinov kadrlariga tegilmadi.

| Fayllar | 2.15.9, bayt | 2.15.10, bayt | Tejaldi |
|---|---:|---:|---:|
| O‘yin rasmlari (41) | 1 498 691 | 393 262 | 73,8% |
| CrazyGames muqovalari (3) | 8 010 889 | 1 058 482 | 86,8% |
| Jami rasmlar (44) | 9 509 580 | 1 451 744 | 84,7% |
| Alohida WebGL arxivi | 8 247 956 | 6 946 874 | 15,8% |

- Har bir fayl qayta ochilib, shaffofligi hamda oq va qora fonda ko‘rinishi asl nusxa bilan solishtirildi. WebGL menyusi, 1-bosqichda qutini yuborish va pauza, 6- va 17-bosqichlar brauzerda tekshirildi. Ekran o‘lchamlari 393 × 695, 768 × 1024 va 1366 × 768.
- Unity eksporti, 6 ta paketlash sinovi, SDK ko‘prigi, Basic Launch fayllari, lokal va Wi-Fi nusxalari, 50 ta havola va FPS variantlari tekshiruvdan o‘tdi. Haqiqiy qurilmalar va CrazyGames Preview sinovi hali ochiq.

## 2.15.9 · Chumoli ko‘targan piksel

**2026-yil 13-dekabr.** [Ko‘tarish paytida](../Unity3D/Assets/Burrow/BurrowAnts.cs) yuk bitta donadan boshlab asta kattalashadi. [Mozaika zichligiga qarab](../Unity3D/Assets/Burrow/BurrowGame.cs) eni hoshiya bilan 1,4–1,7 dona oralig‘ida cheklangan. [Ikki rangli hoshiya](../Unity3D/Assets/Burrow/GladeArt.cs) faqat yuk uchun har bir rangga bir marta chiziladi. Maydondagi donalar, chumolilarning tezligi va uyaga tushish tartibi o‘zgarmagan.

- 6-, 17- va 50-bosqichlarda saqlangan holatlar 2.15.8 va 2.15.9 da tiklandi. [Kadrlar](../design-qa.md) telefon, planshet va kompyuter o‘lchamlaridagi WebGL sinovidan olingan.
- 50 ta mozaika uchun hisoblangan eng katta nisbat 1,6844. Unity WebGL eksporti, SDK ko‘prigi, 6 ta paketlash sinovi, Basic Launch fayllari, lokal va Wi-Fi nusxalari hamda 50 ta havolaning oddiy va FPS variantlari tekshirildi. Haqiqiy qurilmalar va CrazyGames Preview sinovi hali ochiq.

## 2.15.8 · Qayta boshlash belgisi

**2026-yil 13-dekabr.** O‘yin paneli, pauza va bepul qayta urinish tugmalari [bitta oltin strelka](../Unity3D/Assets/Burrow/Resources/TrayArt/restart.png) asosida tayyorlandi. [Menyu generatori](../Art3D/make_cobalt_ui.py) shu tasvirni menyu to‘plamiga joylaydi. Eski skript tasvirni qayta yozmaydi.

- [Beshta kadr juftligi](../design-qa.md) telefon, planshet va kompyuter o‘lchamlarida solishtirildi. Boshqa oltita menyu belgisi pikselma-piksel bir xil. O‘yin paneli va pauza oynasidan tasdiqlash, bosqichni qayta boshlash va ikkala bepul urinish tugmasi tekshirildi.
- Unity WebGL eksporti, SDK ko‘prigi, 6 ta paketlash sinovi, Basic Launch lokal fayllari, lokal va Wi-Fi nusxalari, 50 ta bosqich havolasi hamda FPS variantlari tekshiruvdan o‘tdi. Haqiqiy qurilmalar va CrazyGames Preview sinovi hali ochiq.

## 2.15.7 · Tashilayotgan piksel o‘lchami

**2026-yil 13-dekabr.** [BurrowGame](../Unity3D/Assets/Burrow/BurrowGame.cs) har bir bosqichda joyidagi dona va yuk uchun bir xil en va qalinlikni tanlaydi. [BurrowAnts](../Unity3D/Assets/Burrow/BurrowAnts.cs) chumoli o‘lchamini yukdan alohida boshqaradi. Piksel ko‘tarilganda kengaymaydi, burilishda mozaikaga parallel qoladi va uyaga tushayotganda chumoli bilan kichrayadi. Ikki qo‘shimcha hoshiya olib tashlandi.

- 17-bosqichda bir xil saqlovni 2.15.6 va 2.15.7 da tiklab, 1600 × 900 kadrlar solishtirildi. O‘ngdagi firuza rangli yukning o‘rtasi 32 pikseldan 14 pikselga tushdi. Shu mozaikada har bir katak taxminan 14,5 piksel. Har ikki kadrda 13/1672, quti sonlari bir xil.
- Mobil ekranda 17- va 50-bosqichlar, planshetda 6-bosqichning kamaytirilgan animatsiyasi tekshirildi. [Taqqoslash hisoboti](../design-qa.md) mahalliy kadrlarga havolalarni o‘z ichiga oladi.
- Unity eksporti, 6 ta paketlash testi, Basic Launch fayllari, SDK ko‘prigi, lokal va Wi-Fi arxiv tekshiruvi o‘tdi. Barcha 50 ta sinov havolasi va FPS variantlarining boshlang‘ich holati tekshirildi. Brauzer o‘lchamlari simulyatsiya qilingan. Haqiqiy telefonlar va CrazyGames Preview sinovi hali ochiq.

## 2.15.6 · Mobil mozaikadagi vertikal chiziqlar

**2026-yil 13-dekabr.** [BurrowGame](../Unity3D/Assets/Burrow/BurrowGame.cs) mobil qurilmalarda va zich WebGL mozaikalarida joyida turgan donalarni katakning to‘liq enida va bo‘yida chizadi. Avval donalar orasida katak enining 3,7 foiziga teng tirqish qolgan. Ayrim ustunlarda undan maydonning och rangli foni ko‘ringan. Bo‘rtma chetlar, ko‘tarilgan dona modeli va ekran aniqligi saqlandi.

### 6-bosqich, Panda, 0/784

Ichki brauzerdagi mobil sinovda bir xil boshlang‘ich holat ishlatildi. Kadrdagi mozaikaning ichki qismi bo‘ylab piksel rangi maydon foniga mos keladigan ustunlar sanaldi. X bo‘yicha kadrning 17,4–82,6 foizi, Y bo‘yicha 13,5–46 foizi tekshirildi. Rang farqi har bir RGB kanalida 6 dan oshmagan va ustun balandligining 93 foizidan ko‘pini egallagan chiziqlar hisobga olindi.

| Brauzer o‘lchami | WebGL kadri | 2.15.5 | 2.15.6 |
|---|---|---:|---:|
| 393 × 695 | 443 × 782 | 11 | 0 |
| 391 × 695 | 440 × 782 | 8 | 0 |

- 2.15.1 da ham 443 × 782 kadrda 11 ta chiziq kuzatildi. Bir xil ko‘rinishda eng ko‘p chizish buyruqlari soni 103 ta, uchburchaklar soni 16 863 ta bo‘lib qoldi. O‘lchovlar vaqtinchalik lokal sinov sahifasida olindi.
- 6-bosqichda beshta quti bilan yurish va dona tashish, 768 × 1024 planshet ko‘rinishi, 50-bosqichda 390 × 740 mobil va 907 × 510 kompyuter ko‘rinishlari tekshirildi.
- Unity WebGL eksporti, 6 ta paketlash sinovi, SDK ko‘prigi va Basic Launch lokal fayllari tekshiruvdan o‘tdi. Lokal va Wi-Fi orqali olingan yettita fayl ZIP tarkibiga mos. Haqiqiy qurilmalarda 2.15.6 va CrazyGames Preview sinovlari hali o‘tkazilmadi.

## 2.15.5 · Qutilar burchagidagi belgilar

**2026-yil 12-dekabr.** [BurrowHud](../Unity3D/Assets/Burrow/BurrowHud.cs) band slotlarda dumaloq pauza va uchburchak belgilarini chizmaydi. Kutayotgan qutining sariq hoshiyasi, ishlayotgan qutining moviy hoshiyasi va qolgan yuk soni saqlandi. Chumolilar tezligi va o‘yin qoidalari o‘zgarmadi.

- Ichki brauzerda 907 × 510 o‘lchamda 2.15.4 va 2.15.5 versiyalari bir xil 11-bosqich saqlovida solishtirildi. Beshta asosiy va ikkita qo‘shimcha joy band bo‘lganda eski belgilar ko‘rinmadi. Asosiy pauza va davom ettirish tugmalari ishladi.
- 390 × 740 telefon ko‘rinishida 3-bosqichdagi beshta quti, 768 × 1024 planshet ko‘rinishida 11-bosqichdagi qutilar va 25% hamda 50% da ochiladigan joylarning qulf belgilari tekshirildi.
- WebGL eksporti, 6 ta paketlash sinovi, SDK ko‘prigi va brauzer sozlamalari tekshirildi. Windows xavfsizlik jurnaliga ruxsat yetishmagani sababli Playwright to‘plami ishga tushmadi. Haqiqiy mobil qurilmalardagi sinov va CrazyGames Preview hali ochiq.

## 2.15.4 · Bepul avtomatik 2× faqat oxirgi qutidan keyin

**2026-yil 12-dekabr.** [BurrowGame](../Unity3D/Assets/Burrow/BurrowGame.cs) endi ish joylari to‘lganda tezlikni o‘zgartirmaydi. 1,5 soniyalik taymer va unga tegishli “Free speed-up” yozuvi olib tashlandi. Navbatda quti qolmaganida o‘yin avtomatik 2× ga o‘tadi. Zaryad sarflanmaydi. Qo‘lda yoqilgan 2× ustiga yana tezlik qo‘shilmaydi. Harakat va oyoq animatsiyasi bir xil tezlikdan foydalanadi.

### Chrome’da o‘lchangan tezlik

Alohida lokal Basic Launch SDK sinovida bir chumolining saqlovlardagi yurish vaqti haqiqiy vaqtga solishtirildi. v3 saqlovlaridagi 1,05 koeffitsiyent hisobga olindi. 2.15.3 da 3-bosqichdagi beshta joy band bo‘lib, navbatda 29 ta quti qolganida “Free speed-up” yozuvi qayta kuzatildi. Quyidagi o‘lchovlar 2.15.4 ga tegishli.

| Holat | O‘lchov vaqti | Tezlik | Qolgan zaryad |
|---|---:|---:|---:|
| 3-bosqich, 5 ta joy band | 4,39 s | 0,997× | 1 |
| 3-bosqich, mobil rejim va kamroq animatsiya, 5 ta joy band | 4,39 s | 0,998× | 1 |
| 4-bosqich, 5 ta joy band | 4,38 s | 0,998× | 1 |
| 4-bosqich, 5 ta joy band, qo‘lda 2× | 4,39 s | 1,991× | 0 |
| 6-bosqich, oxirgi quti | 3,03 s | 2,001× | 1 |
| 6-bosqich, qo‘lda 2× va oxirgi quti | 3,03 s | 2,000× | 0 |
| 6-bosqich, oxirgi qutidan keyin saqlovdan tiklandi | 2,75 s | 2,002× | 1 |

### Tekshiruvlar

- 50 bosqich, 45 ekran o‘lchami, 150 ta mukofot marrasi, 1× va 2× bilan 200 ta yurish ketma-ketligi hamda o‘yin o‘rtasida 40 ta tiklash tekshiruvi o‘tdi. [Pace.cs](../Tests/Pace.cs) navbat faqat oxirgi qutida bo‘shashini ham tekshiradi.
- Paketlashning 6 ta sinovi, SDK ko‘prigi, brauzer sozlamalari, kompyuter va Wi-Fi serveridagi 7 ta fayl tekshirildi.
- [Brauzer sinoviga](../Tests/Web/check-rules.cjs) joylar to‘lganida haqiqiy tezlikni o‘lchash qo‘shildi. Windows xavfsizlik jurnaliga ruxsat yetishmagani sababli Playwright to‘plami ishga tushmadi. Mobil rejim kompyuterdagi Chrome’da tekshirildi. Haqiqiy telefonlar va CrazyGames Preview alohida tekshiruvni talab qiladi.

## 2.15.3 · O‘rgatuvchi yozuvlar 3-bosqich tugaganda to‘xtaydi

**2026-yil 12-dekabr.** [BurrowHints](../Unity3D/Assets/Burrow/BurrowHints.cs) uchinchi otkritka olinganini v3 albomidan tekshiradi. Birinchi uch bosqichda maslahatlar avvalgidek chiqadi. Uchinchi rasm bitgach, avtomatik yozuvlar va qutilarning oldindan ajratib ko‘rsatilishi barcha o‘lchamlarda o‘chadi. Eski bosqichni qayta o‘ynash yoki saqlovni qayta ochish bu qoidani o‘zgartirmaydi. Yangi saqlov alohida o‘yin hisoblanadi.

- Tezlashuv, mukofotlar, xatolar va foydalanuvchi so‘ragan yordam saqlandi. Bo‘sh joy qolmaganida bepul qo‘shimcha joy haqidagi izoh yordam yoki quti bosilganda chiqadi. Bepul maslahatni so‘rash yulduz va yordam soniga ta’sir qilmaydi.
- Ichki brauzerda alohida lokal SDK saqlovlari ishlatildi. 390 × 740 telefon ko‘rinishida 3-bosqichdagi boshlang‘ich yozuv va oxirgi joy eslatmasi ko‘rindi. Uchinchi otkritkali saqlovda ikkisi ham yo‘qoldi. To‘rtta joy band holatda sahifa qayta yuklanganda ham yozuv chiqmadi.
- 768 × 1024 planshet ko‘rinishida birinchi rasmni qayta ochishda avtomatik belgi chiqmadi. Yordam bosilganda qora quti va mos donalar ajralib ko‘rindi.
- 907 × 510 kompyuter ko‘rinishida 3-bosqich 783 / 784 saqlovidan tugatildi. Uchinchi otkritka olindi. `Play again` bosilganda maslahat chiqmadi. `Hint` bosilganda yashil quti ajralib ko‘rindi, yordam soni 3 bo‘lib qoldi. 4-bosqichda to‘rt va besh joy band bo‘lganda avtomatik yozuv chiqmadi.
- 50 bosqich, 45 ekran o‘lchami, 150 mukofot marrasi va paketlashga doir 6 ta sinov o‘tdi. WebGL ko‘prigi, lokal topshirish fayllari, kompyuter va mahalliy tarmoq serverlaridagi barcha 7 ta fayl tekshirildi.
- [lesson-cutoff](../Tests/Web/check-rules.cjs) sinovi qo‘shildi. Windows xavfsizlik jurnalini o‘qish huquqi yetishmagani sababli Playwright to‘plami ishga tushmadi. Haqiqiy mobil qurilmalar va CrazyGames Preview’da qayta sinash qolgan.

## 2.15.2 · Kompyuter brauzeridagi kadr tezligi

**2026-yil 12-dekabr.** Kompyuterda har bir chumolining 31 qismi alohida chizilgan. Soyalar va katta mozaikalardagi minglab donalarni chizish grafik yukni yanada oshirgan. Birinchi o‘yin ochilganda shaderlar ham shu payt tayyorlangan.

- WebGL kompyuterda ham [umumiy model](../Unity3D/Assets/Burrow/MobileAnt.cs) ishlatadi. [Shader](../Unity3D/Assets/Burrow/Resources/MobileAnt.shader) oyoqlarni va ularga mos soyani harakatlantiradi. Mos kelmaydigan qurilmalar asl modelga qaytadi.
- [BurrowGame](../Unity3D/Assets/Burrow/BurrowGame.cs) yuklash paytida yashirin 64 × 64 tasvirga sahnani bir marta chizadi. O‘yin ochilganda maydon qaytadan ikki marta qurilmaydi.
- [BeadBatch](../Unity3D/Assets/Burrow/BeadBatch.cs) zich mozaikalarda dona geometriyasini soddalashtiradi va indekslar buferining o‘zgargan qismini yangilaydi. Katta ekranlarda qo‘shimcha piksellar soni cheklangan.

### Google Chrome’da bir xil sahnalar

Har bir versiya va bosqich bir martadan shu kompyuterda tekshirildi. Oyna 1536 × 776, piksel koeffitsiyenti 1,25 va WebGL tasviri 1920 × 970 edi. Mahalliy Basic Launch SDK maketi, bir xil v3 saqlovi va dastlabki besh quti ishlatildi. Faol o‘yinda 5,4 soniya davomida `requestAnimationFrame` oralig‘i o‘lchandi. Bu sinovda WebGL buyruqlarini sanash o‘chirilgan edi.

| Bosqich | Versiya | O‘rtacha FPS | Kadr oralig‘i p95 | 17 ms dan uzun oraliqlar | Yetkazilgan dona |
|---|---|---:|---:|---:|---:|
| 1 | 2.15.1 | 84,7 | 14,0 ms | 11 / 457 | 20 |
| 1 | 2.15.2 | 143,4 | 7,0 ms | 1 / 774 | 20 |
| 50 | 2.15.1 | 66,2 | 20,9 ms | 113 / 358 | 63 |
| 50 | 2.15.2 | 143,8 | 7,0 ms | 0 / 776 | 63 |

50-bosqich ochilayotganda asosiy oqimdagi eng uzun kadr funksiyasi 100,7 ms dan 25,1 ms gacha qisqardi. Natijalar shu kompyuter va sinov davomiyligiga tegishli.

Alohida sinovda 50-bosqichda 22 ta tashish jarayoni va 5 ta band joy qayd etildi. Chrome’da bir kadrga to‘g‘ri kelgan eng ko‘p chizish buyrug‘i 2 198 tadan 356 taga, uchburchaklar soni 2 505 021 tadan 201 741 taga tushdi. [Yangi tekshiruv](../Tests/Web/check-rendering.cjs) chegaralari 600 ta buyruq va 650 000 ta uchburchak. O‘lchovlarga qo‘llangan tekshiruv 2.15.1 da chegaradan oshishni aniqladi va 2.15.2 da muvaffaqiyatli o‘tdi.

### Qamrov va qolgan sinovlar

- O‘yin qoidalari bo‘yicha 50 bosqich, 16 rang, 45 o‘lcham va 150 marraga oid tekshiruvlar o‘tdi. WebGL shabloni, brauzer sozlamalari va arxiv tekshirildi.
- Alohida sinov saqlovida 50-bosqich 3 476 / 3 477 donadan tiklandi. Oxirgi dona yetkazilganda uch yulduz va 50 / 50 yakun ekrani chiqdi.
- Windows xavfsizlik jurnalini o‘qish huquqi yetishmagani uchun Chrome va Edge’dagi 68 ta avtomatik ssenariy to‘liq bajarilmadi. Android va iPhone’da qayta sinov, boshqa odamning to‘liq o‘yini va CrazyGames Preview tekshiruvi hali ochiq.

## 2.15.1 · Mobil menyu va o‘yin tezligi

**2026-yil 12-dekabr.** Android va iPhone’da 2.15.0 yuklangach, menyu sekin javob bergan va o‘yin harakatlari uzilib turgan. 2.15.1 lokal WebGL va Wi-Fi sinovi uchun yig‘ildi. Qurilmalardagi qayta sinov va CrazyGames Preview tekshiruvi hali ochiq. [Portal uchun materiallar](../Submission/Listing.md)

### O‘zgarishlar

- Bosh menyuda 3D kamera avval ham o‘chiq edi. Mobil ekranda ortiqcha fon qatlami, yozuv konturlarining takroriy chizilishi va modal oyna orqasidagi bir xil tasvirning to‘qqiz nusxasi qisqartirildi. Tinch menyu va pauzada har to‘rtinchi kadr chiziladi. Kirish signallari har yangilanishda tekshiriladi. Bosish yoki ekran o‘lchami o‘zgarishi to‘liq chizish tezligini qaytaradi.
- Telefonlar uchun piksel koeffitsiyenti ko‘pi bilan 1,125. Katta sensorli ekranlarda koeffitsiyent yuklash paytidagi maydonga moslanadi. Kompyuterda avvalgi 1,5 chegarasi saqlangan.
- Mobil chumolining 31 ta alohida qismi o‘rniga [bitta umumiy model](../Unity3D/Assets/Burrow/MobileAnt.cs) va [oyoq harakati uchun shader](../Unity3D/Assets/Burrow/Resources/MobileAnt.shader) ishlaydi. Yangi shader qo‘llanmasa, asl model ochiladi. Yuk ko‘tarish, tashish, o‘yin tezligi, 50 ta mozaika va v3 saqlov qoidalari saqlandi.
- Mobil sahnada harakatlanmaydigan dona qopqog‘i va old yuziga 12 ta uchburchak yetadi. Chumoli ko‘taradigan dona barcha tomonlari bilan chiziladi. Dinamik soyalar o‘chirildi, ikkinchi yorug‘lik manbai hisoblari uchlarga ko‘chirildi. Quti joylari faqat vizual holati o‘zgarganda yangilanadi.

### Brauzerda grafik yukni taqqoslash

Kompyuterning ichki brauzerida 390 × 844 o‘lcham, qurilma piksel koeffitsiyenti 3, Android brauzeri belgisi, 5 ta teginish nuqtasi va lokal Basic Launch SDK maketi ishlatildi. Bir xil v3 saqlovidan [player.cjs](../Tests/Web/player.cjs) orqali tartib bo‘yicha dastlabki besh quti yuborildi. Beshinchi bosishdan keyin 0,75 soniya kutilib, 5 soniya davomida WebGL2 chizish chaqiriqlari hisoblandi. Jadvalda chizilgan bir kadr uchun o‘rtacha qiymat keltirilgan. Barcha beshta joy band bo‘lgan, SDK ishga tushish va pauza hodisalarini qayd etgan. Fon oynasida kadrlar oralig‘i bir soniyagacha cheklangan o‘lchovlar chiqarib tashlandi.

| Holat | 2.15.0 chizish buyruqlari | 2.15.1 chizish buyruqlari | Uchburchaklar soni, avval → keyin |
| --- | ---: | ---: | ---: |
| Bosh menyu, 1-bosqich | 45 | 24 | 557 → 203 |
| 1-bosqich, quti yuborishdan oldin | 170 | 96 | 171 911 → 11 449 |
| 1-bosqich, tashish paytida | 1 269 | 159 | 711 043 → 31 613 |
| 1-bosqich, pauza | 231 | 55 | 1 019 → 379 |
| 50-bosqich, quti yuborishdan oldin | 224 | 124 | 1 610 189 → 49 195 |
| 50-bosqich, tashish paytida | 1 746 | 206 | 2 318 425 → 76 416 |
| 50-bosqich, pauza | 309 | 65 | 1 179 → 403 |

Ushbu oynada chizish yuzasi 586 × 1 266 dan 439 × 950 ga tushdi. Birinchi bosqichda faol kadr uchun taxminan 87,5%, oxirgisida 88,2% kamroq chizish buyrug‘i ishlatildi. O‘lchovlar grafik yuk kamayganini ko‘rsatadi. Haqiqiy telefon FPS ko‘rsatkichlari alohida tekshiriladi.

### Yakuniy tekshiruvlar

- Mobil profilda qisqa bosish, sozlamalar, o‘zbek tiliga o‘tish, albom, orqaga qaytish, 1- va 50-bosqichdagi besh quti, tanaffus va davom ettirish tekshirildi. 50-bosqichda 390 × 844 dan 844 × 390 ga o‘tilgach hisob 57/3477 dan 61/3477 ga oshdi. Kompyuter profilida asl model va soyalar ko‘rindi. Ushbu sinovlarda konsol xatosi kuzatilmadi.
- iPhone brauzeri belgisi bilan kompyuterda 2× yoqildi va 16 chumoli yo‘ldaligida sahifa yangilandi. 6/322 holati, uchta quti, 16 ta yo‘l va sarflangan zaryad tiklandi. 2× faol qoldi, hisob 18/322 gacha oshdi.
- `Tools/test_rules.ps1` orqali 50 bosqich, 16 rang, 45 ekran o‘lchami va 150 bonus chegarasi tekshirildi. `-Pace` sinovida 200/200 yurish va raund o‘rtasidan tiklangan 40/40 yurish yakunlandi.
- `Tests/Web/check-reward-bridge.cjs --build` shablon, SDK, telefon, planshet va sensorli noutbuk profillarini tekshirdi. `check-browser-config.cjs` va oldingi qutilar tartibi tekshiruvi o‘tdi. 68 ta Chrome/Edge ssenariysi ro‘yxati tekshirildi. Windows Security jurnalini o‘qish huquqi bo‘lmagani uchun [himoyalangan brauzer sinovlari](../Tests/Web/Windows-Playwright.md) bu versiyada to‘liq bajarilmadi.
- `Tests/test_package_pixelhunt.py -v` orqali 6/6 sinov o‘tdi. `Tools/package_pixelhunt.py --check --url` ZIP va ikkala mahalliy HTTP manzilidagi 7 faylni solishtirdi. Boshlang‘ich yuk hajmi 8 323 840 bayt. `Tools/check_submission.py` uchta muqova, ikkita 18 soniyalik video va lokal paketni tekshirdi. Videolar 2.15.0 da yozilgan.
- Qayta sinovda Android Chrome va iPhone Safari’da menyu va sozlamalarni ochish, beshta qutini yuborish, 2× ni yoqish, pauzadan qaytish, telefonni burish va sahifani yangilab saqlovdan davom ettirish kerak. Tinch menyu va faol o‘yindagi kadr tezligi alohida baholanadi.

## 2.15.0 · CrazyGames Basic Launch

**2026-yil 12-dekabr.** Lokal paket [Developer Portal Preview](https://docs.crazygames.com/requirements/intro/#quality-assurance-tool) sinoviga tayyor. Platformaga hech narsa yuborilmadi. [Tavsif, 3 ta muqova, 2 ta video va portal tekshiruvi](../Submission/Listing.md)

### O‘zgarishlar

- 50 ta rasm va v3 saqlovi saqlandi. Platformada [Basic Launch](https://docs.crazygames.com/requirements/ads/) uchun `fullLaunch = false`. URL parametri bilan reklama yoqib bo‘lmaydi. Lokal Full Launch sinov rejimida birinchi rasm yig‘ilguncha taklif yo‘q. Taklif yopilgach, rad etilgach yoki xatodan so‘ng 60 soniya tanaffus bor. Kutish tugashi ochiq oynadagi «Orqaga» tugmasini reklama tugmasiga aylantirmaydi.
- 25%, 50% va 75% da sarflangan Yordamdan bittasi, 25% da sarflangan 2× zaryadi qaytadi. 11-darajadan boshlab 25% va 50% da qo‘shimcha joylarni bepul ochish mumkin. Asosiy joylar to‘lsa ham, ochish mumkin bo‘lgan bepul joy borligida mag‘lubiyat yozilmaydi. Oldin jarima olingan saqlovga ikkinchi jarima qo‘shilmaydi.
- Barcha joylar band, navbatda quti va yo‘lda ish bo‘lsa, 1,5 soniyadan keyin chumolilar tezlashadi. Uch soniyada tezlik 4× ga yetadi. Kamroq animatsiya rejimida 2× dan oshmaydi. Yangi quti qo‘yilganda kutish vaqti qaytadan hisoblanadi. Energiya, reklama, saqlov va menyu vaqtini bu tezlashuv o‘zgartirmaydi.
- SDK skripti portalda 10 soniyagacha kutiladi. Yuklash xatosidan so‘ng bir marta qayta so‘raladi. SDK ishga tushishiga alohida 15 soniya beriladi. Platforma tili qo‘llanmasa, saqlangan tanlovi yo‘q o‘yinchi inglizcha o‘ynaydi. Saqlov o‘qilmay qolsa, bo‘sh o‘yin bilan ustidan yozilmaydi. SDK’ga albomning saqlangan foizi yuboriladi.

### Lokal sinovlar

| Tekshiruv | Natija |
| --- | --- |
| Unity WebGL | Yakuniy eksport muvaffaqiyatli tugadi. HTML va ZIP versiyasi 2.15.0. |
| `Tools/test_rules.ps1` | 50 bosqich, 16 rang, 45 ekran o‘lchami, ikkala albom tartibi va 150 bonus chegarasi o‘tdi. |
| `Tools/test_rules.ps1 -Pace` | Beshta asosiy joy bilan 200/200 yurish yo‘li va raund o‘rtasidan tiklashda 40/40 o‘tdi. Tezlashuv 30, 60, 144 va 165 Hz da tekshirildi. |
| `Tests/Web/check-reward-bridge.cjs --build` | Shablon va eksport mos. Birinchi reklama so‘rovi, SDK sekin yuklanishi va qayta urinish, til, ovoz, boshqaruvlar, saqlovdagi ziddiyatlar va hisob almashishi SDK maketida tekshirildi. |
| `Tests/test_package_pixelhunt.py -v` | 6/6 o‘tdi. Arxivdagi takroriy nomlar, noto‘g‘ri yo‘llar, yetishmagan yoki almashtirilgan fayllar va HTTP orqali ichki papkadan yuklash sinovlari bor. |
| `Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` | ZIP, manifest, eksport va HTTP orqali kelgan baytlar mos. Ildizda `index.html`, ikkala shrift litsenziyasi arxivda. |
| `Tools/check_submission.py --url http://127.0.0.1:8523/` | Uchta PNG va ikkita MP4 to‘liq dekodlandi. [O‘lcham va davomiylik](https://docs.crazygames.com/requirements/game-covers/) mos. Har bir video 18,00 soniya, 540 kadr va ovozsiz. |
| `check-browser-config.cjs` va `check-launch-lock.cjs` | Chrome va Edge parametrlari, ishga tushirish himoyasi va uchta qulf sinovi o‘tdi. |

ZIP ichidagi 7 ta fayl jami 8 320 151 bayt. Lokal boshlang‘ich resurslar 8 311 374 bayt. Bu [mobil bosh sahifa uchun 20 MB chegarasi](https://docs.crazygames.com/requirements/technical/) ichida. Portalda birinchi `gameplayStart` gacha uzatiladigan jami hajm alohida o‘lchanadi.

### O‘yin sur’ati

60 Hz simulyatsiyasida 1× tanlangan. Sinov tayyor yechimdagi navbatdagi qutini har 0,2 soniyada joylashga urinadi. «Avval» ustunida band joylar uchun bepul tezlashuv o‘chirilgan. Bu raqamlar o‘yinchilarning haqiqiy seanslari yoki platforma bahosini ifodalamaydi.

| Bosqich | Avval | 2.15.0 | Ikki yurish orasidagi eng uzun tanaffus |
| --- | ---: | ---: | ---: |
| 1 · Juicy Watermelon | 141,4 s | 69,5 s | 26,4 → 8,4 s |
| 11 · Lantern Hedgehog | 606,1 s | 226,5 s | 55,6 → 15,8 s |
| 50 · Golden Tree Castle | 2 000,8 s | 751,8 s | 101,8 → 27,4 s |

### Yakuniy WebGL eksportida brauzer sinovi

- Rasmiy SDK lokal rejimda saqlangan 27/322 holatini ochdi. Jurnalda yuklash boshlanishi va tugashi, albom foizi, `gameplayStart` hamda pauzada `gameplayStop` qayd etildi. Rasmiy SDK va Basic Launch maketi bilan bevosita ochilgan sahifalarda konsol xatosi kuzatilmadi.
- 390×844 dan 844×390 ga aylantirildi. Keyin 320×568 da sahifa yangilandi. Yo‘ldagi chumolilar qaytdi, hisob 22/322 dan 34/322 ga ko‘tarildi. O‘zbekcha sozlamalar, musiqani o‘chirish va qayta yoqish tugmalari tekshirildi.
- Quyidagi tekshiruvlar ajratilgan SDK maketi, haqiqiy WebGL va sinov uchun tayyorlangan v3 saqlovlari bilan bajarildi. Birinchi yurishdan avval 2× ikki marta bosilganda zaryad bir marta sarflandi va tezlik faolligi haqida xabar chiqdi. Birinchi otkritkadan 2-bosqichga reklamasiz o‘tildi.
- 3-bosqichda beshta noto‘g‘ri tanlovdan keyin oxirgi energiya sarflandi. Bepul qayta urinish 1/5 energiya bilan bo‘sh joylarni tikladi va o‘yin davom etdi.
- 11-bosqich 305/1224 holatidan 25% chegarasini kesib o‘tdi. Yordam va 2× bittadan tiklandi. `Q` va `F` ishlatilgach, qayta ochilganda birinchi joy ochiq, 2× faol, tezlik zaxirasi 0 va Yordam 1 bo‘lib qoldi.
- 11-bosqichda 612/1224 piksel yetkazilgan, barcha beshta joy band va chumolilar to‘xtagan holatda energiya 5/5 qoldi. «+1» ko‘rsatmasi chiqdi, ikkala qo‘shimcha joy ham reklamasiz ochildi.
- 40 ta otkritkali eski albomdan 41-bosqich ochildi. 50-bosqich 3476/3477 holatidan tugatildi. Ekranda 50/50 va 150/150 ko‘rindi. SDK maketi albom foizining 98 dan 100 ga o‘tishini qayd etdi.

### Tekshirilmagan qismlar

Windows Security jurnalini o‘qish huquqi yo‘q. [Himoyalangan Chrome sinovlari](../Tests/Web/Windows-Playwright.md) uchun 68 ta ssenariy ro‘yxatdan o‘tdi, lekin to‘liq to‘plam bajarilmadi. Joriy muhitda Android SDK va `adb` topilmadi. Android WebView hamda haqiqiy telefonda 2.15.0 sinovdan o‘tmadi.

Portal uchun **HTML5** turini tanlash va **Progress Save** bo‘limida [Data Module](https://docs.crazygames.com/sdk/data/) ni yoqish kerak. Preview’da mehmon, hisobga kirish, ikkinchi qurilmada tiklash, platforma ovozi va signallari tasdiqlanishi kerak. Nashr huquqlarini egasi tasdiqlaydi. Full Launch saralashi va jonli reklamalar bu sinovga kirmaydi.

## PixelHunt 2.14.0 QA & Build Manifest

- `productVersion: "2.14.0"`
- `AndroidBundleVersionCode: 43`
- **Build Target** — Unity 6000.3.10f1 WebGL, `MosaicBurrow.Editor.BurrowBuild.Web`
- **Archive** — `Builds/PixelHunt-Web.zip` (`8205330` bayt)
- **Archive SHA-256** — `d7c7385d8f6a716e90c30243a7d86c6b995c719b1a92f9615a3df4a283457844`
- **Manifest** — `Builds/PixelHunt-manifest.json`, 200 ta Unity manba fayli va 7 ta WebGL fayli

## 2.14.0 o‘zgarishlari va sinov natijalari

Beshinchi sahifaga o‘nta yangi otkritka qo‘shildi. 1–40-darajalarning rasmlari, qutilari va yurish tartiblari `68acec3` dagi nusxaga mos. Generator alohida papkada qayta ishga tushirilganda ham uchala C# fayli baytma-bayt bir xil chiqdi.

| Daraja | Rasm | Piksel | Quti | Beshinchi joyda yo‘lni to‘sadigan qutilar |
|---:|---|---:|---:|---:|
| 41 | Xonqizi va kuzgi barg | 2968 | 127 | 35 |
| 42 | Qorli deraza yonida kakao | 3021 | 128 | 36 |
| 43 | Daryo bo‘yidagi qunduz | 3078 | 129 | 37 |
| 44 | Eski xaritadagi kompas | 3132 | 131 | 38 |
| 45 | Chiroqli kutubxona | 3190 | 134 | 39 |
| 46 | Kulol ustaxonasi | 3245 | 136 | 40 |
| 47 | Cho‘kkan yelkanli kema | 3304 | 137 | 41 |
| 48 | Qo‘g‘irchoq teatri | 3360 | 139 | 42 |
| 49 | Oy nuridagi issiqxona | 3420 | 141 | 43 |
| 50 | Oltin daraxtli qal’a | 3477 | 147 | 44 |

Sinov dasturi yutuqqa olib boradigan ketma-ketlikda to‘rtta joy band bo‘lgan har bir qadamni tekshiradi. Oxirgi joyga boshqa ustunlarning yuqoridagi qutilarini bittadan qo‘yib ko‘radi. Barcha chumolilar ishini tugatgach ham bo‘sh joy qolmasa va rasm tugamasa, shu quti bir marta sanaladi. 40-darajada bunday qutilar 34 ta edi. Bu ko‘rsatkich o‘yinchilarning yutqazish foizini o‘lchamaydi.

- `Tools/test_rules.ps1` barcha 50 ta rasmni, 45 ta ekran o‘lchamini, ikkala albom tartibini va yulduz hisobini tekshirdi. 41–50-darajalarda beshta asosiy joy yetdi, ikkala reklama joyi yopiq qoldi. Har bir yangi rasmda sinovdan o‘tgan uchta sodda tanlash usulining hech biri oxirigacha yetmadi. Dastlabki ikki yurishning 250 ta variantidan 11 tasida hali piksel yetkazilmagan edi.
- `Tools/test_rules.ps1 -Pace` orqali 1× va 2× tezlikda, navbatdagi qutini darhol yoki avvalgi ishlar tugagach tanlab, 200/200 yo‘l yakunlandi. 11–50-darajalarni o‘rtadan tiklash sinovi ham 40/40 o‘tdi.
- `pixelhunt.progress.v3` saqlovida `stars` 1–26-darajalar uchun 52 bitni, `starsHigh` 27–50-darajalar uchun 48 bitni ishlatadi. Ikkala son ham JavaScript’da aniq ifodalanadi. Avvalgi 40 ta otkritkaning 120 ta yulduzi saqlanadi. To‘liq albomda eng yuqori natija 150 ta yulduz.
- `python Tests/test_package_pixelhunt.py -v` sinovlari 6/6 o‘tdi. `node Tests/Web/check-reward-bridge.cjs --build` eksportni shablon bilan solishtirdi va SDK maketida saqlov, reklama, til, ovoz hamda klaviatura boshqaruvini tekshirdi.
- `python Tools/package_pixelhunt.py --check --url http://127.0.0.1:8523/` arxiv, manifest va lokal serverdagi WebGL fayllari mosligini tasdiqladi.

### WebGL’da o‘yin va saqlov

Lokal eksport 1280×720 ekranda yangi o‘yinchi uchun birinchi darsni ochdi. Bosh menyu va dars ochilganda konsolda xato chiqmadi. Quyidagi tekshiruvlar alohida brauzer seansida, mahalliy SDK maketi va tayyor v3 saqlovlari bilan bajarildi.

- 390×740 ekranda 40 ta otkritka va 120 yulduzli albom 41-darajani ochdi. Albomning 5/5 sahifasida 41-rasm ochiq, 42–50 yopiq edi. 41-darajada birinchi quti yuborildi va 2× yoqildi. Sahifa yangilanganda 18 ta yetkazilgan piksel, yo‘ldagi 6 ta chumoli va 2× saqlandi. Davom ettirilganda hisob oshdi.
- 38-darajani qayta o‘ynayotgan eski saqlov 2 804/2 805 piksel, 1 ta Yordam, 2× va o‘ngdagi qo‘shimcha joyni saqladi. 41-daraja ham ochildi.
- 50-darajada 3 476/3 477 holatidan so‘nggi quti tanlandi. Reklama so‘rovisiz uch yulduz olindi, yakun ekranida 50/50 otkritka va 150/150 yulduz ko‘rindi. 907×510 ekranda qayta yuklangach beshinchi sahifada o‘nta rasm va ularning nomlari ko‘rindi. Oxirgi rasmni qayta o‘ynash 147 ta quti bilan boshlandi va rekord saqlandi.

Windows sinov dasturi Security jurnalini o‘qiy olmadi. Shu sabab Chrome’dagi barcha 68 ta ssenariy ishga tushirilmadi. Android WebView va CrazyGames Preview’da jonli sinov o‘tkazilmadi.

## 2.13.10 QA & Build Manifest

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

## WebGL File Hashes (`Builds/PixelHunt-manifest.json`, 2.15.11)

| File | SHA-256 |
|---|---|
| `Build/PixelHunt-Web.data.gz` | `6d68432c0b8afe6a5e7ba3397107258a2ad43d7cbfa5ce3ce51a240e8e344166` |
| `Build/PixelHunt-Web.framework.js.gz` | `e4d720512d230a68c12ab1755c91827f1ed33c8990ec1650aeb23f9ba8783197` |
| `Build/PixelHunt-Web.loader.js` | `710432ce48372d143a4bb8abf36e187c5bed3b71bc318c069ddf7b2615f664e7` |
| `Build/PixelHunt-Web.wasm.gz` | `969d98cf6d5e61589d3d2b69038e65116b10624f606a3942b020cf71859baa69` |
| `Licenses/LilitaOne-OFL.txt` | `255d5debbb80eb2ea762644311f266a279e8778f00156655a516e2b7781a63e1` |
| `Licenses/Nunito-OFL.txt` | `580df76c95a1ec5ab878ceb25bb3d85c6a076804e9c970c8c6972aea775fdf65` |
| `index.html` | `78a23fb5c789c1a3643db0e7a4673a9710e35e7bf4ce414dfe8debbbfc86c7a9` |
