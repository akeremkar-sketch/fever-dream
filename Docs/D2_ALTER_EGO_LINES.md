# Fever Dream: Alter Ego Replikleri ve Tetikleyiciler (Sprint 1, D2)

Konuşan: **Güvercin**, Jack'in alaycı iç sesi. Ton GDD 2.3 (absürt, sarkastik, kendini ciddiye almayan), hikâye GDD 6.1
(Jack ateşli, tuvaleti gelmiş, özgüveni düşük, anime sever, palyaçodan korkar; Aura kazandıkça Güvercin solar).
Replikler altyazıdır: kısa tutulur (ekranda 3.5 sn), tek cümle tercih edilir.

**Üç ton** (toplam Aura'ya göre, `SO_Aura_Default`): **Sakin** 0-599 alaycı ve tepeden bakar; **Tedirgin** 600-1499
iğnelemeye devam eder ama solduğunu fark eder; **Panik** 1500+ Jack'in parlamasından korkar.

Bölüm 1'de oyuncu çoğunlukla sakin tondadır; tedirgin ton bölüm sonuna doğru başlar, panik sonraki bölümler içindir.

## Tetikleyiciler

| Tetikleyici | Ne zaman | Kodda | Olasılık | Replik (sakin / tedirgin / panik) |
| --- | --- | --- | --- | --- |
| `LevelStart` | Bölüm başı, 1 sn sonra | Var | 1.0 | 6 / 1 / 1 |
| `CheckpointReached` | Kontrol noktasından geçiş | Var | 0.6 | 5 / 2 / 1 |
| `ComboSmall` | Kombo biter, 150 Aura altı | Var | 0.5 | 8 / 3 / 2 |
| `ComboBig` | Kombo biter, 150-399 Aura | Var | 1.0 | 6 / 3 / 2 |
| `ComboHuge` | Kombo biter, 400+ Aura | Var | 1.0 | 5 / 3 / 3 |
| `ComboBroken` | Hasar ile kombo kopar | Var | 0.8 | 6 / 2 / 2 |
| `FellIntoVoid` | Boşluğa düşüş | Var | 1.0 | 8 / 2 / 2 |
| `PlayerDied` | Can biter | Var | 1.0 | 6 / 2 / 2 |
| `PerfectDodge` | Son an kaçınma | Var | 1.0 | 5 / 2 / 1 |
| `EnemyKilled` | Düşman ölür | Var | 0.3 | 6 / 2 / 1 |
| `LevelComplete` | Tuvalete varış | Var | 1.0 | 3 / 1 / 1 |
| `FirstEnemySeen` | Bölümdeki ilk Piyade görüş alanına girer | **Öneri** | 1.0 | 3 |
| `FirstShieldSeen` | İlk Kalkanlı | **Öneri** | 1.0 | 3 |
| `FirstClownSeen` | İlk Palyaço | **Öneri** | 1.0 | 4 |
| `FirstWallRun` | Oyuncunun ilk duvar koşusu | **Öneri** | 1.0 | 4 |
| `FirstSlide` | İlk kayma (posta kutularının altı) | **Öneri** | 1.0 | 3 |
| `ChainSicklePickup` | Zincirli Kama alınır | **Öneri** | 1.0 | 3 |
| `FirstGrapple` | İlk kanca çekişi | **Öneri** | 1.0 | 3 |
| `EnergyDrink` | Enerji içeceği alınır | **Öneri** | 0.7 | 4 |
| `LowHealth` | Can %25'in altına iner | **Öneri** | 0.6 | 3 / 1 / 1 |
| `Idle` | Oyuncu 20 sn hareket etmez | **Öneri** | 1.0 | 5 |
| `RepeatedDeath` | Aynı kontrol noktasından 3. kez dönüş | **Öneri** | 1.0 | 5 |
| `ArenaSkipped` | Oyuncu düşmanları atlayıp arenadan çıkar | **Öneri** | 0.8 | 3 |
| `SecretFound` | Gizli sabunluk (veya başka gizli köşe) | **Öneri** | 1.0 | 3 |
| `ShowerShaft` | Duş kabini bacasına giriş | **Öneri** | 1.0 | 2 |

"Öneri" olanlar `AlterEgoEvent`'e yeni sayılarla (11, 12, ...) eklenir ve sahnede tetikleyici ister (Y3-3).

## Replikler

### LevelStart
- Sakin: Günaydın Jack. Rüyadasın, mesanen ise maalesef gerçek.
- Sakin: Yatağın uçuyor, tuvaletin kayıp. Tipik bir salı gecesi.
- Sakin: Ateşin 39, özgüvenin 3. Hadi bakalım kahraman.
- Sakin: Görev basit: tuvaleti bul. Senin için bile basit. Sanırım.
- Sakin: Ev dağılmış. Annen görse önce seni, sonra mobilyaları toplardı.
- Sakin: Takviye ilaçlarını kaç tane aldın? Dürüst ol. Mobilyalar uçuyor.
- Tedirgin: Yine sen. Bu sefer biraz... daha parlak mısın?
- Panik: Lütfen bu bölümde sakin ol. Rica ediyorum. Yalvarıyorum.

### CheckpointReached
- Sakin: Kaydedildi. Yüzündeki o ifade de dahil.
- Sakin: Kontrol noktası. Rahatlık alanın. Ama tuvalet değil.
- Sakin: Tebrikler, bir noktaya geldin. Hayatında ilk kez.
- Sakin: Burada ölürsen buradan başlarsın. Yani epey başlayacaksın.
- Sakin: Kaydettim. Ne olur ne olmaz. Seni tanıyorum.
- Tedirgin: Sen kaydedildin. Ben de kaydedilsem keşke.
- Tedirgin: Her kontrol noktasında biraz daha kendinden eminsin. Rahatsız edici.
- Panik: Bana da bir kontrol noktası koyun! Yok olmadan önce!

### ComboSmall
- Sakin: İki vuruş. Anime olsa bunun için üç bölüm harcarlardı.
- Sakin: Bu kombo değil, nezaket ziyareti.
- Sakin: Alarm saatine vurdun. Pazartesi'nin intikamı alındı. Biraz.
- Sakin: Aura mı kazandın, ter mi attın? Ayırt edemedim.
- Sakin: Büyük düşün Jack. Mesela üç vuruş.
- Sakin: Vay. Klavyeye vurur gibi vurdun. Aynı heyecanla.
- Sakin: Kılıç sallamak bu değil. Bu sinek kovalamak.
- Sakin: Kombo sayacı esnedi. Duydum.
- Tedirgin: Hmm. Fena değil. Bunu söylediğime pişman oldum bile.
- Tedirgin: Küçük ama düzenli. Bu beni rahatsız ediyor.
- Tedirgin: Az vuruyorsun ama sık. Plan mı yapıyorsun yoksa?
- Panik: Küçük kombo! Güzel! Daha da küçüğü yok mu?
- Panik: Evet, böyle kal. Vasat ol. Vasatlık güzeldir.

### ComboBig
- Sakin: Tamam, bu havalıydı. Kimseye söylemeyeceğim.
- Sakin: Kafanda açılış şarkısı çalıyor, değil mi? Ben de duyuyorum. Kapat.
- Sakin: Kılıcını sallıyorsun, egon da sallanıyor.
- Sakin: Bu yetenek nereden çıktı? Çekmecede mi saklıyordun?
- Sakin: Kendinle gurur duyma. Ben duymuyorum. Pek.
- Sakin: Bir an anime karakteri gibiydin. Sonra yine Jack oldun.
- Tedirgin: Bu Aura bana dokunuyor Jack. Kelimenin tam anlamıyla.
- Tedirgin: Sesim neden kısılıyor? Jack? Jack!
- Tedirgin: Bu kadar Aura sağlığa zararlı. Takviye gibi: doktor kontrolünde!
- Panik: Kanatlarım saydamlaşıyor! Bu bir rüya kuralı mı?!
- Panik: Yavaş ol. Benim için. Bir kez.

### ComboHuge
- Sakin: TAMAM! Anime kahramanısın. Poster isteyen var mı?
- Sakin: Mutfakta kılıç şovu. Komşular alkışlıyor. Ya da şikâyet ediyor.
- Sakin: Bu kombodan sonra tuvalete gerek kalmayabilir. Korkudan. Neyse.
- Sakin: Bu kadar vuruşu ders çalışırken yapsaydın mezun olmuştun.
- Sakin: Aura göstergesi ilk kez bir şey hissetti.
- Tedirgin: Bu kadar parlarsan beni kim hatırlayacak?
- Tedirgin: Aura göstergesi taştı. Ben de taşmak üzereyim.
- Tedirgin: Gölgem gidiyor Jack. Gölgemin gölgesi bile gidiyor.
- Panik: JACK! Ben senin iç sesinim! Beni susturma!
- Panik: Disk düşüyor! Aura fazla! İmdat!
- Panik: Dur! Daha tuvalete varmadık, beni şimdiden silme!

### ComboBroken
- Sakin: Darbe aldın, Aura gitti. Uyurken bile şanssızsın.
- Sakin: Kombo pencereden uçtu. Ben uçarım, kombo uçmaz.
- Sakin: Bütün o emek, tek bir alarm saatine kurban.
- Sakin: Hasar aldın. Aura da aldı başını gitti.
- Sakin: Saldırı geldiği belliydi. Alarm çalıyordu Jack. Alarm.
- Sakin: Kaçmak senin uzmanlık alanındı. Ne oldu?
- Tedirgin: Kaybettin. İçimden bir ses sevindi. O ses bendim.
- Tedirgin: Bu acıttı mı? Beni biraz rahatlattı.
- Panik: Teşekkürler, düşman! Bir nefes aldım!
- Panik: Güzel! Yani kötü! Ama bana iyi geldi!

### FellIntoVoid
- Sakin: Boşluğa düştün. Tuvalet aşağıda değil, kontrol ettim.
- Sakin: Yerçekimi bir, Jack sıfır.
- Sakin: Halıya basmadın, hiçliğe bastın. Klasik.
- Sakin: Mobilyalar yüzüyor. Sen yüzemiyorsun. Not aldım.
- Sakin: Düşerken bari çığlığı kahramanca at.
- Sakin: Atlamadan önce bakmak diye bir şey var. Duymuş muydun?
- Sakin: Boşluk seni sevdi. Tek seven o galiba.
- Sakin: Bu kadar düşen bir şey görmedim. Not ortalaman hariç.
- Tedirgin: Hiçliğe bakınca ben de sana baktım. Hoş değildi.
- Tedirgin: Düşerken bağırmadın. Gelişme var. Korkutucu bir gelişme.
- Panik: Aşağıda biri vardı. Sanırım bendim.
- Panik: Boşluk her seferinde bana daha yakın geliyor...

### PlayerDied
- Sakin: Öldün. Rüyada. Tuvaletsiz. Şiirsel.
- Sakin: Bir ofis çalışanı seni dövdü. Rüyada bile mesai.
- Sakin: Alarm saati kazandı. Her sabah olduğu gibi.
- Sakin: Klozet kapağıyla dövüldün. Bunu kimseye anlatma.
- Sakin: Turtayla ölmek. Mezar taşına ne yazacağız?
- Sakin: Tekrar dene. Bu sefer gözlerin açık.
- Tedirgin: Kalk hadi. Bensiz ölemezsin, değil mi?
- Tedirgin: Ölmen beni üzmedi. Bu da beni üzdü.
- Panik: Ölünce bir an eski hâlime döndüm. Ne güzeldi.
- Panik: Bir daha öl! Şaka şaka. Ama yani... düşün.

### PerfectDodge
- Sakin: Son anda! Neredeyse etkilendim.
- Sakin: Bu kaçışı sınavlardan mı öğrendin?
- Sakin: Kaçmakta ustasın Jack. Ömür boyu antrenman yaptın.
- Sakin: Matrix'i izledin, belli. Sonunu da izlesene bir ara.
- Sakin: Ağır çekim! Yine de hızlı değilsin, haberin olsun.
- Tedirgin: Bu refleksler nereden çıktı? Beni korkutuyorsun.
- Tedirgin: Eskiden sorumluluktan kaçardın. Şimdi saldırıdan kaçıyorsun. Gelişim.
- Panik: Çok hızlısın, sana yetişemiyorum!

### EnemyKilled
- Sakin: Bir mesai daha bitti.
- Sakin: Alarm sustu. Beş dakika daha uyuyabilir.
- Sakin: Kapak kapandı. (Kalkanlı)
- Sakin: Palyaço gitti. Korkun da gitti mi? Hayır, yüzünden görüyorum.
- Sakin: Yine biri istifa etti.
- Sakin: Bir kişi daha senin yüzünden işe geç kalacak.
- Tedirgin: Bir tane daha. Sayıyorum, bilmiş ol.
- Tedirgin: Hepsini yeneceksin, değil mi? Ya sonra?
- Panik: Onlar gidince ben de gidiyorum sanki.

### LevelComplete
- Sakin: Tuvalet! Gerçekten bulduk! ...Bu bir rüya, değil mi?
- Sakin: Bölüm bitti. Mesanen ayakta alkışlıyor.
- Sakin: Kapıyı kilitle. Bu sefer gerçekten.
- Tedirgin: Buldun. Ama ben neden bu kadar soluk görünüyorum?
- Panik: Tuvaleti buldun, ben neredeyse yokum. Sonraki bölümde görüşürüz. Belki.

### Öneri tetikleyiciler (kodda yok)

**FirstEnemySeen** (ilk Piyade)
- Alarm saatli bir ofis çalışanı. Senin geleceğin, haberin olsun.
- Bak, Pazartesi sabahı vücut bulmuş.
- Alarm çaldığında vurur. Yani sen hep geç kalırsın.

**FirstShieldSeen** (ilk Kalkanlı)
- Klozet kapağıyla kendini koruyor. Hijyen konusunda senden iyi.
- Önden vurma. Kapak kapalı. Devasa Kılıç'la aç.
- Tuvalet kapağı kalkan olmuş. Bu rüya senin, ben bir şey demiyorum.

**FirstClownSeen** (ilk Palyaço)
- Palyaço. Biliyorum, biliyorum. Nefes al Jack.
- Korkma, sadece turta atıyor. Yüzüne. Sürekli.
- Çocukken doğum günündeki palyaço buydu, değil mi? Hesaplaşma vakti.
- Kırmızı burun. Kocaman ayakkabılar. Ve senin titreyen dizlerin.

**FirstWallRun**
- Duvarda koşuyorsun. Fizik öğretmenin ağlıyor.
- Dolap kapısında koşmak. Kira kontratında böyle bir madde yoktu.
- Yerçekimi şikâyet etti. Dosyalandı.
- Bir anime sahnesi. Ama kötü çizilmiş.

**FirstSlide**
- Posta kutularının altından kaydın. Faturalar da böyle geçip gidiyor zaten.
- Kayarken bile utanç verici görünmeyi başardın.
- Pantolonun yırtılmadı umarım. Rüya da olsa.

**ChainSicklePickup**
- Zincirli Kama! Artık uzaktan da sakar olabilirsin.
- Kanca aldın. Lütfen tavana takılma.
- Silah zincirli, sen de bağımlı. Anime'ye.

**FirstGrapple**
- Tuvalet kâğıdına asılıyorsun. Bu rüya beni de yoruyor.
- Çekil, bırak, uç. Hayatın da böyle olsa keşke.
- Kancayı bırakmayı unutma. Bırakmak senin zayıf noktan.

**EnergyDrink**
- Enerji içeceği. Ateşin vardı, değil mi? Harika fikir.
- Kalbin ritim tutuyor. Rock ritmi.
- Kafein, şeker ve rüya. Doktorun bunu bilmesin.
- İçtin. Şimdi gözlerin dönüyor. Daha çok.

**LowHealth**
- Sakin: Canın azaldı. Ben de az kaldım, ama senden değil.
- Sakin: Kırmızı yanıp sönüyor. Yangın alarmı değil, sensin.
- Sakin: Biraz daha dayan. Tuvalet bekliyor. Mesane bekliyor.
- Tedirgin: Dikkat et! Yani... ölme. Galiba istemiyorum.
- Panik: Öl! Hayır, ölme! Kararsızım!

**Idle** (20 sn kıpırdamamak)
- Duruyor musun? Mesanen durmuyor.
- Rüyada bile ertelemeye devam. Saygı duyuyorum.
- Hey. Hâlâ burada mısın? Ben buradayım. Maalesef.
- Uyuyakaldın mı? Rüyada? İkinci kat rüya mı bu?
- Tuvalet kendi kendine gelmeyecek Jack.

**RepeatedDeath** (aynı yerden 3. dönüş)
- Aynı yerde üçüncü kez. Burası artık senin evin.
- İstersen ben deneyeyim. Kanatlarım var en azından.
- Tekrar tekrar aynı hata. Tıpkı mesajlarına cevap vermediğin o kız gibi.
- Bu geçişi ezberledin. Yanlış yapmayı.
- Derin nefes. Sonra zıpla. Sırası önemli.

**ArenaSkipped**
- Dövüşmeden geçtin. Aura da seni geçti.
- Kaçtın. Tanıdık bir his, değil mi?
- Düşmanlar el sallıyor. Arkandan. Gülerek.

**SecretFound** (gizli sabunluk)
- Gizli köşeyi buldun. Keşke ödev teslim tarihlerini de böyle bulsan.
- Sabunluğun üstünde enerji içeceği. Rüyan senden daha düzenli.
- Merak ettin, eğildin, buldun. Hayatında bunu daha sık yap.

**ShowerShaft**
- Duş kabininde duvardan duvara sıçrıyorsun. Normal insanlar burada şarkı söyler.
- Fayanslar kaygan. Ama senin özgüvenin kadar değil.

## Ayarlar (`SO_AlterEgo_*`)

- Satır süresi 3.5 sn, iki satır arası en az 2.5 sn; kesen (interrupt) tetikleyiciler: `LevelStart`, `ComboHuge`,
  `FellIntoVoid`, `PlayerDied`, `PerfectDodge`, `LevelComplete` ve "ilk" ile başlayan öneri tetikleyicileri.
- Aynı tetikleyicide aynı satır art arda gelmez (satır sırası karıştırılarak dolaşılır, Y3-3).
- Kombo eşikleri (`bigComboPoints` 150, `hugeComboPoints` 400) D3'teki Aura değerleriyle uyumludur: sade bir Piyade
  ~110, usta bir Piyade ~220 Aura verir.
- Replikler şimdilik Unity'ye işlenmedi: `SO_AlterEgo_Pigeon` bütün bölümlerde ortak; bölüme özel satırlar (bölüm
  başı ve sonu) için Bölüm 1'e ayrı bir `SO_AlterEgo_Ch1` açılması önerilir.
