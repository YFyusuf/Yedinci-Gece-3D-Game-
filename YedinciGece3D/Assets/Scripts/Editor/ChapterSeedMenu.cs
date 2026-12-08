using UnityEditor;
using UnityEngine;
using YedinciGece.Data;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Bölüm N verisini oluştur.
    /// SENARYO.md'deki bölümün ipuçlarını, diyaloğunu, ölümünü ve bölüm dosyasını Assets/Data/BolumN altına oluşturur,
    /// bölüm listesine ekler. Var olan dosyaların üstüne yazmaz; sadece eksikleri ekler.
    /// Oluşturduktan sonra her şey Inspector'dan düzenlenebilir.
    /// </summary>
    public static class ChapterSeedMenu
    {
        /// <summary>2. bölümde kapanan kapının arkasına (banyoya) konan ipucu.</summary>
        public const string BehindDoorClueId = "kolye";

        /// <summary>Otomatik kurulumun hazırladığı bölüm sayısı.</summary>
        internal const int SeededChapterCount = 7;

        const string DefaultFollow = "Elif'in peşinden git.";

        /// <summary>Bütün hazır bölümleri (eksik olanları) oluşturur.</summary>
        internal static void CreateLatest() => CreateChapter7();

        [MenuItem("Yedinci Gece/Bölüm 1 verisini oluştur")]
        static void CreateChapter1()
        {
            var kit = new ChapterSeedKit("Assets/Data/Bolum1");

            var photo = kit.Clue("Fotograf_Ikisi", "fotograf_ikisi", "Fotoğraf",
                "Bu fotoğrafı Kapadokya'da çekmiştik. Balonlar yükselirken bana dönüp 'Hep böyle kalalım' demişti.",
                isKey: true, guaranteed: true);
            var coffee = kit.Clue("Kahve_Fincanlari", "kahve_fincanlari", "Kahve fincanları",
                "İki fincan. Biri boş, diğeri hiç içilmemiş, soğumuş. Beni beklemiş.");
            var book = kit.Clue("Kitap", "kitap", "Kitap",
                "Ayracı son sayfaların birinde. 'Bitince sana anlatacağım' demişti.");

            var chapter = kit.Chapter("Bolum1", so =>
            {
                so.FindProperty("number").intValue = 1;
                so.FindProperty("title").stringValue = "İlk Gece";
                so.FindProperty("monologue").stringValue = "Bu sahneyi hatırlıyorum. Ama nasıl?";
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"),
                    ("", "Bazı geceler bitmez."),
                    ("Elif", "Uyandın mı? Hatırlıyor musun neler olduğunu?"),
                    ("Mert", "Bir şeyler hatırlıyorum... ama tam değil."));
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), photo, coffee, book);
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 25f;
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("closingLine").stringValue = "Yine aynı gece.";
            });

            var dialogue = kit.Dialogue("Bolum1_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Özür dilerim, iş uzadı.", null, "Her seferinde aynı bahane."),
                    ("Sana ne, benim işim.", null, "İşte bu. Hep böylesin."),
                    ("O fotoğrafı hatırlıyor musun? Kapadokya'yı?", photo, "Hatırlıyorum. Sen hatırlıyor musun, asıl soru o."));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
            });

            // Karanlık koridorda halıya takılır, başını kapı kasasına çarpar (varsayılan değerler bu).
            var death = kit.Death("Bolum1_Olum", so => { });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 2 verisini oluştur")]
        internal static void CreateChapter2()
        {
            CreateChapter1(); // liste sıralı olsun, 1. bölüm eksikse o da oluşsun
            var kit = new ChapterSeedKit("Assets/Data/Bolum2");

            var tickets = kit.Clue("Sinema_Biletleri", "sinema_biletleri", "Sinema biletleri",
                "Saat 21:00. Bugünün tarihi. Bana hiç söylememişti... ya da söylemişti de ben mi dinlemedim?",
                isKey: true, guaranteed: true);
            var necklace = kit.Clue("Kolye", BehindDoorClueId, "Kolye",
                "Ona ilk yıl dönümümüzde almıştım. Hiç çıkarmazdı. Neden burada?");
            var phone = kit.Clue("Telefon", "telefon", "Elif'in telefonu",
                "Ekran paramparça. Son mesaj taslakta kalmış: 'Geliyor musun? Film 9'da.'");

            var chapter = kit.Chapter("Bolum2", so =>
            {
                so.FindProperty("number").intValue = 2;
                so.FindProperty("title").stringValue = "Boş Çerçeve";
                so.FindProperty("monologue").stringValue = "Bu sahneyi hatırlıyorum. Ama bu sefer farklı olacak. Olmalı.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), tickets, necklace, phone);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.DoorClosing;
                so.FindProperty("breakdownLabel").stringValue = "Banyo kapısı kapanıyor...";
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 20f;
                so.FindProperty("breakdownMessage").stringValue = "Banyonun kapısı kendi kendine kapanıyor! Kapanmadan içeri gir.";
                so.FindProperty("cluesLostMessage").stringValue = "Kapı kapandı. {0} bu gece içeride kaldı.";
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("closingLine").stringValue = "Fotoğraf... dün buradaydı. Nerede?";
            });

            var dialogue = kit.Dialogue("Bolum2_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Elif, dün gece... bir şey oldu mu?", null, "Ne diyorsun sen? Yine mi içtin?"),
                    ("Bekle, fotoğraf nerede?", null, "Hangi fotoğraf? Saçmalıyorsun."),
                    ("Sinemaya mı gidecektik? Saat dokuzda?", tickets, "Gidecektik. Seni iki saat bekledim, Mert."));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
            });

            // Daire kapısı rüzgârla çarpar, Mert kapıyla kasa arasında sıkışır: yana sert savrulma, az düşüş.
            var death = kit.Death("Bolum2_Olum", so =>
            {
                so.FindProperty("stumbleSeconds").floatValue = 0.05f;
                so.FindProperty("fallSeconds").floatValue = 0.22f;
                so.FindProperty("pitch").floatValue = 12f;
                so.FindProperty("roll").floatValue = -28f;
                so.FindProperty("yaw").floatValue = 40f;
                so.FindProperty("drop").floatValue = 0.35f;
                so.FindProperty("forward").floatValue = 0.15f;
            });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 3 verisini oluştur")]
        internal static void CreateChapter3()
        {
            CreateChapter2(); // liste sıralı olsun
            var kit = new ChapterSeedKit("Assets/Data/Bolum3");

            var trophy = kit.Clue("Kupa", "kupa", "Kupa",
                "Şaka diye almıştı. 'Hak edene kadar vitrinde duracak' demişti. Hâlâ vitrinde.");
            var letter = kit.Clue("Mektup", "mektup", "Yarım mektup",
                "'Mert, bunu yüzüne söyleyemiyorum çünkü her seferinde konuyu değiştiriyorsun. Artık birbirimizi göremiyoruz ve ben...' Gerisi yok.",
                isKey: true, guaranteed: true);
            var perfume = kit.Clue("Parfum", "parfum", "Kırık parfüm şişesi",
                "Onun kokusu. Bütün koridor onun gibi kokuyor ama o burada değil.");

            var chapter = kit.Chapter("Bolum3", so =>
            {
                so.FindProperty("number").intValue = 3;
                so.FindProperty("title").stringValue = "Mektup";
                so.FindProperty("monologue").stringValue = "Yine aynı. Kaç kez yaşadım bunu? Sayamıyorum.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), trophy, letter, perfume);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.FloorSway;
                so.FindProperty("breakdownLabel").stringValue = "Zemin kayıyor...";
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 30f;
                so.FindProperty("breakdownMessage").stringValue = "Zemin yamuluyor! Sallantı durunca ilerle.";
                so.FindProperty("cluesLostMessage").stringValue = "Zemin durdu. {0} bu gece kayboldu.";
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("closingLine").stringValue = "Her seferinde aynı cümle. Her seferinde aynı son.";
            });
            // Ölüm noktası her gece farklı odada; oyuncu nereye gideceğini bilsin.
            ChapterSeedKit.ReplaceIfDefault(chapter, "followObjective", DefaultFollow, "Elif mutfağa doğru gitti. Peşinden git.");

            var dialogue = kit.Dialogue("Bolum3_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Sinemaya gidelim mi? Hâlâ geç değil.", null, "Film iki saat önce bitti, Mert."),
                    ("Elif, lütfen. Bir şeyler ters gidiyor.", null, "Evet, ters giden bir şey var: sen."),
                    ("Bana bir mektup mu yazıyordun?", letter, "Yüzüne söyleyemediklerimi. Ama bitiremedim. Hep bitiremiyorum."));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
            });

            // Merdivende kırık basamak: ayak boşa basar, öne ve yana savrularak uzun bir düşüş.
            var death = kit.Death("Bolum3_Olum", so =>
            {
                so.FindProperty("stumbleSeconds").floatValue = 0.2f;
                so.FindProperty("fallSeconds").floatValue = 0.75f;
                so.FindProperty("pitch").floatValue = 95f;
                so.FindProperty("roll").floatValue = 35f;
                so.FindProperty("yaw").floatValue = -25f;
                so.FindProperty("drop").floatValue = 1.4f;
                so.FindProperty("forward").floatValue = 1.3f;
            });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 4 verisini oluştur")]
        internal static void CreateChapter4()
        {
            CreateChapter3();
            var kit = new ChapterSeedKit("Assets/Data/Bolum4");

            var ring = kit.Clue("Yuzuk", "yuzuk", "Yüzük",
                "Onun yüzüğü. Neden benim cebimde? ...Neden içimde bir şey 'biliyorsun' diyor?",
                isKey: true, guaranteed: true);
            var diary = kit.Clue("Gunluk_Sayfasi", "gunluk_sayfasi", "Günlük sayfası",
                "'Bu akşam ona söyleyeceğim. Ya değişeceğiz ya da...' Cümle burada bitiyor.");
            var key = kit.Clue("Ev_Anahtari", "ev_anahtari", "Elif'in ev anahtarı",
                "Anahtarını almamış. Geri dönmeyi hiç düşünmemiş mi?");

            var chapter = kit.Chapter("Bolum4", so =>
            {
                so.FindProperty("number").intValue = 4;
                so.FindProperty("title").stringValue = "Yüzük";
                so.FindProperty("monologue").stringValue = "Kavga çıkmasın diye her şeyi yaptım. Yine olmadı.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), ring, diary, key);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.DoorLockSequence;
                so.FindProperty("breakdownLabel").stringValue = "Kapılar kilitleniyor...";
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 35f;
                so.FindProperty("breakdownMessage").stringValue = "Kapılar tek tek kilitleniyor! Hangi odaya önce gideceğine karar ver.";
                so.FindProperty("cluesLostMessage").stringValue = "Kapılar kilitlendi. {0} bu gece içeride kaldı.";
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("followObjective").stringValue = "Elif yemek masasının oraya gitti. Peşinden git.";
                so.FindProperty("closingLine").stringValue = "Belki bu sefer... belki bu sefer yetişebilirim.";
            });

            var dialogue = kit.Dialogue("Bolum4_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Ne istersen yapacağım. Sadece kavga etmeyelim.", null, "Hep söylüyorsun. Hiç yapmıyorsun."),
                    ("Bu gece tekrar tekrar yaşanıyor, Elif.", null, "Yine bahane."),
                    ("Yüzüğün... neden bende?", ring, "(Parmağına bakar. Yüzük orada.) Ne yüzüğü? Burada işte."));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Cebindeki yüzük hâlâ orada. İki yüzük."));
            });

            // Ağır cam kapı ağır çekimde üstüne kapanır: yavaş, geriye ve yana itilme, cam kırılır.
            var death = kit.Death("Bolum4_Olum", so =>
            {
                so.FindProperty("stumbleSeconds").floatValue = 0.35f;
                so.FindProperty("fallSeconds").floatValue = 1.4f;
                so.FindProperty("pitch").floatValue = -12f;
                so.FindProperty("roll").floatValue = 14f;
                so.FindProperty("yaw").floatValue = -18f;
                so.FindProperty("drop").floatValue = 0.6f;
                so.FindProperty("forward").floatValue = -0.35f;
                so.FindProperty("impactSound").objectReferenceValue = ChapterSeedKit.Sound(PlaceholderSoundMenu.GlassBreakCueName);
            });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 5 verisini oluştur")]
        internal static void CreateChapter5()
        {
            CreateChapter4();
            var kit = new ChapterSeedKit("Assets/Data/Bolum5");

            var photo = kit.Clue("Fotograf_Silik", "fotograf_silik", "Fotoğraf (Elif silik)",
                "Fotoğraf geri gelmiş. Ama Elif... yüzü siliniyor. Sanki hiç orada olmamış gibi.");
            var calls = kit.Clue("Cevapsiz_Aramalar", "cevapsiz_aramalar", "Cevapsız aramalar",
                "Elif — 20:45. Elif — 21:10. Elif — 21:40. Toplantıdaydım. Sessize almıştım.",
                isKey: true, guaranteed: true);
            var glove = kit.Clue("Eldiven", "eldiven", "Tek eldiven",
                "Tek eldiven. Diğeri nerede? ...Neden cevabı bildiğimi hissediyorum?");

            var chapter = kit.Chapter("Bolum5", so =>
            {
                so.FindProperty("number").intValue = 5;
                so.FindProperty("title").stringValue = "Cevapsız Arama";
                so.FindProperty("monologue").stringValue = "Her gece biraz daha ileri gidiyorum. Ama hep geç kalıyorum.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), photo, calls, glove);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.IndoorRain;
                so.FindProperty("breakdownLabel").stringValue = "Ev ıslanıyor...";
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 35f;
                so.FindProperty("breakdownMessage").stringValue = "Evin içinde yağmur yağıyor! Zemin kayganlaşıyor, yavaş git.";
                so.FindProperty("cluesLostMessage").stringValue = "Su her yeri bastı. {0} bu gece kayboldu.";
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("followObjective").stringValue = "Banyodan su sesi geliyor. Elif'in peşinden git.";
                so.FindProperty("closingLine").stringValue = "Artık biliyorum. Ne yaparsam yapayım, o gidiyor.";
            });

            var dialogue = kit.Dialogue("Bolum5_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"),
                    ("", "Elif'in sesi titriyor."),
                    ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Elif, iyi misin? Sesin...", null, "İyiyim. Her zamanki gibi."),
                    ("Seni seviyorum.", null, "(Uzun bir sessizlik.) Keşke zamanında söyleseydin."),
                    ("Beni aramışsın. Üç kez.", calls, "Dört. Dördüncüyü sen görmedin bile, çünkü o an telefonum yere düştü."));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
            });

            // Islak zeminde kayar: ayak öne kayar, yüzüstü suya.
            var death = kit.Death("Bolum5_Olum", so =>
            {
                so.FindProperty("stumbleSeconds").floatValue = 0.08f;
                so.FindProperty("fallSeconds").floatValue = 0.5f;
                so.FindProperty("pitch").floatValue = 85f;
                so.FindProperty("roll").floatValue = -10f;
                so.FindProperty("yaw").floatValue = 6f;
                so.FindProperty("drop").floatValue = 1.45f;
                so.FindProperty("forward").floatValue = 0.4f;
                so.FindProperty("silenceSeconds").floatValue = 2.4f;
            });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 6 verisini oluştur")]
        internal static void CreateChapter6()
        {
            CreateChapter5();
            var kit = new ChapterSeedKit("Assets/Data/Bolum6");

            var carKey = kit.Clue("Araba_Anahtari", "araba_anahtari", "Araba anahtarı",
                "Elimdeydi. Kapıda durdum, anahtar elimde. Arabaya binip peşinden gidebilirdim. Gitmedim.");
            var bracelet = kit.Clue("Hastane_Bilekligi", "hastane_bilekligi", "Hastane bilekliği",
                "'Elif Y. — Acil Servis — 23:41.' Bu neden bende? Bu... bu benim bilekliğim değil.",
                isKey: true, guaranteed: true);
            var umbrella = kit.Clue("Semsiye", "semsiye", "Elif'in şemsiyesi",
                "Şemsiyesi burada. Kupkuru. O gece yağmurda şemsiyesiz çıktı.");

            var chapter = kit.Chapter("Bolum6", so =>
            {
                so.FindProperty("number").intValue = 6;
                so.FindProperty("title").stringValue = "Kavşak";
                so.FindProperty("monologue").stringValue = "Artık biliyorum. Ne yaparsam yapayım, o gidiyor. Ve ben peşinden gidiyorum.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), carKey, bracelet, umbrella);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.WallsDissolve;
                so.FindProperty("breakdownLabel").stringValue = "Ev dağılıyor...";
                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 35f;
                so.FindProperty("breakdownMessage").stringValue = "Duvarlar siliniyor! Ev tamamen dağılmadan kalan ipuçlarını bul.";
                so.FindProperty("cluesLostMessage").stringValue = "Ev dağıldı. {0} bu gece kayboldu.";
                so.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                so.FindProperty("followObjective").stringValue = "Yatak odasına farlar vuruyor. Elif'in peşinden git.";
                ChapterSeedKit.SetLines(so.FindProperty("afterDeathLines"),
                    ("", "Siyahın içinde, ıslak asfaltta: kırık bir parfüm şişesi. Tek bir eldiven."),
                    ("İç ses", "Burası. Onu kaybettiğim yer."));
                so.FindProperty("closingLine").stringValue = "Bu sefer farklı olacak. Çünkü artık ne olduğunu biliyorum.";
            });

            var dialogue = kit.Dialogue("Bolum6_Diyalog", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Elif, bu gece dışarı çıkma. Lütfen.", null, "Sen mi söylüyorsun bunu?"),
                    ("Sen... sen öldün mü?", null, "(Sessizlik.) Ne?"),
                    ("Bu bileklik... senin adın yazıyor.", bracelet, "(Bileğine bakar. Uzun bir sessizlik.) Saat kaç, Mert?"));
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım senden artık!"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"), ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
            });

            // Kavşak: fren sesi, farlar ekranı beyaza boğar, yana sert savrulma.
            var death = kit.Death("Bolum6_Olum", so =>
            {
                so.FindProperty("stumbleSeconds").floatValue = 0f;
                so.FindProperty("fallSeconds").floatValue = 1.1f;
                so.FindProperty("pitch").floatValue = -8f;
                so.FindProperty("roll").floatValue = 45f;
                so.FindProperty("yaw").floatValue = 75f;
                so.FindProperty("drop").floatValue = 0.9f;
                so.FindProperty("forward").floatValue = -1f;
                so.FindProperty("headlightFlash").floatValue = 0.95f;
                so.FindProperty("leadSound").objectReferenceValue = ChapterSeedKit.Sound(PlaceholderSoundMenu.BrakeCrashCueName);
                so.FindProperty("silenceSeconds").floatValue = 2.2f;
            });

            Finish(chapter, dialogue, death);
        }

        [MenuItem("Yedinci Gece/Bölüm 7 (final) verisini oluştur")]
        internal static void CreateChapter7()
        {
            CreateChapter6();
            var kit = new ChapterSeedKit("Assets/Data/Bolum7");

            var photo = kit.Clue("Fotograf_Sadece_Mert", "fotograf_sadece_mert", "Fotoğraf (sadece Mert)",
                "Bu fotoğraf böyle değildi. Yanımda biri vardı. Yanımda o vardı.", guaranteed: true);
            var ring = kit.Clue("Yuzuk_Masada", "yuzuk_masada", "Masadaki yüzük",
                "Çıkarıp buraya bıraktı. Kapıyı çarpmadan önce son yaptığı şey buydu.", guaranteed: true);
            var letter = kit.Clue("Mektup_Tam", "mektup_tam", "Mektup (tamamı)",
                "'...ve ben seni hâlâ seviyorum. Bu akşam sinemaya gidelim. Her şeye baştan başlayalım. Saat 9'da. Lütfen geç kalma.'",
                guaranteed: true);

            var confrontation = kit.Dialogue("Bolum7_Yuzlesme", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("openingLines"), ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));
                ChapterSeedKit.SetChoices(so.FindProperty("choices"),
                    ("Biliyorum. Bu son gece.", null, "Ne biliyorsun, Mert?"),
                    ("Seni kaybettim. Ve bunu kabul edemiyorum.", null, "Beni kaybetmedin. Ben zaten gittim."));
                // Bu sefer cümle gelmez: titrer ve yarıda kaybolur.
                ChapterSeedKit.SetLines(so.FindProperty("outburstLines"), ("Mert", "Bıktım sen—"));
                ChapterSeedKit.SetLines(so.FindProperty("closingLines"),
                    ("Elif", "O gece ölen benim, Mert. Sen değil."),
                    ("Elif", "Sen sadece yaşamaya devam edemedin."),
                    ("Elif", "Beni geri getiremezsin. Ama kendini affedebilirsin."));
                so.FindProperty("outburstMood").enumValueIndex = 0; // Idle: kızgın değil
                so.FindProperty("elifStaysAtEnd").boolValue = true;
            });

            var finale = kit.Finale("Bolum7_Final", so =>
            {
                ChapterSeedKit.SetLines(so.FindProperty("walkLines"),
                    ("", "Kapı açık. Koridor karanlık ve sessiz."),
                    ("", "Merdiven. Kırık basamak hâlâ orada. Bu sefer düşmüyorum."),
                    ("", "Bina girişi. Cam kapı ardına kadar açık."),
                    ("", "Kaldırım. Su birikintileri. Yağmur yavaşlıyor."),
                    ("", "Kavşak."));
                so.FindProperty("confrontation").objectReferenceValue = confrontation;
                ChapterSeedKit.SetLines(so.FindProperty("acceptLines"), ("Mert", "Seni geri getiremem. Ama seni unutmayacağım."));
                ChapterSeedKit.SetLines(so.FindProperty("acceptEpilogue"),
                    ("", "Elif gülümsedi ve yavaşça silindi. Yağmur dindi."),
                    ("", "Sabah."),
                    ("", "Mert yatağında uyandı. Döngü yok. Yanında kimse yok."),
                    ("", "Masada bir kutu duruyor. İçinde: {0}."),
                    ("", "En üstte bir fotoğraf: ikisi birlikte, gülümsüyorlar."),
                    ("Mert", "Bunca gece cebimde onun yüzüğü vardı. Artık o yok. Ama ben varım. Ve yaşamaya devam etmeliyim."),
                    ("", "SON"));
                ChapterSeedKit.SetLines(so.FindProperty("continueLines"), ("Mert", "Hayır. Seni bırakmayacağım."));
                so.FindProperty("chairSound").objectReferenceValue = ChapterSeedKit.Sound(PlaceholderSoundMenu.ChairCueName);
                ChapterSeedKit.SetLines(so.FindProperty("continueEpilogue"), ("", "SON"));
                ChapterSeedKit.SetLines(so.FindProperty("supportLines"),
                    ("", "Kayıp yaşayan ve kendini böyle hissedenler yalnız değil. Konuşmak yardımcı olur.\n\nAcil durumlarda: 112"));
            });

            var chapter = kit.Chapter("Bolum7", so =>
            {
                so.FindProperty("number").intValue = 7;
                so.FindProperty("title").stringValue = "Yedinci Gece";
                so.FindProperty("monologue").stringValue = "Bu sefer farklı. Fotoğraf... Elif yok. Nerede o?";
                so.FindProperty("objective").stringValue = "Elif evde yok. İpuçlarını topla.";
                ChapterSeedKit.SetObjects(so.FindProperty("clues"), photo, ring, letter);
                so.FindProperty("breakdownKind").enumValueIndex = (int)BreakdownKind.None;
                so.FindProperty("breakdownSeconds").floatValue = 0f;
                so.FindProperty("followObjective").stringValue = "Daire kapısı kendiliğinden açıldı. Dışarı çık.";
                so.FindProperty("followFlickerSeconds").floatValue = 0f;
                so.FindProperty("closingLine").stringValue = "";
                so.FindProperty("finale").objectReferenceValue = finale;
            });

            ChapterSeedKit.LinkIfEmpty(chapter, "finale", finale);
            ChapterSeedKit.LinkIfEmpty(finale, "stepSound", ChapterSeedKit.Sound(PlaceholderSoundMenu.ChairCreakCueName));
            FillMemoryBox(finale);
            ChapterSeedKit.ReplaceIfDefault(chapter, "objective", "Elif evde yok. İpuçlarını topla.",
                "Elif evde yok. Salonun ortasında bir kutu duruyor.");
            ChapterSeedKit.LinkIfEmpty(finale, "continueMusic", ChapterSeedKit.Sound(PlaceholderSoundMenu.SorrowMusicCueName));
            Finish(chapter, null, null);
        }

        // Finalde eşya toplanmaz: Mert salondaki kutunun başına oturur, bütün gecelerin eşyalarına bakar.
        static void FillMemoryBox(FinaleDefinition finale)
        {
            if (finale.BoxLines.Count > 0) return; // kullanıcı değiştirdiyse dokunma
            var so = new SerializedObject(finale);
            so.FindProperty("boxObjective").stringValue = "Elif evde yok. Salonun ortasında bir kutu duruyor.";
            so.FindProperty("boxPrompt").stringValue = "Kutuyu incele";
            ChapterSeedKit.SetLines(so.FindProperty("boxLines"),
                ("Mert", "Bu kutuyu ben mi hazırladım? Hatırlamıyorum."),
                ("", "İçinde: {0}."),
                ("Mert", "Her gece bir tanesini buldum. Hepsi buradaymış zaten."),
                ("", "Bir fotoğraf. Sadece Mert var. Yanındaki yer boş."),
                ("Mert", "Bu fotoğraf böyle değildi. Yanımda biri vardı. Yanımda o vardı."),
                ("", "Yüzük. Kapıyı çarpmadan önce çıkarıp masaya bırakmıştı."),
                ("", "Mektubun tamamı. Son satır:"),
                ("", "'Bu akşam sinemaya gidelim. Her şeye baştan başlayalım. Saat 9'da. Lütfen geç kalma.'"),
                ("Mert", "Geç kaldım. Yedi gecedir geç kalıyorum."),
                ("", "Daire kapısı açılıyor. Kendiliğinden."));
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(finale);
        }

        static void Finish(ChapterDefinition chapter, DialogueDefinition dialogue, DeathProfile death)
        {
            if (dialogue != null) ChapterSeedKit.LinkIfEmpty(chapter, "dialogue", dialogue);
            ChapterSeedKit.LinkIfEmpty(chapter, "music", ChapterSeedKit.Sound(chapter.IsFinale
                ? PlaceholderSoundMenu.FinaleMusicCueName
                : PlaceholderSoundMenu.TensionCueName));
            if (death != null) ChapterSeedKit.LinkIfEmpty(chapter, "death", death);
            var catalog = ChapterSeedKit.AddToCatalog(chapter);
            AssetDatabase.SaveAssets();
            if (chapter.Number > 1) CluePlacementCopier.CopyAll(catalog); // prototip: ipuçları 1. bölümün yerlerinde

            Selection.activeObject = chapter;
            EditorGUIUtility.PingObject(chapter);
            Debug.Log($"[Yedinci Gece] Bölüm {chapter.Number} verisi hazır ve bölüm listesine eklendi.", chapter);
        }
    }
}
