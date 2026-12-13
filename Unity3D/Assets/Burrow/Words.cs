using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MosaicBurrow
{
    // Only the language code is persisted. Picture IDs, cards and saves never
    // depend on the translated captions. Resolve text when drawing the screen.
    internal static class Words
    {
        internal const string Uzbek="uz", English="en", Russian="ru";
        internal static string Language { get; private set; } = English;
        internal static bool SaveFailed { get; private set; }
        internal static string ArchiveNotice => Pick("Eski progress va albom alohida saqlandi.", "Your old progress and album are saved separately.", "Прежний прогресс и альбом сохранены отдельно.");
        internal static string NewCatalog => Pick("Yangi rasmlar 1-darajadan boshlanadi.", "The new collection starts at level 1.", "Новая коллекция начинается с уровня 1.");
        private const string Key="pixelhunt.language.v1";

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void PixelHunt_SetLanguage(string code);
        [DllImport("__Internal")] private static extern int PixelHunt_InitialLanguage();
#endif
        internal static void Load()
        {
            string code=ProgressStore.ReadValue(Key);
            if(code!=Uzbek && code!=English && code!=Russian)
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                int detected=PixelHunt_InitialLanguage();
                code=detected==1?Uzbek:detected==2?Russian:English;
#else
                code=Application.systemLanguage==SystemLanguage.Russian?Russian:English;
#endif
            }
            Apply(code);
            SaveFailed=false;
        }

        internal static void Select(string code)
        {
            Apply(code);
            SaveFailed=!ProgressStore.WriteValue(Key,code);
        }

        private static void Apply(string code)
        {
            Language=code;
#if UNITY_WEBGL && !UNITY_EDITOR
            PixelHunt_SetLanguage(code);
#endif
        }

        private static Font latin,cyrillic,body;
        internal static Font Multilingual => cyrillic ??= Resources.Load<Font>("Nunito-Black");
        internal static Font Display => Language==Russian ? Multilingual :
            (latin ??= Resources.Load<Font>("LilitaOne-Regular"));
        internal static void Body(GUIStyle style)
        {
            style.font=Language==Russian ? Multilingual :
                (body ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            style.fontStyle=Language==Russian ? FontStyle.Normal : FontStyle.Bold;
        }

        // IMGUI reads this content synchronously. Never return a shared measurement
        // object to a caller that could retain it across labels or GUI events.
        private static readonly GUIContent measurement = new GUIContent();

        internal static float WrappedHeight(GUIStyle style,string text,float width)
        {
            measurement.text=text;
            return style.CalcHeight(measurement,width);
        }

        // Keep a translated single-line label inside its original touch target.
        internal static float Fit(GUIStyle style,string text,int size,float width)
        {
            measurement.text=text;
            style.fontSize=size;
            float measured=style.CalcSize(measurement).x;
            while(measured>width && style.fontSize>10)
            {
                style.fontSize--;
                measured=style.CalcSize(measurement).x;
            }
            return measured;
        }

        private static string Pick(string uz,string en,string ru) =>
            Language==Uzbek?uz:Language==Russian?ru:en;

        internal static string PictureName(int index)
        {
            string name=LevelCatalog.All[index].Name;
            return name switch {
                "Juicy Watermelon"=>Pick("Shirin tarvuz",name,"Сочный арбуз"),
                "Sweet Strawberry"=>Pick("Yorqin qulupnay",name,"Сладкая клубника"),
                "Berry Kitty"=>Pick("Qulupnayli mushuk",name,"Ягодный котёнок"),
                "Happy Corgi"=>Pick("Quvnoq korgi",name,"Весёлый корги"),
                "Rainbow Husky"=>Pick("Kamalak xaski",name,"Радужный хаски"),
                "Bamboo Panda"=>Pick("Bambukli panda",name,"Панда с бамбуком"),
                "Sunny Duckling"=>Pick("Quyoshli o‘rdakcha",name,"Солнечный утёнок"),
                "Cozy Red Fox"=>Pick("Ziyrak tulkicha",name,"Рыжий лисёнок"),
                "Ice Cream Bunny"=>Pick("Muzqaymoqli quyon",name,"Зайка с мороженым"),
                "Tropical Parrot"=>Pick("Tropik to‘tiqush",name,"Тропический попугай"),
                "Lantern Hedgehog"=>Pick("Chiroqchi tipratikan",name,"Ёжик с фонарём"),
                "Lily Bridge"=>Pick("Nilufar ko‘prigi",name,"Мост у кувшинок"),
                "Mushroom Village"=>Pick("Qo‘ziqorin qishlog‘i",name,"Грибная деревня"),
                "Sunset Windmill"=>Pick("Shamol tegirmoni",name,"Мельница на закате"),
                "Seahorse Grotto"=>Pick("Suvosti g‘ori",name,"Грот морского конька"),
                "Crystal Mine"=>Pick("Billur koni",name,"Кристальная шахта"),
                "Cloudship"=>Pick("Bulut kemasi",name,"Корабль в облаках"),
                "Clock Garden"=>Pick("Soat bog‘i",name,"Часовой сад"),
                "Star Observatory"=>Pick("Yulduz rasadxonasi",name,"Звёздная обсерватория"),
                "Dragon Tower"=>Pick("Ajdar minorasi",name,"Башня дракона"),
                "Coral Turtle"=>Pick("Marjon toshbaqasi",name,"Коралловая черепаха"),
                "Autumn Express"=>Pick("Kuzgi poyezd",name,"Осенний экспресс"),
                "Aurora Lighthouse"=>Pick("Qutb mayog‘i",name,"Полярный маяк"),
                "Desert Caravan"=>Pick("Sahro karvoni",name,"Караван в пустыне"),
                "Emerald Peacock"=>Pick("Zumrad tovus",name,"Изумрудный павлин"),
                "Hanging Gardens"=>Pick("Osma bog‘lar",name,"Висячие сады"),
                "Star Whale"=>Pick("Yulduz kiti",name,"Звёздный кит"),
                "Lantern Bazaar"=>Pick("Chiroqlar bozori",name,"Базар фонарей"),
                "Lightning Bridge"=>Pick("Chaqmoq ko‘prigi",name,"Мост молний"),
                "Ember Phoenix"=>Pick("Olovli feniks",name,"Огненный феникс"),
                "Tulip Balloon"=>Pick("Lolazor uzra havo shari",name,"Воздушный шар над тюльпанами"),
                "Sunflower and Bee"=>Pick("Kungaboqar va asalari",name,"Подсолнух и пчела"),
                "Glacier Penguins"=>Pick("Muzlikdagi pingvinlar",name,"Пингвины на льдине"),
                "Blue-Tiled Courtyard"=>Pick("Moviy koshinli ayvon",name,"Лазурный дворик"),
                "Rainy Street"=>Pick("Yomg‘irli ko‘cha",name,"Дождливая улица"),
                "Waterfall Butterfly"=>Pick("Sharshara bo‘yidagi kapalak",name,"Бабочка у водопада"),
                "Moon Robot Workshop"=>Pick("Oydagi robot ustaxonasi",name,"Мастерская робота на Луне"),
                "Pearl Octopus"=>Pick("Marvaridli ahtapot",name,"Осьминог с жемчужиной"),
                "Hall of Mirrors"=>Pick("Ko‘zgular zali",name,"Зеркальный зал"),
                "Solar Eclipse"=>Pick("Quyosh tutilishi",name,"Солнечное затмение"),
                "Ladybug and Maple Leaf"=>Pick("Xonqizi va kuzgi barg",name,"Божья коровка на листе"),
                "Winter Cocoa"=>Pick("Qorli deraza yonida kakao",name,"Какао у зимнего окна"),
                "Riverside Beaver"=>Pick("Daryo bo‘yidagi qunduz",name,"Бобр у реки"),
                "Old Map and Compass"=>Pick("Eski xaritadagi kompas",name,"Компас на старой карте"),
                "Lamplit Library"=>Pick("Chiroqli kutubxona",name,"Библиотека при свете лампы"),
                "Pottery Workshop"=>Pick("Kulol ustaxonasi",name,"Гончарная мастерская"),
                "Sunken Sailboat"=>Pick("Cho‘kkan yelkanli kema",name,"Затонувший парусник"),
                "Puppet Theatre"=>Pick("Qo‘g‘irchoq teatri",name,"Кукольный театр"),
                "Moonlit Greenhouse"=>Pick("Oy nuridagi issiqxona",name,"Оранжерея в лунном свете"),
                "Golden Tree Castle"=>Pick("Oltin daraxtli qal’a",name,"Замок с золотым деревом"),
                _=>name
            };
        }

        internal static string Picture(int n)=>string.Format(Pick("{0}-rasm","Picture {0}","Картинка {0}"),n);
        internal static string Level(int n)=>string.Format(Pick("{0}-bosqich","Level {0}","Уровень {0}"),n);
        internal static string Postcards(int count,int total)=>string.Format(
            Pick("{0} / {1} otkritka","Postcards  {0} / {1}","Открытки  {0} / {1}"),count,total);
        internal static string Preview(int size,int open)=>string.Format(
            Pick("{0} ta sig‘im · {1} ta hozir ochiq","Capacity {0} · Available now {1}","Запас {0} · Сейчас доступно {1}"),size,open);
        internal static string BoardCount(int open,int left,int size)=>string.Format(
            Pick("Doskada {0}/{1} ochiq · Quti sig‘imi {2}",
                "Board {0}/{1} available · Card holds {2}",
                "На поле доступно {0}/{1} · Запас карты {2}"),open,left,size);

        internal static string Play => Pick("O‘ynash", "Play", "Играть");
        internal static string Continue => Pick("Davom etish", "Continue", "Продолжить");
        internal static string Album => Pick("Albom", "Album", "Альбом");
        internal static string Best => Pick("Rekord", "Best", "Рекорд");
        internal static string InProgress => Pick("O‘yinda", "In progress", "В игре");
        internal static string SaveBeforeAd => Pick("Avval o‘yin saqlanishi kerak.", "Save required before an ad.", "Сначала нужно сохранить игру.");
        internal static string RewardUnsaved => Pick("Mukofot olindi, lekin saqlanmadi.", "Reward granted but not saved.", "Награда получена, но не сохранена.");
        internal static string AdTitle => Pick("Reklama mukofoti", "Ad reward", "Награда за рекламу");
        internal static string Watch => Pick("Reklama ko‘rish", "Watch ad", "Смотреть рекламу");
        internal static string Skip => Pick("O‘tkazib yuborish", "Skip", "Пропустить");
        internal static string ThisRound => Pick("Shu urinish uchun", "For this attempt", "На эту попытку");
        internal static string NextRound => Pick("Keyingi urinish uchun", "For the next attempt", "На следующую попытку");
        internal static string Active => Pick("Faol", "Active", "Активно");
        internal static string SpeedStock => Pick("Zaxiraga qo‘shiladi. 2× ni bosing.", "Added to stock. Tap 2× to use.", "В запас. Нажмите 2× для запуска.");
        internal static string CurrentSpeed => Pick("Joriy tezlik", "Current speed", "Сейчас");
        internal static string RestartQuestion => Pick("Boshidan boshlaysizmi?", "Start over?", "Начать заново?");
        internal static string ResetCost(string items) => Pick(items+" bekor bo‘ladi", "You’ll lose "+items, "Вы потеряете "+items);
        internal static string SlotsStuck => Pick("Joylar band. Ranglarga yo‘l yopiq.", "Slots full. No color has an open path.", "Все ячейки заняты, пути к цветам нет.");
        internal static string NoOpenChoice => Pick("Ochiq rang qolmadi.", "No exposed colors left.", "Нет доступных цветов.");
        internal static string OnlyExposed => Pick("Faqat ochiq rangni tanlang.", "Choose an exposed color.", "Выберите открытый цвет.");
        internal static string Settings => Pick("Sozlamalar", "Settings", "Настройки");
        internal static string GameNotSaved => Pick("O‘yin saqlanmadi", "Game not saved", "Игра не сохранена");
        internal static string Pause => Pick("Pauza", "Pause", "Пауза");
        internal static string Restart => Pick("Qayta boshlash", "Restart", "Начать заново");
        internal static string Home => Pick("Bosh menyu", "Main menu", "Главное меню");
        internal static string Speed => Pick("Tezlik", "Speed", "Скорость");
        internal static string Motion => Pick("Kamroq animatsiya", "Less animation", "Меньше анимации");
        internal static string SettingsError => Pick("Sozlamalar saqlanmadi", "Settings not saved", "Настройки не сохранены");
        internal static string MuteTip => Pick("Ovozni o‘chirish uchun foizni bosing.", "Tap the percentage to mute.", "Нажмите на проценты, чтобы выключить звук.");
        internal static string Back => Pick("Orqaga", "Back", "Назад");
        internal static string Music => Pick("Musiqa", "Music", "Музыка");
        internal static string Effects => Pick("Effektlar", "Effects", "Эффекты");
        internal static string Off => Pick("O‘chiq", "Off", "Выкл.");
        internal static string Unsaved => Pick("Saqlanmadi", "Not saved", "Не сохранено");
        internal static string Full => Pick("Joy to‘la", "No slots", "Всё занято");
        internal static string Hint => Pick("Yordam", "Hint", "Подсказка");
        internal static string Retry => Pick("Qayta", "Restart", "Заново");
        internal static string NoMoves => Pick("Yurish qolmadi", "No moves left", "Ходов больше нет");
        internal static string RestartTop => Pick("Shu rasmni boshidan", "Do you want to restart", "Начать эту картинку");
        internal static string RestartBottom => Pick("boshlaysizmi?", "this picture?", "заново?");
        internal static string StartOver => Pick("Boshidan boshlash", "Start over", "Начать заново");
        internal static string DeviceError => Pick("Bu qurilmada natija saqlanmadi.", "Could not save on this device.", "Не удалось сохранить результат.");
        internal static string AlbumFull => Pick("Albom to‘ldi!", "Album complete!", "Альбом собран!");
        internal static string Complete => Pick("Rasm tayyor!", "Picture complete!", "Картинка готова!");
        internal static string Added => Pick("Albomga yangi otkritka qo‘shildi.", "A new postcard is in your album.", "В альбоме появилась новая открытка.");
        internal static string OpenAlbum => Pick("Albomni ochish", "Open album", "Открыть альбом");
        internal static string Next => Pick("Keyingi rasm", "Next picture", "Следующая картинка");
        internal static string Collection => Album;
        internal static string Replay => Pick("Qayta o‘ynash", "Play again", "Сыграть ещё");
        internal static string EmptyAlbum => Pick("Birinchi rasmni tugatib, otkritka oling.", "Finish a picture to earn your first postcard.", "Соберите картинку и получите открытку.");
        internal static string ViewCard => Pick("Kattalashtirish uchun otkritkani bosing.", "Tap a postcard to see it up close.", "Нажмите на открытку, чтобы увеличить её.");
        internal static string BackToAlbum => Pick("Albomga qaytish", "Back to album", "К альбому");
        internal static string Legend => Pick("Katta son = sig‘im · Doira = hozir ochiq", "Big number = capacity · Circle = available", "Число = запас · Круг = доступно сейчас");
        internal static string WaitNote => Pick("Quti yo‘l ochilishini kutadi.", "A box can wait for a path.", "Ящик ждёт, пока откроется путь.");
        internal static string FrontFirst => Pick("Avval ustunning yuqori qutisini bosing.", "Choose the top box in this column first.", "Сначала выберите верхний ящик столбца.");
        internal static string Working => Pick("Chumolilar ishlayapti", "The ants are working", "Муравьи работают");
        internal static string FreeSlot => Pick("Avval joy bo‘shating.", "Free a slot first.", "Сначала освободите ячейку.");
        internal static string NoSafeHint => Pick("Xavfsiz yurish topilmadi. Yordam sarflanmadi.", "No safe move found. Hint not used.", "Безопасный ход не найден. Подсказка сохранена.");
        internal static string WaitForFreeSlot => Pick("Joylar band. Biri bo‘shashini kuting.", "All slots are full. Wait for a free one.", "Все ячейки заняты. Дождитесь свободной.");
        internal static string Closed => Pick("Bu rangga hali yo‘l yo‘q.", "This color has no open path yet.", "К этому цвету пока нет пути.");
        internal static string Ready => Pick("Kartani yuborish mumkin.", "This card is ready to send.", "Карту можно отправить.");
        internal static string RecallFirst => Pick("Avval yoritilgan joydagi kartani qaytaring.", "Return the highlighted card from its slot.", "Верните выделенную карту из ячейки.");
        internal static string RecallNext => Pick("So‘ng pastdagi yorqin kartani yuboring.", "Then send the highlighted card below.", "Затем отправьте выделенную карту внизу.");
        internal static string Tutorial => Pick("Qora qutini bosing.", "Tap the black box.", "Нажмите на чёрный ящик.");
        internal static string Carry => Pick("Chumolilar ochiq qora piksellarni tashiydi.", "Ants carry the exposed black pixels.", "Муравьи унесут открытые чёрные пиксели.");
        internal static string CountRule => Pick("Qutida qolgan yuk ko‘rinadi.", "The box shows how many are left.", "В ящике видно, сколько осталось.");
        internal static string Delivered => Pick("Tepadagi hisob yetkazilgan yukni sanaydi.", "The top counter tracks deliveries.", "Вверху показано, сколько доставлено.");
        internal static string WaitLesson => Pick("Yashil 3 ni qo‘ying. U kutib turadi.", "Place the green 3. It can wait.", "Поставьте зелёный ящик с 3. Он подождёт.");
        internal static string RevealBrown => Pick("Ortidagi jigarrang 33 ochiladi.", "That reveals the brown 33.", "За ним откроется коричневый с 33.");
        internal static string BrownReady => Pick("Endi jigarrang 33 ni yuboring.", "Now send the brown 33.", "Теперь отправьте коричневый с 33.");
        internal static string GreenFirst => Pick("Chapdagi yashil qutini yuboring.", "Send the green box on the left.", "Отправьте зелёный ящик слева.");
        internal static string LastPlace => Pick("1 joy qoldi", "1 slot left", "Осталась 1 ячейка");
        internal static string MakeRoom => Pick("Old qutini qo‘yib, keyingisini oching.", "Place a top box to reveal the next one.", "Уберите верхний ящик, чтобы открыть следующий.");
        internal static string SendHint => Pick("Yorqin qutini yuboring.", "Send the highlighted box.", "Отправьте выделенный ящик.");
        internal static string RecallHelp => Pick("Karta qaytarish kerak. Yordamni bosing.", "Return a card. Tap Hint to see which one.", "Верните карту. Нажмите «Подсказка».");
        internal static string FrontOnly => Pick("Har ustunning yuqori qutisini tanlang.", "Only top boxes can be sent.", "Выбирайте верхний ящик в столбце.");
        internal static string OpenPath => Pick("Boshqa rang bilan yo‘l oching.", "Use another color to open a path.", "Откройте путь с помощью другого цвета.");
        internal static string ChooseNext => Pick("Keyingi ochiq rangni o‘zingiz tanlang.", "Choose the next available color.", "Выберите следующий доступный цвет.");
        internal static string Alternate => Pick("Ranglarni navbat bilan oching.", "Switch colors to open new paths.", "Чередуйте цвета, чтобы открыть путь.");
        internal static string Edges => Pick("Chetdan boshlab ichkariga yo‘l oching.", "Start at the edges and work inward.", "Двигайтесь от краёв к центру.");
        internal static string Spare => Pick("Takroriy rang uchun bir joy qoldiring.", "Keep a slot free for a repeated color.", "Оставьте ячейку для повторного цвета.");
        internal static string Inspect => Pick("Belgilarni ko‘rish uchun rasmni bosib turing.", "Hold the picture to see the symbols.", "Удерживайте картинку, чтобы увидеть значки.");
        internal static string Blocked => Pick("Bu rangga ochiq yo‘l yo‘q. Boshqa rangni tanlang.", "No path to this color. Choose another.", "К этому цвету нет пути. Выберите другой.");
        internal static string Returned => Pick("Qolgan piksellar kartaga qaytarildi.", "The remaining pixels are back on the card.", "Остаток вернулся на карту.");
        internal static string RestoreFailed => Pick("Saqlov tiklanmadi. Rasm boshidan ochildi.", "Could not restore the save. Picture restarted.", "Не удалось загрузить игру. Рисунок начат заново.");
        internal static string EnergyTitle => Pick("Energiya", "Energy", "Энергия");
        internal static string OutOfEnergyTitle => Pick("Energiya tugadi", "Out of energy", "Нет энергии");
        internal static string EnergyRule => Pick("Har yutqazganda 1 energiya ketadi. Har 10 daqiqada +1 tiklanadi.", "You lose 1 energy on each loss. +1 restores every 10 min.", "При проигрыше −1 энергия. +1 каждые 10 мин.");
        internal static string NextEnergy(string timer) => Pick("Keyingi +1: " + timer, "Next +1: " + timer, "След. +1: " + timer);
        internal static string FreeRetryPrompt => Pick("Bepul qayta urinish mumkin.", "A free retry is available.", "Доступна бесплатная попытка.");
        internal static string FreeRetry => Pick("Bepul urinish · +1", "Free Retry · +1", "Бесплатно · +1");
        internal static string WatchAdBtn => Pick("Reklama · +2", "Watch Ad · +2", "Реклама · +2");
        internal static string DeliveryBonus(bool speed, bool hint) =>
            speed && hint ? "2× +1   ·   " + Hint + " +1" : speed ? SpeedBoost + " +1" : Hint + " +1";
        internal static string ClaimFreeSeat => Pick("Bepul joyni ochish uchun +1 ni bosing", "Tap +1 to open a free slot", "Нажмите +1 для бесплатной ячейки");
        internal static string FreeSeatAt(int percent) =>
            Pick(percent + "% da joy bepul ochiladi", "Free slot at " + percent + "%", "Бесплатная ячейка при " + percent + "%");
        internal static string NextFreeHint(int percent) => percent < 100 ?
            Pick(percent + "% da +1 yordam", "+1 hint at " + percent + "%", "+1 подсказка при " + percent + "%") :
            Pick("Keyingi urinishda 3 ta yordam", "3 hints on your next attempt", "3 подсказки в новой попытке");
        internal static string FreeSpeed(bool active, bool beforeQuarter) => active ?
            Pick("2× tezlik allaqachon faol", "2× speed is already active", "Ускорение 2× уже включено") : beforeQuarter ?
            Pick("25% da 2× zaryad beriladi", "Free 2× charge at 25%", "Бесплатное ускорение при 25%") :
            Pick("Keyingi urinishda 25% da 2×", "Free 2× at 25% next attempt", "В новой попытке 2× при 25%");
        internal static string BonusSlot => Pick("Qo‘shimcha joy", "Bonus slot", "Доп. ячейка");
        internal static string AdWaiting => Pick("Reklama kutilmoqda…", "Waiting for an ad…", "Ожидание рекламы…");
        internal static string AdPlaying => Pick("Reklama ko‘rsatilmoqda…", "Watching ad…", "Идёт реклама…");
        internal static string AdFailed => Pick("Reklama ochilmadi.", "Ad unavailable.", "Реклама недоступна.");
        internal static string AdBlocked => Pick("Reklama bloklagichi yoqilgan.", "Ad blocker detected.", "Блокировщик рекламы включён.");
        internal static string AdsDisabled => Pick("Bu seansda reklama o‘chiq.", "Ads are off for this session.", "Реклама отключена на сеанс.");
        internal static string CommercialBreak => Pick("Qisqa tanaffus…", "Short break…", "Короткая пауза…");
        internal static string EnergyReady => Pick("O‘ynash uchun energiya yetarli!", "You have energy ready to play!", "Энергии достаточно для игры!");
        internal static string SpeedBoost => Pick("2× tezlik", "2× boost", "Ускорение 2×");
        internal static string SpeedRewardNextRound => Pick("2× +1 · Keyingi raund uchun", "2× +1 · For the next round", "2× +1 · На следующий раунд");
        internal static string StarNote(int stars) => stars >= 3
            ? Pick("Ajoyib! Barcha 3 yulduz olindi.", "Perfect! All 3 stars earned.", "Отлично! Получены все 3 звезды.")
            : Pick("3 yulduz uchun energiya yo‘qotmay, yordamsiz yuting.", "Win 3 stars without losing energy or using hints.", "Три звезды без потери энергии и подсказок.");
    }
}
