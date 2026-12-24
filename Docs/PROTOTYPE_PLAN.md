# Fever Dream: Prototip Planı (v0.4)

**Kanıtlanacak şey (GDD):** Parkur ve dövüş akıcı biçimde birleşiyor mu?

Bu prototip çekirdek mekanikleri oynanabilir hâle getirir. v0.1 yer tutucu geometriyle başladı; v0.2'de düşmanlar,
Katana, kontrol noktası, hedef tuvalet ve dekor için ilk sanat kiti (rüyadaki dev apartman) geldi ve bir ana menü ile
duraklatma menüsü eklendi. v0.3'te oyun beş bölüme, yıldızlara, kalıcı bir Aura cüzdanına ve silah mağazasına
kavuştu. v0.4'te ikinci sanat kitiyle beş bölüm daha, beş yeni düşman ve alter ego'yla final dövüşü geldi. Ses yok. Yapı baştan üretim temizliğindedir (bkz. `Docs/PROJECT_STRUCTURE.md`).

## Verilen kararlar

| Konu | Karar | Kaynak |
| --- | --- | --- |
| Kamera | Birinci şahıs | Proje sahibi |
| Parkur | Sprint, kayma, duvarda koşma, duvardan sıçrama, kenara tutunup tırmanma, Zincirli Kama kancası | Proje sahibi |
| Aura | Kombo boyunca birikir, kombo bitince toplu verilir, hasar/boşluk komboyu sıfırlar. Ekranda gösterilir, harcama yok | Proje sahibi + GDD 1.4 |
| Klasör yapısı | Tür bazlı, `_Project/` altında, önekli | Proje sahibi |
| Alter ego | Yalnızca altyazı (metin). Tonu toplam Aura'ya göre alaycı → tedirgin → panik | GDD 1.2 + tek sayfa özet |
| Bölümler | 10 lineer bölüm: Rüya Evi, Apartman, Ofis, Çarşı, Dev Tuvalet, Gece Mutfağı, Bitmeyen Koridor, Gece Mesaisi, Rüya AVM, Son Tuvalet; sırayla açılır | GDD 1.2 + proje sahibi (v0.4: 10 bölüm) |
| Yıldızlar | Bölümde kazanılan Aura üç eşikle 0-3 yıldıza çevrilir (GDD'deki "skor yok" kuralının yerine) | Proje sahibi (v0.3) |
| Aura harcama | Bölüm sonunda kazanılan Aura kalıcı cüzdana eklenir; ana menüdeki mağazada harcanır (kontrol noktası dükkânı yerine) | Proje sahibi (v0.3) |
| Silahlar | Tsunagi'nin Zincirli Kama, Orak ve Devasa Kılıç formları mağazadan alınır; bölüme kuşanılan form ile girilir | GDD (Tsunagi formları) + proje sahibi (v0.3) |
| Yetenekler | Bunny hop (CS tarzı) ve çift zıplama gibi hareket yetenekleri ana menüden Aura Puanı ile açılır; bölümler onlarsız da bitirilebilir | Proje sahibi (v0.4) |

## Varsayımlar (onay bekliyor, kolayca değiştirilebilir)

- **Üçüncü düşman tipi:** GDD iki tip sayıyor (alarm saatli ofis çalışanı, klozet kapaklı kalkan). Üçüncüsü palyaço
  korkusu motifinden **turta atan palyaço** (menzilli) olarak eklendi; oyuncuyu kanca ve parkurla mesafe kapatmaya zorlar.
- **Zincirli Kama:** GDD'de Aura ile açılıyor; prototipte Bölüm 1'de, ilk kanca noktasından önce yerden alınır (alma
  noktası, kilit açma, kısa mesaj ve kanca ipucu). Sonraki bölümlerde kanca baştan açıktır.
- **Tsunagi formları:** Bölüm içinde formlar arası geçiş (ve geçiş bonusu) henüz yok; oyuncu bölüme tek bir formla girer.
- **Aura ölçümü (GDD açık sorusu):** vuruş başına puan + hamle çeşitliliği çarpanı + havada vuruş, fırlatma, bitirici,
  öldürme ve son an kaçınma bonusları. Tüm değerler `SO_Aura_Default` üzerinden ayarlanır.
- **Alter ego finalde düşman (v0.4):** GDD'de alter ego oynanışı etkilemez ve finalde Jack ona dönüşür. Yeni kitteki
  roketli model için Bölüm 10'a bir boss dövüşü önerildi; dönüşüm sahnesi hâlâ yapılacak. Bölüm 1-9'da yalnızca konuşur.
- **Kenara tutunma:** Prototipte "tutun ve otomatik tırman" (mantle). Asılı kalma ve kenarda yan yürüme sonraki adım.

## Kontroller (klavye/fare, gamepad)

| Eylem | Klavye/Fare | Gamepad |
| --- | --- | --- |
| Hareket / Bakış | WASD / Fare | Sol çubuk / Sağ çubuk |
| Zıpla, duvardan sıçra | Space | A |
| Sprint | Sol Shift | Sol çubuk bas |
| Kay / Eğil | Sol Ctrl veya C | B |
| Hafif saldırı | Sol tık | X |
| Ağır saldırı (fırlatma, bitirici, havada çakılma) | Sağ tık | Y |
| Kaçınma (dash) | Q | RB |
| Zincirli Kama kancası | E | LB |
| Silahı incele (yalnızca gösteriş; basılı tutunca döngü) | Y | D-pad yukarı |
| Duraklat / menü | Esc | Start |
| Kontrol listesi (duraklatır) | F2 | Select |
| Playtest kısayolu: cüzdana 1000 Aura (`PlaytestCheats`, yayın sürümünde silinir) | F1 | yok |

## Sistemler

### Parkur (`PlayerMovement`, ayarlar `SO_PlayerMovement_Default`)
- CharacterController tabanlı durum makinesi: Yerde, Havada, Kayma, Duvar koşusu, Tırmanma, Kanca.
- Coyote time ve zıplama tamponu; havada momentum korunur (kayma, sıçrama ve kancadan gelen hız düşmez).
  Duvara çarpınca duvara doğru olan hız sıfırlanır (köşelere yapışma ve yerinde duvar koşusu olmaz).
- Kayma: sprint hızında eğil tuşu ile; alçak engellerin altından geçirir. İnişten hemen önce basılan veya inişe
  basılı tutularak gelinen kayma da çalışır. Yavaşken basılı tutmak eğilerek yürümektir.
- Duvar koşusu: havada, ileri basarken, yeterli hızla yan duvara değince. Süre sınırlı, hafif yerçekimi.
  Girişte küçük bir yukarı hız verilir; kenardan zıplamadan çıkılsa bile boşluk geçilir. Kenardan biraz geç
  (coyote süresi içinde) zıplanırsa oyuncu duvardan atılmaz, zamanında zıplamış gibi aynı yükselişi alır.
  Duvar koşusu bir iç köşeye girerse önde tırmanılacak kenar varsa tırmanır, yoksa duvarı bırakır (köşeye yapışmaz).
- Duvardan sıçrama: duvar koşusunda veya havada bir duvara değerken zıpla. Koşulan veya sıçranan duvar, yere
  basılana kadar tekrar kullanılamaz. Aynı yöne bakan duvarlar (yan yana bloklar) aynı duvar sayılır; bacada
  karşılıklı iki duvar arasında sıçranır.
- Kayma hızlandırması üst sınırlıdır (`slideMaxSpeed`); kayıp zıplayarak sınırsız hız kazanılmaz.
- Tırmanma: ileri basarken önündeki kenar 0.9-2.4 m yükseklikteyse yerden veya havadan otomatik tırmanır.
- Kanca: görüş alanındaki en uygun kanca noktası işaretlenir, E ile çekilir. Çekilirken başka bir noktaya bakıp
  tekrar E'ye basmak doğrudan o noktaya zincirler; başka nokta yokken E veya zıpla bırakır.
- Ölüm ve boşluk: seviyenin altındaki ölüm alanı (y≈-15) son kontrol noktasına döndürür. Ölünce 1.2 sn kontrol yoktur.
  Ölünce ayakta kalan düşmanlar başladıkları yere döner ve canları dolar; ölenler ölü kalır.

### Dövüş (`TsunagiWeapon`, veri `SO_Tsunagi_Katana`)
- Yer: hafif zincir (3 vuruş). Ağır = **Fırlatma** (düşmanı havaya kaldırır). 3 hafiften sonra ağır = **Bitirici**.
- Hava: hafif zincir (3 vuruş). Yalnızca **isabet eden** hava vuruşları oyuncuyu ve düşmanı havada tutar; boşa
  sallamak süzülme sağlamaz. Ağır = **Çakılma** (alan hasarı).
- Girdi tamponu, yerde kısa ileri atılma (lunge, metre cinsinden; havada yok), vuruş duraklaması (hit stop), kamera sarsıntısı.
- Vuruş yönü her zaman oyuncudan hedefe doğrudur (kalkanın önden bloğu ve geri itme gerçek konuma göre çalışır).
- **Kaçınma:** kısa dash, dokunulmazlık penceresi. Saldırı son anda (ilk 0.15 sn) savuşturulursa **son an kaçınma**:
  kısa ağır çekim ve Aura bonusu. Kaçınma ve hasar ayarları `SO_PlayerCombat_Default`, kamera ayarları `SO_PlayerCamera_Default`.
- **Silah inceleme:** Y (gamepad D-pad yukarı) ile kuşanılan silah kendine özgü bir gösteri yapar. Katana fırıldak gibi
  döner, dik yakalanır, iki yüzünü gösterir; Devasa Kılıç göz hizasına kaldırılıp yere saplanır; Orak kendi ekseninde
  döner; Zincirli Kama zincirinde fırıldak gibi döner. Yalnızca görseldir (`WeaponInspect`; pozlar ve süreler silahın
  `SO_Motion_<Ad>` dosyasındadır, saldırı savuruşlarıyla birlikte). Silahı tek bir bileşen (`WeaponSwingAnimator`) hareket ettirir;
  inceleme ona yalnızca poz verir. Saldırı, kaçınma, kanca, tırmanma, hasar ve ölüm incelemeyi anında keser, ilk
  saldırı gecikmez. Oyun duraklatılmışken başlamaz; sürerken tekrar Y'ye basmak yok sayılır. Tuş basılı tutulursa
  gösteri bitince baştan başlar (Counter-Strike'taki gibi döngü); tuş bırakılınca o tur tamamlanır ve biter. Kesilen
  inceleme tuş basılı kalsa da kendiliğinden geri gelmez, yeniden basmak gerekir.

### Aura (`ComboTracker`, `AuraWallet`, ayarlar `SO_Aura_Default`)
- Her başarılı vuruş komboyu uzatır; 2.5 sn vuruş olmazsa kombo biter ve puan çarpanla birlikte verilir.
- En az 2 vuruş gerekir; içinde son an kaçınma olan kombo vuruşsuz da ödenir.
- Bonuslar: havada vuruş, fırlatma, bitirici, çakılma, öldürme ve son an kaçınma.
- Hasar almak veya boşluğa düşmek komboyu bozar, biriken puan kaybolur. Hedefe varınca açık kombo hemen ödenir.
- HUD, en az vuruşa ulaşmamış komboda Aura vaat etmez ("en az 2 vuruş" yazar).
- Kombo sürerken boşluğa düşürülen düşman da öldürme bonusu verir.
- Çarpan, kullanılan farklı hamle sayısıyla artar ("nasıl öldürdüğün önemli").
- Turta kesmek oyuncuyu korur ama kombo vuruşu sayılmaz.

### Düşmanlar (`EnemyBase` ve alt sınıflar, veriler `Data/Enemies/`)
| Düşman | Davranış | Zayıf nokta |
| --- | --- | --- |
| Alarm Saatli Ofis Çalışanı | Yakın dövüş, saldırmadan önce "çalar" (kırmızı uyarı) | Çalarken vurulursa uzun süre sersemler |
| Klozet Kapaklı Kalkan | Önden gelen hafif vuruşları kapakla engeller | Önden ağır saldırı (fırlatma, bitirici, çakılma) kalkanı kırar; arkadan ve havadan hafif vuruşlar geçer |
| Turta Atan Palyaço | Mesafeyi korur, yan adımlar, turta fırlatır | Az canlı; turtalar kılıçla kesilebilir |
| Alışveriş Arabası (v0.4) | Şaha kalkar, arenayı boydan boya koşar | Duramaz: duvara çarparsa uzun süre sersemler |
| Robot Süpürge (v0.4) | Oyuncuyu kendine çeker, sonra atılır | Yana kaçmak ya da kaçınma çekimi keser; alçaktır, çakılma iyi işler |
| Tostçu (v0.4) | Uzaktan yelpaze gibi yanık tost atar | Yavaş doldurur; tostlar kesilebilir |
| Sabun (v0.4) | Kayarak geçer, arkasında kaygan köpük bırakır | Az canlı; köpükte tutunma düşer |
| Zımba (v0.4) | Oyuncunun durduğu yere sıçrar, inerken ısırır | Havada yön değiştiremez; yana çekilince açıkta kalır |
| Alter Ego (boss, v0.4) | Uçarak döner, Aura mermisi yelpazesi atar, sonra pike yapar. Can her üçte bir azalışta yelpaze genişler, bir pike eklenir | Pikelerden sonra motoru tekler ve alçakta kalır; havada üç isabet de tekletir |

- **Saldırı sırası:** Bir arenada aynı anda en fazla 2 düşman saldırı hazırlığında olabilir (`EnemyArena`
  üzerinde ayarlanır); diğerleri yaklaşıp bekler. Böylece oyuncu kalabalıkta da kombo kurabilir.
- **Arena:** Her düşman grubu (`Arena_A`, `Arena_B`) bir `EnemyArena` kutusudur. Düşmanlar oyuncu kutuya girince
  savaşa başlar, oyuncu kutunun 4 m yakınında kaldıkça savaşmayı sürdürür (kapı ağzından bedava vuruş yok), kutunun
  dışına yürümez. Vuruşla kutudan dışarı itilen düşman geri yürür.
- Düşmanlar kenardan düşmez (önlerinde zemin yoksa durur). Boşluğa düşen düşman yenilmiş sayılır.
- Düşmana özgü ayarlar (alarm saatinin sersemleme çarpanı, kalkanın kırılma süresi ve ön açısı, palyaçonun yan adım
  ve nişan öngörüsü) `EnemySettings` içindedir.
- **Animasyonlar:** Üç düşman iskeletli modelleriyle (`SK_Enemy_...`, kaynak `Enemy_Piyade/Kalkanli/Ucan`) gelir ve
  `Art/Animations/AC_Enemy_...` kontrolcüleriyle oynar. Yürüme/koşma (palyaçoda süzülme/uçma) gövdenin hızından
  karışır. Saldırı klibi, vuruş anı (`EnemyFeedback.attackStrikeTime`) saldırı hazırlığının sonuna, yani hasarın
  verildiği ana denk gelecek hızda oynar. Darbe, ölüm (palyaçoda balonun patlaması), kalkanın engellemesi ve kırılması
  ile palyaçonun havada düşüşü kendi kliplerini oynatır. Düşman yeniden yürümeye başlayınca saldırı, darbe ve engelleme
  klipleri yürümeye bırakır (yerde kaymasın diye). Ölüm klibi `deathHold` kadar oynar, sonra gövde küçülerek kaybolur.
  Kontrolcüleri `EnemyFeedback` sürer; kontrolcüde olmayan parametreler atlanır.

### Alter ego (`AlterEgoCommentator`, replikler `SO_AlterEgo_Pigeon`)
- Olaylara altyazıyla tepki: bölüm başı, küçük/büyük/dev kombo, kombo bozulması, boşluğa düşme, ölüm, son an kaçınma,
  düşman yenilmesi (boşluğa düşme dahil), kontrol noktası, bölüm sonu. Replikler toplam Aura arttıkça alaycıdan
  paniğe kayar. Bölüm bitince kombo replikleri bölüm sonu repliğinin üstüne konuşmaz.

- **Görünüş:** roketli diskin üstünde, güneş gözlüğü burnuna kaymış dev bir güvercin kafası (GDD 1.2). Kafasını gerçek
  güvercin gibi kesik kesik oynatır, göz kırpar, konuşurken gagası açılır, kayan gözlüğünü kafa atıp geri oturtur.
  Boss dövüşünde kaşlarını çatar, motoru tekleyince sersemler. Ana menüde oyuncuya ve seçilen düğmeye bakar.
- **Alter ego görünür (v0.4, `AlterEgoCompanion`):** konuşurken roketli diskiyle balonun yanına uçar, replik bitince
  gider. Çarpıştırıcısı yoktur. Bölüm 10'da kapalıdır; orada boss kendi replikleriyle konuşur (`SO_AlterEgo_Boss`).

### HUD (`HudView`, `PF_HUD`)
- Can çubuğu, nişangâh, kanca işaretçisi, kombo sayacı ve süre çubuğu, bekleyen Aura ve çarpan, toplam Aura,
  alter ego altyazısı, bölüm sonu mesajı. Kontrol listesi oyun ekranında yazmaz; menülerdedir.
- İpucu kartı (`HintPanel`, `HudHintPanel`): üst ortada camgöbeği tuş etiketi ve tek satır metin. Bölüm 1 hareketleri
  sırayla tanıtır: yürü, zıpla, koş, kay, duvarda koş, tırman, kombo ve fırlatma, kaçınma, kanca, duvardan sıçrama, havada
  çakılma, silah inceleme. Kart metne göre genişler, birkaç saniye sonra yukarı kayarak kaybolur.
- Görünüm manga/anime aksiyon stilindedir (bkz. `PROJECT_STRUCTURE.md`, "Arayüz stili"):
  - Can: atan bir kalp ve eğik çerçevede 10 bölme. Hasar alınca çubuk sarsılır, can %30'un altındayken bölmeler
    kırmızıya yanıp söner.
  - Aura: eğik plaka (macenta ve camgöbeği çift gölge), "AURA" etiketi, yıldız ve hane hane dönen sayı. Kombo ödenince
    "+N" sayıya uçar, sayı döner ve oturur; oturduğu anda sayı, yıldız ve ekran tonu ödemenin büyüklüğüyle orantılı
    tepki verir, büyük ödemede plakanın arkasında patlama çıkar. Toplam 600 ve 1500'e ulaşınca etiketin üstüne kademe
    damgası basılır ("ALEV ALDI!", "AURA TAŞTI!").
  - Kombo sayacı bir patlamanın üstünde her vuruşta zıplar; alter ego konuşma balonunda isim etiketiyle konuşur.
  - Nişangâh ve kanca işaretçisi çizilmiş ikonlardır; kanca işaretçisi hedefin üstünde döner.
- Oyun duraklayınca HUD gizlenir; menünün arkasından görünmez.

### Menüler (`MainMenuView`, `PauseMenuView`, `ControlsPanel`, `CreditsPanel`, `GamePause`, `SceneFlow`, `SceneTransition`)
- **Sahne geçişi:** her sahne değişiminde ekran 0.2 sn'de gece morusuna kararır, yeni sahne arkada yüklenir ve 0.35 sn'de
  açılır. Perde açıkken tıklamalar alttaki menüye geçmez.
- **Ana menü (`MENU_Main`):** Oyna, Silahlar, Kontroller, Emeği Geçenler, Çıkış. Emeği Geçenler kartı ekibi rolüne
  göre listeler (Game Design, Developer, 3D Art). Arkada kitten kurulmuş bir rüya odası: ortada dev tuvalet, sağ
  duvarda apartman kapıları. Build listesinde ilk sahnedir.
- **Duraklatma (`PF_PauseMenu`):** Esc / Start açar. Devam Et, Kontroller, Yeniden Başla, Ana Menü, Çıkış. Açıkken zaman
  durur (`TimeEffects` üzerinden, vuruş duraksamasıyla çakışmaz), imleç serbest kalır ve oyun girdisi yok sayılır. Devam
  ettiren tıklama veya gamepad A, aynı karede saldırı ya da zıplama olarak okunmaz.
- **Kontroller (`PF_ControlsPanel`):** iki menünün de gösterdiği tek kontrol listesi. Oyunda F2 menüyü doğrudan bu
  sayfada açar; oradan Geri, Esc ya da gamepad B oyuna döndürür. Menüden açıldıysa menüye döndürür.
- **Bölüm sonu:** tuvalete ulaştıktan 4 sn sonra aynı menü "Bölüm tamamlandı" başlığı ve toplam Aura ile, Devam Et
  olmadan açılır. Kendi açıldığı için ilk 0.5 sn girdi almaz: o anda yapılan saldırı tıklaması bir düğmeye basmaz.

## İlerleme (v0.3)

- **Yıldızlar:** her bölümün üç Aura eşiği `SO_Level_<NN>_<Ad>` içindedir (bölüm 1: 800 / 2000 / 3800, bölüm 5: 750 /
  1800 / 3200; düşman sayısıyla büyür, oynayarak ayarlanacak). HUD'da Aura sayacının altında kazanılan yıldızlar ve bir
  sonrakine kalan çubuk görünür.
- **Bölüm sonu:** hedefe varınca 2.5 sn sonra sonuç ekranı açılır: Aura sayarak dolar, yıldızlar tek tek yanar, rekor
  işaretlenir; süre, öldürme, en uzun kombo, düşüş sayısı ve cüzdana eklenen Aura yazar. Sonraki Bölüm, Tekrar, Ana Menü.
- **Cüzdan:** her bitiriş bölümün bütün Aura'sını cüzdana ekler (tekrar oynamak hem yıldız hem para kazandırır).
- **Mağaza (ana menü > Silahlar):** Katana (baştan), Zincirli Kama 1200, Orak 2800, Devasa Kılıç 5000 Aura. Alınan silah
  kuşanılır; sahip olunanlar arasında geçiş ücretsizdir.
- **Yetenekler (ana menü > Yetenekler):** alınan yetenek her bölümde çalışır, kartından ücretsiz açılıp kapatılır.
  Fiyatlar ilk değerdir, oynayarak ayarlanacak.

| Yetenek | Aura | Ne yapar |
| --- | --- | --- |
| Çift Zıplama | 1500 | Havada bir zıplama daha (+1.4 m), basılan yöne döner. Yere, duvar koşusuna veya kancaya geçince yenilenir |
| Bunny Hop | 3000 | Space basılıyken yere değer değmez yeniden zıplar, hız düşmez; düz sekiş 13 m/s'ye, havada A/D + fareyle dönüş (strafe) 18 m/s'ye kadar hızlandırır |
| Çift Atılma | 2000 | Kaçınmanın hemen ardından bekleme olmadan bir atılma daha |
| Duvar Ustası | 1800 | Duvar koşusu 1.6 kat uzun sürer (1.8 sn yerine ~2.9 sn) |

| Form | Karakter |
| --- | --- |
| Katana | Dengeli: 3'lü hafif zincir, fırlatma, bitirici, 3'lü hava zinciri |
| Zincirli Kama | 4.3-5.2 m menzil, hızlı 4'lü zincir, güçlü havalandırma; vuruş başına az hasar ve Aura |
| Orak | Geniş biçmeler grupları yakalar, 4'lü hava zinciri en çok Aura'yı verir |
| Devasa Kılıç | Yavaş, 2 vuruştan sonra bitirici; vuruş başına çok hasar ve Aura, 5.5 m'lik çakılma |

- **Enerji içeceği:** canın %40'ı ve 12 sn boyunca kombo Aura'sı x1.5.
- **Kapılar:** turnike, güvenlik bariyeri ve Aura asansörü arenanın son düşmanı düşünce açılır.

## Bölümler

| # | Sahne | Akış | Düşman |
| --- | --- | --- | --- |
| 1 | `L_01_DreamHome` | Aşağıdaki test seviyesi | 9 |
| 2 | `L_02_Apartment` | Lobi → 7 m baca, kayma, sol duvar koşusu → çamaşırhane arenası → ışık kuyusunda iki kanca → çıkıntılar → çatı salonu arenası → Aura asansörü | 11 |
| 3 | `L_03_Office` | Lobi arenası, turnike → dosya dolabı merdiveni → kablo kanalında iki kanca → toplantı odası camında duvar koşusu, kayma → açık ofis arenası, turnike → personel tuvaleti | 11 |
| 4 | `L_04_Downtown` | Vitrinli cadde → reyonlarda çift duvar koşusu → market arenası, güvenlik bariyeri → yürüyen merdiven → hastane yatağı adaları → koğuş arenası, bariyer → müşteri tuvaleti | 14 |
| 5 | `L_05_GiantToilet` | Fayanslı giriş → dev rulolar altında üç kanca → lavabo meydanı arenası → 8 m boru bacası, duvar koşusu → büyük banyo (son dövüş), bariyer → dev tuvalet | 17 |
| 6 | `L_06_NightKitchen` | Gider → tezgâhlar, kayma, kanca → dev mutfak arenası, pencere açılır → cephede duvar koşusu ve kanca → kiler arenası → Aura asansörü | 13 |
| 7 | `L_07_EndlessCorridor` | Lobi → 8 m baca → duvar koşusu → dar apartman koridorunda süpürgeler → çatıda üç kanca → çamaşırhane arenası → Aura asansörü | 16 |
| 8 | `L_08_NightShift` | Resepsiyon → dosya platformları → sağ-sol duvar koşusu → ofis arenası → baca, kayma, iki kanca → çatı arenası → Aura asansörü | 16 |
| 9 | `L_09_MallAtrium` | Vitrinler → basamaklar, kanca → AVM atriyumu arenası → reyonda araba pususu → tabelada duvar koşusu, kanca → yemek katı arenası → Aura asansörü | 18 |
| 10 | `L_10_LastToilet` | Üç kanca → sabunlu yıkama odası arenası → 8 m baca, çift duvar koşusu → alter ego dövüşü; tuvalet boss düşünce ortaya çıkar | 8 + boss |

## Test seviyesi: `L_01_DreamHome`

Tek seviye, her mekaniği sırayla öğretir. v0.2'de rüyadaki dev bir apartmana dönüştü: oyuncu fare boyunda, eşyalar
4-5 kat büyük. Seviye artık elle düzenlenir (kodla üretilmez).

1. **Yatak odası:** Jack dev yatağın üstünde uyanır. Pencerede perdeler.
2. **Parkur 1:** kanepe engelinin altından kayma → boşluk üstünde sağ duvarda koşma → 2.2 m'lik kenara tırmanma.
3. **Arena A (mutfak ve çamaşır köşesi):** 3 alarm saatli ofis çalışanı + 1 klozet kapaklı kalkan. Tezgâh, çamaşır
   makineleri, buzdolabı.
4. **Parkur 2:** Arena A çıkışındaki köprüde Zincirli Kama yerden alınır ve kanca açılır; çamaşır ipleri altındaki boşlukta iki kanca noktası → iniş platformu → duvardan sıçrama bacası ve
   tırmanma. Arena B, platformdan 6 m yukarıdadır: arka duvardan tek sıçrama yetmez, en az bir yan duvar sıçraması gerekir.
5. **Arena B (oturma odası):** 2 ofis çalışanı, 1 kalkan, çamaşır makinelerinin üstünde 2 palyaço; dev kanepe, posta
   kutuları; arenanın üstünde kanca noktası.
6. **Merdiven holü (yeni):** apartman kapıları, dev merdivenle 8.55 m yukarıdaki kata çıkış, sahanlıkta kontrol noktası.
   Üst katın altı duvarla kapalıdır (`Wall_StairHall_End`); üst kat, hole bakan korkuluksuz bir asma kattır.
7. **Banyo (yeni):** ışıklı banyo kapısı, ayna, duş perdesi ve hedef: rüyadaki dev tuvalet. Bölüm sonu mesajı, toplam
   Aura ve bölüm sonu menüsü.

Her parkur bölümünden sonra kontrol noktası var; boşluğa düşen oyuncu son kontrol noktasına döner. Hareketler ilk
gerektikleri yerden hemen önce ekranın üstündeki ipucu kartıyla tanıtılır (`TutorialHints`, 11 ipucu ve kama alma anı).

Görsel: rüya gecesi. Odaların tavanı yoktur; üstte yıldızlı mor gökyüzü, pembe ufuk ve hilal ay görünür (ay ana ışığın
yönündedir). Zemin dama desenli, duvarlar çizgili duvar kâğıdı, duvar koşusu yüzeyleri parlayan camgöbeği çizgilidir.
Havada ışık zerrecikleri süzülür. Ayrıntılar `Docs/PROJECT_STRUCTURE.md` > "Dünya görseli" bölümündedir.

## Adımlar

1. Belgeler: GDD kopyası, yapı belgesi, bu plan.
2. Klasör yapısı, katmanlar, Input Actions, şablon artıklarının temizlenmesi.
3. Oyuncu: girdi, kamera, hareket ve parkur.
4. Dövüş ve Aura: Tsunagi, kaçınma, kombo sayacı, Aura cüzdanı.
5. Düşmanlar, alter ego ve HUD.
6. Yer tutucu içerik üretimi ve test seviyesi; derleme ve oynanış kontrolü.

## Kapsam dışı (sonraki adımlar)

Bölüm içinde Tsunagi form geçişi ve geçiş bonusu, kombo ve yetenek satın alma, uçan palyaço düşmanı, Jack'in
animasyonları (`SM_Char_Jack` iskeletsizdir ve şu an hiçbir sahnede yoktur), ses ve
seslendirme, ayarlar menüsü, tuvalet arayışının hikâye akışı.

## Test durumu (v0.1)

Editörde Play modunda, girdi simülasyonu ve doğrudan çağrılarla doğrulananlar:

- Sprint → boşluk üstünde duvar koşusu → karşı zemine iniş → 2.2 m kenara tırmanma → Arena A'ya iniş; kontrol noktaları kaydediliyor.
- Kayma (sprint + Ctrl), Zincirli Kama ile ilk kanca noktasına çekilme ve bırakma.
- Boşluğa düşünce son kontrol noktasına dönüş, ölünce yeniden doğma.
- Tsunagi: hafif vuruş, Çakılma, fırlatma ve öldürme; vuruş komboya işleniyor.
- Kombo sonu Aura ödemesi (5 farklı hamle: 161 puan × 1.8 = 290 Aura), alter ego tepkisi.
- Son an kaçınma: hasar iptal, ağır çekim, +40 bonus, alter ego tepkisi.
- Düşman yapay zekası saldırıyor, saldırı sırası en fazla 2 saldırgana izin veriyor.

PR #1 incelemesinden sonra (v0.1.1) ayrıca doğrulananlar:

- Kenarda coyote içinde geç zıplama duvar koşusunu yükseltiyor, oyuncuyu duvardan atmıyor; normal duvar zıplaması
  çalışıyor ve aynı duvarı yere basılana kadar kilitliyor.
- İnişe Ctrl basılı tutularak gelindiğinde kayma başlıyor.
- Boşa sallanan hava saldırısı süzdürmüyor ve ileri atmıyor; yerde atılma uygulanıyor ve uzun karelerde mesafeyi aşmıyor.
- Kalkan: önden hafif vuruş bloklanıyor, arkadan geçiyor, Çakılma kalkanı kırıyor, kırıktan sonra önden vuruş işliyor.
- Arena: oyuncu dışarı çıkınca düşmanlar duruyor ve arenada kalıyor, saldırı sıraları boşalıyor.
- Ölüyken kontrol kapalı ve hedef tetiklenmiyor; yeniden doğunca kontrol geri geliyor.
- Hedefte açık kombo ödeniyor, bölüm sonu mesajı son toplamla kalıyor ve sonradan bozulmuyor.
- Yalnızca son an kaçınma içeren kombo ödeniyor (40 Aura); turta kesmek kombo vuruşu sayılmıyor.

Doğrulama turundan sonra (v0.1.2) ayrıca doğrulananlar:

- Bitişik ve aynı yöne bakan duvarlar tek duvar sayılıyor; bacadaki karşılıklı duvarlar ayrı sayılıyor.
- Kayma hızı 13.5'te sınırlanıyor; coyote içinde geç zıplama zamanında zıplamayla aynı yükselişi veriyor.
- Köşeye giren duvar koşusu, tırmanılacak kenar yoksa duvarı bırakıyor (yapışmıyor).
- Yerde atılma 60, 30 ve 5 FPS'te yazılan 0.4 m'yi veriyor.
- Arenadan itilen düşman geri yürüyor; kapı ağzındaki oyuncuyla düşmanlar savaşmayı sürdürüyor.
- Tek vuruşlu kombo HUD'da Aura vaat etmiyor ("en az 2 vuruş").

Henüz elle oynanarak denenmeyenler: fare ile nişan ve vuruş hissi, duvardan sıçrama bacası (yeni 6 m yükseklikte),
köşedeki duvar koşusundan kenara tırmanma, iki kanca noktasının zincirlenmesi, palyaço turtalarının gerçek isabeti,
genel denge ve zorluk.

## Test durumu (v0.2)

Play modunda doğrulananlar:

- Oyuncu yatağın üstünde başlıyor, yatağın ayak ucundan yere iniyor.
- Karakter denetleyicisi merdiveni sonuna kadar çıkıyor (8.55 m), sahanlıktan üst hole ve ışıklı kapıdan banyoya geçiyor.
- Duraklatma: zaman duruyor, imleç serbest kalıyor, ilk düğme seçili; Devam Et ile her şey geri geliyor ve devam
  ettiren kare oyun girdisi olarak okunmuyor.
- Tuvalete ulaşınca 4 sn sonra "Bölüm tamamlandı" menüsü açılıyor; Yeniden Başla seviyeyi temiz başlatıyor.
- Ana menü ↔ seviye geçişleri: zaman ve imleç her sahnede doğru durumda, kontroller sayfası açılıp kapanıyor.
- Yeni düşman modelleri: vuruş parlaması bütün malzeme yuvalarında çalışıp temizleniyor, kalkan kırılınca yana
  açılıyor, palyaçolar çamaşır makinelerinin üstünde kalıp turta atıyor, düşmanlar kovalıyor ve vuruyor.
- Arayüz gerçek oyun ekranından alınan görüntülerle kontrol edildi: HUD, duraklatma, kontroller, bölüm sonu, ana menü.
- Menü akışı: Esc açıp kapatıyor; F2 doğrudan kontrol listesini açıyor ve Geri oyuna döndürüyor; menüden açılan kontrol
  listesinden Geri/Esc menüye döndürüyor. Esc hem Duraklat hem UI Cancel olarak geldiğinde kare başına bir kez işleniyor.
- Menü açıldığında duran imleç seçimi değiştirmiyor, fare oynayınca altındaki düğme seçiliyor. Bölüm sonu menüsü kendi
  açıldığında 0.5 sn girdi almıyor.
- Oyun duraklayınca HUD gizleniyor; can çubuğu %25'te 2.5 bölme gösterip yanıp sönüyor.
- Rüya gecesi görseli gerçek oyun ekranından alınan görüntülerle kontrol edildi: yatak odası, duvar koşusu, iki arena,
  merdiven holü, banyo, ana menü. Ay ana ışığın yönünde duruyor, gölgeler ona uyuyor.
- Banyo aynası rüya gökyüzünü yansıtıyor (ortam yansıması `T_Env_L_01_DreamHome`).
- Zerrecikler: ışınlanma ve yeniden doğmadan sonra bulut yeni yerde hemen doluyor; parçacık sayısı sınırın altında
  kalıyor (yaklaşık 2700 / 3300).
- Kontroller kartındaki ekran tonu kartın içinde kesiliyor; keskin kenar kalmadı.
- Konsol temiz (hata ve uyarı yok).

Henüz elle oynanarak denenmeyenler: yeni dekorun parkur hissi (kanepe, tezgâh ve makinelerin üstüne çıkış), merdiven
holü ve banyo bölümlerinin akışı, menülerin gerçek klavye, fare ve gamepad ile gezilmesi (menü akışı kod üzerinden
tetiklenerek denendi), yeni ışıkta dövüşün okunabilirliği (düşmanların ve turtaların hareket halindeyken seçilmesi).

## Test durumu (v0.4)

Play modunda botla (sanal klavye ve fare) doğrulananlar:

- Bölüm 6-10 başlangıçtan hedefe kadar geçilebiliyor: zıplama, kayma, tırmanma, duvar koşusu, baca ve kanca zincirleri.
  Bu turda düşmanlar kodla düşürüldü, parkur gerçek girdiyle oynandı.
- Bölüm 6-9'un arenaları (Bölüm 9'daki reyon pususu dahil) ve Bölüm 10'un yıkama odası gerçek vuruşlarla ayrıca oynandı: beş yeni düşman kovalıyor,
  saldırıyor, hasar veriyor ve ölüyor. Palyaço, ortak `RangedEnemy` koduna taşındıktan sonra Bölüm 5'te de turta atıyor.
- Boss baştan sona yenildi. Oyuncu ölünce boss yerine dönüyor, canı doluyor, çubuğu gizleniyor. Tuvalet yalnızca boss
  düşünce görünüyor.
- Bölüm 5 artık "Sonraki Bölüm" gösteriyor, "Rüya Bitti" Bölüm 10'da. Eski kayıt dosyası bozulmadan Bölüm 6'yı açıyor.

Henüz denenmeyenler: insan eliyle denge ve zorluk (bot canı azalınca iyileşiyordu), yıldız eşikleri, gamepad ve
derlenmiş sürüm.

## Oynanış testi kontrol listesi

- [ ] Kanepenin altından kayarak geçilebiliyor.
- [ ] Boşluk, sağ duvarda koşarak geçilebiliyor; düşünce kontrol noktasına dönülüyor.
- [ ] 2.2 m'lik kenara tırmanılabiliyor.
- [ ] Arena A'da hafif zincir, fırlatma, havada kombo ve bitirici çalışıyor.
- [ ] Kalkanlı düşman önden hafif vuruşu engelliyor, ağır vuruşla kalkanı kırılıyor.
- [ ] İki kanca noktasıyla boşluk geçilebiliyor.
- [ ] Bacada duvardan sıçrayıp tırmanarak Arena B'ye çıkılabiliyor.
- [ ] Palyaço turtaları kaçınma ile savuşturulabiliyor veya kesilebiliyor; son an kaçınma ağır çekim veriyor.
- [ ] Y ile silah incelemesi oynuyor, Y basılı tutulunca döngüye giriyor; saldırı, kaçınma, kanca ve hasar onu anında
  kesiyor, ilk vuruş gecikmiyor.
- [ ] Kombo bitince Aura toplu ekleniyor, hasar alınca kombo bozuluyor.
- [ ] Alter ego olaylara tepki veriyor, Aura arttıkça tonu değişiyor.
- [ ] Tuvalete ulaşınca bölüm sonu mesajı çıkıyor.
- [ ] Sonuç ekranı yıldızları, rekoru ve cüzdana eklenen Aura'yı doğru gösteriyor; Sonraki Bölüm bir sonraki sahneyi açıyor.
- [ ] Ana menüde bitirilen bölümün yıldızları görünüyor, sonraki bölüm açılıyor.
- [ ] Mağazada yeterli Aura ile silah alınıyor ve kuşanılıyor; bölümde o silahla dövüşülüyor.
- [ ] Yetenekler sayfasında Aura ile yetenek alınıyor, kapatılıp açılıyor; bölümde çalışıyor.
- [ ] Turnike, bariyer ve asansör arena temizlenince açılıyor.
- [ ] Enerji içeceği canı dolduruyor ve Aura çarpanını gösteriyor.
- [ ] Bölüm 2-10 baştan sona oynanabiliyor.
- [ ] Araba duvara çarptırılabiliyor, süpürgenin çekimi ve köpüğün kayganlığı okunuyor.
- [ ] Alter ego dövüşünde pike ve "motor tekledi" anı anlaşılıyor, zorluk adil.
