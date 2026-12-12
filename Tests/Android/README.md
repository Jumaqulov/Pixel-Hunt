# PixelHunt WebGL’ni Android WebView’da tekshirish

[Sinov ilovasi](Preview.java) faqat `http://127.0.0.1:8592/` manzilida ishlaydi. U Unity uchun Android eksportini talab qilmaydi. [WebView vositasi](../Web/check-android-webview.cjs) [umumiy regressiya ro‘yxati](../Web/check-regressions.cjs) dan foydalanadi. Windows brauzeri ochilmaydi. SDK va reklama javoblarini sinovlar taqlid qiladi.

## Muhit

Windows’da PowerShell 7, JDK 17 (`JAVA_HOME`), Android SDK (`ANDROID_HOME`), Android 36 platformasi, Build Tools 36.0.0 va `PATH` ichida `adb` kerak. Node.js 20 yoki yangirog‘i, Python, Pillow va NumPy ham kerak. Buyruqlarni repo ildizida bajaring.

1. Alohida, yangi Android emulyatorini yuklang. WebView’da WebGL 2 va apparat tezlatishi ishlashi kerak. `adb devices` orqali uning raqamini tekshiring. Quyidagi misoldagi `emulator-5582` o‘rniga o‘zingizning sinov emulyatoringiz raqamini kiriting.
2. Birinchi terminalda lokal serverni oching va sinov tugaguncha ochiq qoldiring.

```powershell
python Tools/preview_pixelhunt.py --port 8592
```

3. Ikkinchi terminalda bog‘liqliklarni tayyorlang. Birinchi marta sinov ilovasini o‘rnating. `-BuildOnly` rejimida APK faqat yig‘iladi va imzosi tekshiriladi.

```powershell
npm ci --prefix Tests/Web --ignore-scripts
$serial = 'emulator-5582'
pwsh -File Tests/Android/install-preview.ps1 -Serial $serial
node Tests/Web/check-android-webview.cjs $serial
```

O‘rnatish vositasi bir martalik kalitni imzolashdan keyin o‘chiradi. Avvaldan `test.pixelhunt.preview` o‘rnatilgan bo‘lsa, uni almashtirmaydi. Ilova ishlab turganda faqat oxirgi buyruqni qaytaring. Emulyator qayta yuklanganda 8592 portini qayta ulang va ilovani oching.

```powershell
adb -s $serial reverse --no-rebind tcp:8592 tcp:8592
adb -s $serial shell am start --user 0 -n test.pixelhunt.preview/.Preview
```

## Natijalar

Har bir ssenariy boshlanishida sinov ilovasining shu lokal manzilga tegishli `localStorage` va `sessionStorage` qiymatlari tozalanadi. Vaqtni boshqaruvchi `energy-regen-during-ad` ssenariysi oxirida bajariladi. Terminal natijalar papkasini chiqaradi. `result.jsonl` ichida har bir ssenariyning boshlanishi va natijasi, ichki papkalarda esa o‘yin kadrlari bo‘ladi. Unity kadrlari chizish buferi tozalanishidan oldin canvas’dan olinadi.

Ayrim sinovlarni alohida bajarish uchun `PIXELHUNT_TEST_CASES` qiymatiga vergul bilan ajratilgan nomlarni yozing. `PIXELHUNT_TEST_OUTPUT` uchun yangi papka tanlash mumkin.

```powershell
$env:PIXELHUNT_TEST_CASES = 'rules390,rules907,last-seat-no-ad,album-celebrations'
node Tests/Web/check-android-webview.cjs $serial
Remove-Item Env:PIXELHUNT_TEST_CASES
```

### Otkritka kadrlarini tahlil qilish

`sheen390` va `sheen907` sinovlarida 320 ms davom etadigan jilo tekshiriladi. Sinov vositasi `OffscreenCanvas` orqali vaqtinchalik kadrlarni saqlaydi. Animatsiyadan keyin u bir vaqt belgisi uchun birinchi chizilgan kadrni PNG ga aylantiradi. `win.json` dagi `ms` oxirgi piksel yetib kelgan paytdan, `replay.json` va `next.json` dagi `up` esa shu paytdan barmoq yoki sichqoncha tugmasi qo‘yib yuborilguncha o‘tgan millisoniyalarni bildiradi. [Kadr tekshiruvi](../Web/check-postcard-frames.py) aksning yo‘nalishi, matnlar, tugma vaqti va kamroq animatsiya rejimini tekshiradi.

Yakunida ushbu sinov uchun yaratilgan ulanishni `adb -s $serial reverse --remove tcp:8592` bilan yoping. Lokal serverni birinchi terminalda `Ctrl+C` bilan to‘xtating.
