using FeverDream.AlterEgo;

namespace FeverDream.EditorTools.Setup
{
    /// <summary>
    /// The pigeon's lines (Docs D2, Sprint 1), written into SO_AlterEgo_Pigeon when it is created or when
    /// Fever Dream/Setup/Reset Alter Ego Lines is run. The writers own the asset; edit the lines there, not here,
    /// unless the defaults themselves change.
    /// </summary>
    public static class DefaultAlterEgoLines
    {
        public static void Fill(AlterEgoLines lines)
        {
            lines.speakerName = "Güvercin";
            lines.levelStartDelay = 1f;
            lines.lineDuration = 3.5f;
            lines.charactersPerSecond = 17f;
            lines.cooldown = 2.5f;
            lines.queueWindow = 6f;
            lines.bigComboPoints = 150;
            lines.hugeComboPoints = 400;
            lines.lowHealthFraction = 0.25f;
            lines.idleSeconds = 20f;
            lines.repeatedDeathCount = 3;
            lines.enemySeenDistance = 25f;
            lines.arenaSkipDistance = 10f;
            lines.lineSets = new[]
            {
                Set(AlterEgoEvent.LevelStart, 1f, true, false, 0f,
                    new[]
                    {
                        "Günaydın Jack. Rüyadasın, mesanen ise maalesef gerçek.",
                        "Yatağın uçuyor, tuvaletin kayıp. Tipik bir salı gecesi.",
                        "Ateşin 39, özgüvenin 3. Hadi bakalım kahraman.",
                        "Görev basit: tuvaleti bul. Senin için bile basit. Sanırım.",
                        "Ev dağılmış. Annen görse önce seni, sonra mobilyaları toplardı.",
                        "Takviye ilaçlarını kaç tane aldın? Dürüst ol. Mobilyalar uçuyor.",
                    },
                    new[]
                    {
                        "Yine sen. Bu sefer biraz... daha parlak mısın?",
                    },
                    new[]
                    {
                        "Lütfen bu bölümde sakin ol. Rica ediyorum. Yalvarıyorum.",
                    }),
                Set(AlterEgoEvent.CheckpointReached, 0.6f, false, false, 0f,
                    new[]
                    {
                        "Kaydedildi. Yüzündeki o ifade de dahil.",
                        "Kontrol noktası. Rahatlık alanın. Ama tuvalet değil.",
                        "Tebrikler, bir noktaya geldin. Hayatında ilk kez.",
                        "Burada ölürsen buradan başlarsın. Yani epey başlayacaksın.",
                        "Kaydettim. Ne olur ne olmaz. Seni tanıyorum.",
                    },
                    new[]
                    {
                        "Sen kaydedildin. Ben de kaydedilsem keşke.",
                        "Her kontrol noktasında biraz daha kendinden eminsin. Rahatsız edici.",
                    },
                    new[]
                    {
                        "Bana da bir kontrol noktası koyun! Yok olmadan önce!",
                    }),
                Set(AlterEgoEvent.ComboSmall, 0.5f, false, false, 0f,
                    new[]
                    {
                        "İki vuruş. Anime olsa bunun için üç bölüm harcarlardı.",
                        "Bu kombo değil, nezaket ziyareti.",
                        "Alarm saatine vurdun. Pazartesi'nin intikamı alındı. Biraz.",
                        "Aura mı kazandın, ter mi attın? Ayırt edemedim.",
                        "Büyük düşün Jack. Mesela üç vuruş.",
                        "Vay. Klavyeye vurur gibi vurdun. Aynı heyecanla.",
                        "Kılıç sallamak bu değil. Bu sinek kovalamak.",
                        "Kombo sayacı esnedi. Duydum.",
                    },
                    new[]
                    {
                        "Hmm. Fena değil. Bunu söylediğime pişman oldum bile.",
                        "Küçük ama düzenli. Bu beni rahatsız ediyor.",
                        "Az vuruyorsun ama sık. Plan mı yapıyorsun yoksa?",
                    },
                    new[]
                    {
                        "Küçük kombo! Güzel! Daha da küçüğü yok mu?",
                        "Evet, böyle kal. Vasat ol. Vasatlık güzeldir.",
                    }),
                Set(AlterEgoEvent.ComboBig, 1f, false, false, 0f,
                    new[]
                    {
                        "Tamam, bu havalıydı. Kimseye söylemeyeceğim.",
                        "Kafanda açılış şarkısı çalıyor, değil mi? Ben de duyuyorum. Kapat.",
                        "Kılıcını sallıyorsun, egon da sallanıyor.",
                        "Bu yetenek nereden çıktı? Çekmecede mi saklıyordun?",
                        "Kendinle gurur duyma. Ben duymuyorum. Pek.",
                        "Bir an anime karakteri gibiydin. Sonra yine Jack oldun.",
                    },
                    new[]
                    {
                        "Bu Aura bana dokunuyor Jack. Kelimenin tam anlamıyla.",
                        "Sesim neden kısılıyor? Jack? Jack!",
                        "Bu kadar Aura sağlığa zararlı. Takviye gibi: doktor kontrolünde!",
                    },
                    new[]
                    {
                        "Kanatlarım saydamlaşıyor! Bu bir rüya kuralı mı?!",
                        "Yavaş ol. Benim için. Bir kez.",
                    }),
                Set(AlterEgoEvent.ComboHuge, 1f, true, false, 0f,
                    new[]
                    {
                        "TAMAM! Anime kahramanısın. Poster isteyen var mı?",
                        "Mutfakta kılıç şovu. Komşular alkışlıyor. Ya da şikâyet ediyor.",
                        "Bu kombodan sonra tuvalete gerek kalmayabilir. Korkudan. Neyse.",
                        "Bu kadar vuruşu ders çalışırken yapsaydın mezun olmuştun.",
                        "Aura göstergesi ilk kez bir şey hissetti.",
                    },
                    new[]
                    {
                        "Bu kadar parlarsan beni kim hatırlayacak?",
                        "Aura göstergesi taştı. Ben de taşmak üzereyim.",
                        "Gölgem gidiyor Jack. Gölgemin gölgesi bile gidiyor.",
                    },
                    new[]
                    {
                        "JACK! Ben senin iç sesinim! Beni susturma!",
                        "Disk düşüyor! Aura fazla! İmdat!",
                        "Dur! Daha tuvalete varmadık, beni şimdiden silme!",
                    }),
                Set(AlterEgoEvent.ComboBroken, 0.8f, false, false, 0f,
                    new[]
                    {
                        "Darbe aldın, Aura gitti. Uyurken bile şanssızsın.",
                        "Kombo pencereden uçtu. Ben uçarım, kombo uçmaz.",
                        "Bütün o emek, tek bir alarm saatine kurban.",
                        "Hasar aldın. Aura da aldı başını gitti.",
                        "Saldırı geldiği belliydi. Alarm çalıyordu Jack. Alarm.",
                        "Kaçmak senin uzmanlık alanındı. Ne oldu?",
                    },
                    new[]
                    {
                        "Kaybettin. İçimden bir ses sevindi. O ses bendim.",
                        "Bu acıttı mı? Beni biraz rahatlattı.",
                    },
                    new[]
                    {
                        "Teşekkürler, düşman! Bir nefes aldım!",
                        "Güzel! Yani kötü! Ama bana iyi geldi!",
                    }),
                Set(AlterEgoEvent.FellIntoVoid, 1f, true, false, 0f,
                    new[]
                    {
                        "Boşluğa düştün. Tuvalet aşağıda değil, kontrol ettim.",
                        "Yerçekimi bir, Jack sıfır.",
                        "Halıya basmadın, hiçliğe bastın. Klasik.",
                        "Mobilyalar yüzüyor. Sen yüzemiyorsun. Not aldım.",
                        "Düşerken bari çığlığı kahramanca at.",
                        "Atlamadan önce bakmak diye bir şey var. Duymuş muydun?",
                        "Boşluk seni sevdi. Tek seven o galiba.",
                        "Bu kadar düşen bir şey görmedim. Not ortalaman hariç.",
                    },
                    new[]
                    {
                        "Hiçliğe bakınca ben de sana baktım. Hoş değildi.",
                        "Düşerken bağırmadın. Gelişme var. Korkutucu bir gelişme.",
                    },
                    new[]
                    {
                        "Aşağıda biri vardı. Sanırım bendim.",
                        "Boşluk her seferinde bana daha yakın geliyor...",
                    }),
                Set(AlterEgoEvent.PlayerDied, 1f, true, false, 0f,
                    new[]
                    {
                        "Öldün. Rüyada. Tuvaletsiz. Şiirsel.",
                        "Bir ofis çalışanı seni dövdü. Rüyada bile mesai.",
                        "Alarm saati kazandı. Her sabah olduğu gibi.",
                        "Klozet kapağıyla dövüldün. Bunu kimseye anlatma.",
                        "Turtayla ölmek. Mezar taşına ne yazacağız?",
                        "Tekrar dene. Bu sefer gözlerin açık.",
                    },
                    new[]
                    {
                        "Kalk hadi. Bensiz ölemezsin, değil mi?",
                        "Ölmen beni üzmedi. Bu da beni üzdü.",
                    },
                    new[]
                    {
                        "Ölünce bir an eski hâlime döndüm. Ne güzeldi.",
                        "Bir daha öl! Şaka şaka. Ama yani... düşün.",
                    }),
                Set(AlterEgoEvent.PerfectDodge, 1f, true, false, 0f,
                    new[]
                    {
                        "Son anda! Neredeyse etkilendim.",
                        "Bu kaçışı sınavlardan mı öğrendin?",
                        "Kaçmakta ustasın Jack. Ömür boyu antrenman yaptın.",
                        "Matrix'i izledin, belli. Sonunu da izlesene bir ara.",
                        "Ağır çekim! Yine de hızlı değilsin, haberin olsun.",
                    },
                    new[]
                    {
                        "Bu refleksler nereden çıktı? Beni korkutuyorsun.",
                        "Eskiden sorumluluktan kaçardın. Şimdi saldırıdan kaçıyorsun. Gelişim.",
                    },
                    new[]
                    {
                        "Çok hızlısın, sana yetişemiyorum!",
                    }),
                Set(AlterEgoEvent.EnemyKilled, 0.3f, false, false, 0f,
                    new[]
                    {
                        "Bir mesai daha bitti.",
                        "Alarm sustu. Beş dakika daha uyuyabilir.",
                        "Yine biri istifa etti.",
                        "Bir kişi daha senin yüzünden işe geç kalacak.",
                    },
                    new[]
                    {
                        "Bir tane daha. Sayıyorum, bilmiş ol.",
                        "Hepsini yeneceksin, değil mi? Ya sonra?",
                    },
                    new[]
                    {
                        "Onlar gidince ben de gidiyorum sanki.",
                    }),
                Set(AlterEgoEvent.LevelComplete, 1f, true, false, 0f,
                    new[]
                    {
                        "Tuvalet! Gerçekten bulduk! ...Bu bir rüya, değil mi?",
                        "Bölüm bitti. Mesanen ayakta alkışlıyor.",
                        "Kapıyı kilitle. Bu sefer gerçekten.",
                    },
                    new[]
                    {
                        "Buldun. Ama ben neden bu kadar soluk görünüyorum?",
                    },
                    new[]
                    {
                        "Tuvaleti buldun, ben neredeyse yokum. Sonraki bölümde görüşürüz. Belki.",
                    }),
                Set(AlterEgoEvent.FirstEnemySeen, 1f, true, true, 0f,
                    new[]
                    {
                        "Alarm saatli bir ofis çalışanı. Senin geleceğin, haberin olsun.",
                        "Bak, Pazartesi sabahı vücut bulmuş.",
                        "Alarm çaldığında vurur. Yani sen hep geç kalırsın.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.FirstShieldSeen, 1f, true, true, 0f,
                    new[]
                    {
                        "Klozet kapağıyla kendini koruyor. Hijyen konusunda senden iyi.",
                        "Önden vurma. Kapak kapalı. Devasa Kılıç'la aç.",
                        "Tuvalet kapağı kalkan olmuş. Bu rüya senin, ben bir şey demiyorum.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.FirstClownSeen, 1f, true, true, 0f,
                    new[]
                    {
                        "Palyaço. Biliyorum, biliyorum. Nefes al Jack.",
                        "Korkma, sadece turta atıyor. Yüzüne. Sürekli.",
                        "Çocukken doğum günündeki palyaço buydu, değil mi? Hesaplaşma vakti.",
                        "Kırmızı burun. Kocaman ayakkabılar. Ve senin titreyen dizlerin.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.FirstWallRun, 1f, true, true, 0f,
                    new[]
                    {
                        "Duvarda koşuyorsun. Fizik öğretmenin ağlıyor.",
                        "Dolap kapısında koşmak. Kira kontratında böyle bir madde yoktu.",
                        "Yerçekimi şikâyet etti. Dosyalandı.",
                        "Bir anime sahnesi. Ama kötü çizilmiş.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.FirstSlide, 1f, true, true, 0f,
                    new[]
                    {
                        "Posta kutularının altından kaydın. Faturalar da böyle geçip gidiyor zaten.",
                        "Kayarken bile utanç verici görünmeyi başardın.",
                        "Pantolonun yırtılmadı umarım. Rüya da olsa.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.ChainSicklePickup, 1f, true, true, 0f,
                    new[]
                    {
                        "Zincirli Kama! Artık uzaktan da sakar olabilirsin.",
                        "Kanca aldın. Lütfen tavana takılma.",
                        "Silah zincirli, sen de bağımlı. Anime'ye.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.FirstGrapple, 1f, true, true, 0f,
                    new[]
                    {
                        "Tuvalet kâğıdına asılıyorsun. Bu rüya beni de yoruyor.",
                        "Çekil, bırak, uç. Hayatın da böyle olsa keşke.",
                        "Kancayı bırakmayı unutma. Bırakmak senin zayıf noktan.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.EnergyDrink, 0.7f, false, false, 0f,
                    new[]
                    {
                        "Enerji içeceği. Ateşin vardı, değil mi? Harika fikir.",
                        "Kalbin ritim tutuyor. Rock ritmi.",
                        "Kafein, şeker ve rüya. Doktorun bunu bilmesin.",
                        "İçtin. Şimdi gözlerin dönüyor. Daha çok.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.LowHealth, 0.6f, false, false, 20f,
                    new[]
                    {
                        "Canın azaldı. Ben de az kaldım, ama senden değil.",
                        "Kırmızı yanıp sönüyor. Yangın alarmı değil, sensin.",
                        "Biraz daha dayan. Tuvalet bekliyor. Mesane bekliyor.",
                    },
                    new[]
                    {
                        "Dikkat et! Yani... ölme. Galiba istemiyorum.",
                    },
                    new[]
                    {
                        "Öl! Hayır, ölme! Kararsızım!",
                    }),
                Set(AlterEgoEvent.Idle, 1f, false, false, 0f,
                    new[]
                    {
                        "Duruyor musun? Mesanen durmuyor.",
                        "Rüyada bile ertelemeye devam. Saygı duyuyorum.",
                        "Hey. Hâlâ burada mısın? Ben buradayım. Maalesef.",
                        "Uyuyakaldın mı? Rüyada? İkinci kat rüya mı bu?",
                        "Tuvalet kendi kendine gelmeyecek Jack.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.RepeatedDeath, 1f, true, false, 0f,
                    new[]
                    {
                        "Aynı yerde üçüncü kez. Burası artık senin evin.",
                        "İstersen ben deneyeyim. Kanatlarım var en azından.",
                        "Tekrar tekrar aynı hata. Tıpkı mesajlarına cevap vermediğin o kız gibi.",
                        "Bu geçişi ezberledin. Yanlış yapmayı.",
                        "Derin nefes. Sonra zıpla. Sırası önemli.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.ArenaSkipped, 0.8f, false, false, 0f,
                    new[]
                    {
                        "Dövüşmeden geçtin. Aura da seni geçti.",
                        "Kaçtın. Tanıdık bir his, değil mi?",
                        "Düşmanlar el sallıyor. Arkandan. Gülerek.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.SecretFound, 1f, true, false, 0f,
                    new[]
                    {
                        "Gizli köşeyi buldun. Keşke ödev teslim tarihlerini de böyle bulsan.",
                        "Sabunluğun üstünde enerji içeceği. Rüyan senden daha düzenli.",
                        "Merak ettin, eğildin, buldun. Hayatında bunu daha sık yap.",
                    },
                    null,
                    null),
                Set(AlterEgoEvent.ShowerShaft, 1f, true, true, 0f,
                    new[]
                    {
                        "Duş kabininde duvardan duvara sıçrıyorsun. Normal insanlar burada şarkı söyler.",
                        "Fayanslar kaygan. Ama senin özgüvenin kadar değil.",
                    },
                    null,
                    null),
            };
        }

        private static AlterEgoLineSet Set(AlterEgoEvent trigger, float chance, bool interrupt, bool onlyOnce, float minInterval,
            string[] calm, string[] uneasy, string[] panic)
        {
            return new AlterEgoLineSet
            {
                trigger = trigger,
                chance = chance,
                interrupt = interrupt,
                onlyOnce = onlyOnce,
                minInterval = minInterval,
                calm = calm ?? new string[0],
                uneasy = uneasy ?? new string[0],
                panic = panic ?? new string[0],
            };
        }
    }
}
