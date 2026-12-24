# Fever Dream: Proje Yapısı ve Adlandırma

Bu belge proje yapısının **tek doğru kaynağıdır**. Bir şey oluşturmadan, taşımadan veya yeniden adlandırmadan önce
buraya bakın. Yapı değişirse bu belge aynı değişiklikte güncellenir. Kurallar `CLAUDE.md`'deki altın kurala dayanır:
editörü açan herkes aradığını kolayca bulabilmelidir.

## Klasörler

Projeye ait her şey `Assets/_Project/` altındadır. Dış paketler ve hazır asset'ler `Assets/ThirdParty/` altına girer.
`Assets/Settings/` Unity'nin URP ayarlarıdır ve yerinde kalır.

```
Assets/
  _Project/
    Art/
      Materials/            M_
        Palette/            modellerin ortak renk paleti (M_FD_...)
        Prototype/          blockout ve oynanış renk dili (M_Proto_...), modeli henüz olmayanların yer tutucuları
        World/              dünya yüzeyleri ve gökyüzü (M_World_..., M_Sky_...)
        VFX/                efekt ve çıkartma materyalleri (M_FX_...)
      Models/               SM_ (statik), SK_ (iskeletli)
        Characters/  Props/  Weapons/
      Textures/             T_ (T_FX_... efekt ve çıkartma dokusu, T_Env_<Sahne> o sahnenin gökyüzü yansıması)
      Animations/           A_ (klip), AC_ (animator controller)
      VFX/                  FX_ (parçacık prefab'ları)
      PostProcessing/       VP_ (volume profile)
      Shaders/              SH_
    Audio/
      Music/                MUS_
      SFX/                  SFX_
      VO/                   VO_
    Data/                   SO_ (ScriptableObject verileri)
      Player/  Combat/  Aura/  Enemies/  AlterEgo/  Progression/
    Input/                  IA_ (Input Actions)
    Prefabs/                PF_
      Characters/  Enemies/  Weapons/  Environment/  Gameplay/  UI/
    Scenes/
      Levels/               L_  (oynanabilir bölümler)
      Menus/                MENU_ (ana menü)
      Sandbox/              SB_ (deneme sahneleri, build'e girmez)
    Scripts/
      Runtime/              FeverDream.Runtime assembly
        Core/  Player/  Combat/  Aura/  Enemies/  AlterEgo/  UI/  VFX/  Progression/
      Editor/               FeverDream.Editor assembly
        Import/  Setup/
    UI/                     UI sprite ve fontları (UI_)
      Fonts/  Sprites/
  ThirdParty/
  Settings/                 URP (Unity'nin kendi ayarları)
Docs/                       GDD, yapı, plan ve blockout belgeleri (Assets dışında)
```

**Kurallar**
- `Assets/` kökünde ve `_Project/` kökünde dağınık dosya olmaz.
- `New Folder`, `Untitled`, `_copy`, `_old`, `Test2` gibi adlar bırakılmaz.
- Asset'ler her zaman Unity içinden (veya Unity MCP asset araçlarıyla) taşınır; `.meta` dosyası asset'iyle birlikte commit edilir.

## Asset adlandırma

`Önek_Alan_Ad_Varyant`, PascalCase, boşluksuz, Türkçe karaktersiz. Örnek: `PF_Enemy_ToiletLidShield`,
`M_Proto_WallRun`, `SO_Enemy_ClownThrower`, `L_01_DreamHome`.

Bölüm sahneleri oynanış sırasıyla numaralanır: `L_<NN>_<Ad>` (`L_01_DreamHome` … `L_10_LastToilet`). `L_TestArena` numarasızdır: bölüm
sırasının dışındaki düşman deneme arenası, bölüm listesinin altındaki düğmeden açılır. Menüler
sahneyi `SO_Level_<NN>_<Ad>` içindeki adla yükler; sahne yeniden adlandırılırsa o alan da güncellenir.

| Tür | Önek | Tür | Önek |
| --- | --- | --- | --- |
| Prefab | `PF_` | ScriptableObject verisi | `SO_` |
| Materyal | `M_` | Input Actions | `IA_` |
| Doku | `T_` | Volume profile | `VP_` |
| Statik model | `SM_` | İskeletli model | `SK_` |
| Animasyon klibi | `A_` | Animator controller | `AC_` |
| VFX | `FX_` | UI sprite | `UI_` |
| Ses efekti | `SFX_` | Seslendirme | `VO_` |
| Müzik | `MUS_` | Shader | `SH_` |
| Bölüm sahnesi | `L_` | Sandbox sahnesi | `SB_` |
| Menü sahnesi | `MENU_` | | |

Kod dosyaları önek almaz: dosya adı = sınıf adı (`PlayerMovement.cs`).

## Sahne hiyerarşisi

Her sahnede kök seviyede yalnızca şu grup nesneleri bulunur (transform'ları sıfırlanmış boş nesneler):

```
--- SETUP ---         ışık, global volume, sahne ayarları; oyuncusu olmayan sahnelerde (menü) kamera
--- ENVIRONMENT ---   bölüm geometrisi, bölüm bölüm alt gruplar (Section_01_Bedroom, ...)
--- GAMEPLAY ---      oyuncu, alter ego, kontrol noktaları, kanca noktaları, ölüm alanları, hedef
--- ENEMIES ---       arenalara göre gruplanmış düşmanlar (Arena_A, Arena_B, ...)
--- UI ---            HUD, duraklatma menüsü (PauseMenu) ve EventSystem
--- RUNTIME ---       yalnızca oyun sırasında kod tarafından oluşturulur (mermiler vb.)
```

- Bir bölüme ait ışıklar (`Light_Kitchen` gibi) o bölümün grubunda durur; `--- SETUP ---` yalnızca sahne geneli ışıkları
  (`Light_Moon`, `Light_Fill`), volume'u ve gerekirse kamerayı tutar.

- Sahne nesneleri önek almaz, açıklayıcı PascalCase ad ve gerekirse numara alır: `Wall_Corridor_Left`,
  `Prop_GiantFridge_01`, `Enemy_AlarmClockWorker_02`, `Light_Moon`, `Volume_Global`.
- `GameObject (1)`, `Cube (3)`, `Directional Light` gibi boşluklu varsayılan adlar bırakılmaz.
- `--- ENEMIES ---` altındaki her arena grubu bir `EnemyArena` bileşeni ve tetikleyici kutu taşır. Grubun transform'u
  orijinde kalır, kutunun `center` ve `size` değerleri arenayı kaplar. Düşmanlar bu kutudan çıkmaz ve yalnızca oyuncu
  içerideyken savaşır.
- Tekrar kullanılan her şey prefab'dır. Büyük bölümler ileride ekip paralel çalışabilsin diye additive alt sahnelere bölünür.

## Kod

- Namespace klasörle eşleşir: `FeverDream.Core`, `FeverDream.Player`, `FeverDream.Combat`, `FeverDream.Aura`,
  `FeverDream.Enemies`, `FeverDream.AlterEgo`, `FeverDream.UI`, `FeverDream.VFX`, editör araçları `FeverDream.EditorTools.*`
  (`FeverDream.Editor` kullanılmaz: Unity'nin `UnityEditor.Editor` türünü gölgeler).
- Dosya başına bir üst seviye tür; dosya adı = tür adı.
- Ayarlanabilir oynanış değerleri ScriptableObject'lerde (`Data/` altında) tutulur ki tasarımcılar koda dokunmadan ayar
  yapabilsin: `SO_PlayerMovement_Default`, `SO_PlayerCamera_Default`,
  `SO_PlayerCombat_Default` (can, kaçınma, hasar, yeniden doğma), `SO_Aura_Default`,
  `SO_Tsunagi_<Ad>` ve `SO_Motion_<Ad>` (silah başına), `SO_Enemy_*` (palyaço turtasının uçuşu dahil), `SO_AlterEgo_Pigeon`.
  Boss'un uçuş ve saldırı ritmi istisnadır: tek bir prefab'da kullanıldığı için `PF_Boss_AlterEgo` > `AlterEgoBoss`
  üzerindedir; canı ve hasarı `SO_Enemy_AlterEgo`'dadır.
  Prefab bileşenlerinde yalnızca referanslar ve görsel ayarlar (renkler, pozlar) kalır. Sahneye özgü ayarlar
  (`EnemyArena` üzerindeki saldırgan sınırı ve savaşı bırakma payı) sahnede durur.
- Bir ayar dosyası atanmamışsa bileşen konsola hata yazar ve kendini kapatır (sessiz `NullReference` yerine).
- Veri olarak kaydedilen enum'lara (ör. `AlterEgoEvent`) sabit sayı verilir; yeni değer yeni sayı alır, mevcutlar değişmez.
- Sahneler arası bağımlılık için `FindObjectOfType` yerine bilinen erişim noktaları kullanılır (`PlayerContext.Current`).

## Katmanlar (Layers)

| No | Ad | Kullanım |
| --- | --- | --- |
| 6 | Player | Oyuncu kapsülü |
| 7 | Enemy | Düşman gövdeleri (Tsunagi'nin vurduğu katman) |
| 8 | Environment | Yürünebilir ve parkur yapılabilir geometri (duvar koşusu, tutunma, görüş hattı) |
| 9 | GrapplePoint | Zincirli Kama kanca noktaları. Çarpıştırıcıları yoktur; hedefleme `GrapplePoint` listesiyle yapılır. Katman, ileride eklenecek tetikleyiciler için ayrılmıştır ve hiçbir katmanla çarpışmaz |
| 10 | Projectile | Düşman mermileri (yalnızca Player ve Environment ile çarpışır) |

Düşman arenalarının tetikleyici kutuları `Ignore Raycast` (2) katmanındadır. Katman adları ve çarpışma kuralları
**Fever Dream > Setup > Create Missing Data** tarafından da ayarlanır; araç her çalıştığında 9 ve 10 numaralı katmanların
çarpışma kurallarını yeniden yazar. Değiştirirseniz bu tabloyu ve `ProjectDataSetup.ConfigureLayers`'ı birlikte güncelleyin.

## Sanat içe aktarma

- Modeller `Art/Models/` altında türüne göre (`Characters/`, `Props/`, `Weapons/`) durur: statik olanlar `SM_`,
  iskeletli ve animasyonlu olanlar `SK_` önekiyle. Dosya adı oyundaki adı taşır (`SK_Enemy_AlarmClockWorker`), kaynak
  dosyanın adını (`Enemy_Piyade`) değil.
- `Scripts/Editor/Import/ModelImportRules.cs`, `Art/Models/` altına ilk kez giren her modeli aynı ayarlarla içe aktarır:
  kamera ve ışık yok, birim metre, eksen dönüşümü kalıcı, çarpıştırıcı yok. `SM_` modelleri animasyonsuz gelir. `SK_`
  modelleri Generic iskelet ve kendi avatarıyla gelir; dosyadaki her çekim (take) bir klip olur, adı Blender'ın
  `Rig|` önekinden arındırılır (`Piyade_Walk`), Idle/Walk/Run/Float/Fly klipleri döngüdedir. Klipler FBX'in içinde
  kalır; onları oynatan Animator Controller'lar `Art/Animations/AC_...` olarak durur. Dosyadaki `FD_X` adlı
  materyaller `Art/Materials/Palette/M_FD_X` ile değiştirilir; kitin bütün modelleri bu tek paleti paylaşır. Ayarlar
  yalnızca ilk içe aktarmada yazılır, sonra Inspector'da yapılan değişiklikler korunur.
- `Scripts/Editor/Import/ModelGeometryCuts.cs`, kitin modelde bıraktığı ama oyunda prefab'ın başka bir şeyle değiştirdiği
  parçaları her içe aktarmada modelden keser (model, mesh adı ve mesh uzayında bir kutu; kutunun içindeki üçgenler
  atılır). FBX dosyası değişmez, projede türetilmiş mesh tutulmaz. Model, `.meta` dosyasındaki GUID'iyle tanınır;
  Unity içinden taşınır ya da yeniden adlandırılırsa kesim çalışmaya devam eder. Listeye satır eklenince ya da kutu
  değişince `GetVersion` bir artırılır ki modeller herkeste yeniden içe aktarılsın. Sanatçı parçayı modelden
  kaldırınca içe aktarma "nothing left to cut" uyarısı verir; o zaman satır silinir.
- `Scripts/Editor/Import/ModelCoplanarFaces.cs`, aynı düzlemde üst üste binen farklı materyalli yüzeyleri her içe
  aktarmada ayırır: kit, detayı süslediği yüzeyin tam üstüne koyar (direkteki ışık şeritleri, tezgâhın koyu taban
  şeridi, katananın tsubası) ve iki yüzey aynı pikseller için çekişip tırtıklı titreşir. Düzlemde daha az yer kaplayan
  materyal 4 mm normali yönünde kaldırılır (detayın üstündeki detay 8 mm); bir mesh içinde de, aynı modelin parçaları
  arasında da çalışır. FBX değişmez. Kural değişince `GetVersion` artırılır.
- Sahnede de iki farklı materyalli yüzey aynı düzlemde bırakılmaz (zemin ile duvarın üst yüzü, çıkıntı ile kenar
  şeridi). Küçük olan 5 mm öne alınır; başka bir yüzey onu tamamen örtüyorsa 5 mm içeri çekilir. Aynı materyalli
  yüzeyler (iki duvarın köşede birleşen üstleri) sorun değildir: Forward+ ikisini aynı gölgelendirir.
- Kit modelleri -Z yönüne bakar. Karakter prefab'larında model 180° döndürülür (düşmanlar +Z'ye bakar); modelin kendi
  kök dönüşü korunur, üstüne eklenir.
- Dekor prefab'ları `Prefabs/Environment/PF_Prop_...` adını taşır: kök `Environment` katmanındadır, model görsel olarak
  durur, oynanışa giren yüzeyler `Collider_...` adlı kutu çarpıştırıcılardadır (çıkıntılar duvar koşusunu bozmasın diye).
  Çarpıştırıcı modelin görünen sınırını aşmaz; oyuncu görmediği bir şeye takılmamalıdır. Eğik bir kutunun ucu
  eğimine dik olduğu için ileri taşar: eğik kutu modelin içinde başlatılır, başlangıcı dik bir kutuyla kapatılır
  (`PF_Prop_StairRailing`'deki `Collider_RailPost` ve `Collider_RailStart` gibi). Modeldeki küçük bir boşluğu kapatan
  görsel parça `Patch_...` adını alır (`PF_Prop_BedroomSet` > `Patch_HeadboardGap`; `PF_Prop_StairRailing` >
  `Patch_RunnerEdges`: halı basamak kenarının üstünden kesilmeden geçsin diye her basamağa bir parça).
- `PF_Prop_StairRailing`'de `StairRailing_Posts` ve `StairRailing_Rail` 10 cm öne alınmıştır: ilk basamağın kenar
  çıtası baş direğin önünden geçmez, direğin içinde biter.
- `PF_Prop_BathroomDoor`'da kitin ışık parçası (`BathroomDoor_Light`) kapalıdır: opaktı ve kapının 1.4 m arkasında
  duruyordu. Yerine kapı hizasında `Glow_Doorway` ve zeminde `Glow_DoorwayFloor` vardır; ikisi de
  `Art/Materials/VFX/M_FX_DoorGlow` (saydam, toplamalı) kullanır: kapı parlar ama içerisi görünür.
- `SM_Char_AlterEgo` (diski kitten, güvercin kafası) ve `SM_Char_Jack` kit modellerinin yerine projede yapıldı. Kitin
  aynı adlı dosyalarıyla değiştirilmez; dünyaya bakan yüzleri kitteki gibi -Z yönündedir. Jack modeli
  şu an hiçbir sahnede kullanılmaz.
- **Güvercin kafası:** her yerde `Prefabs/Characters/PF_AlterEgo_Head` kullanılır (menü, `PF_AlterEgo_Pigeon`,
  `PF_Boss_AlterEgo`); model doğrudan konmaz. İskeleti yoktur: oynayan her parça (`AlterEgo_Neck` > `AlterEgo_Head` >
  `Jaw`, `EyeL/R`, `LidL/R`, `BrowL/R`, `Glasses`, `Crest`; ayrıca `FlameL/R`) ekleminden dönen ayrı bir nesnedir ve
  `AlterEgo/PigeonHeadAnimator` ile hareket eder. Model yenilenirse parça adları ve pivotlar korunur. Bileşen dışarıdan
  yönetilir: `AlterEgoCompanion` (konuşma), `AlterEgoBossFace` (öfke, sersemleme, darbe), `UI/MenuPigeonGaze` (menüde
  seçilen düğmeye bakış). `VFX/IdleHover` menüdeki güvercini süzdürür.
- Bütün bir odayı tek modelde getiren setler `SM_Area_<Ad>` / `PF_Area_<Ad>` adını taşır (`AptCorridor`, `Kitchen`,
  `MallAtrium`, `OfficeFloor`, `ToiletHall`). Setin zemini blockout zemininin 8 cm üstünde biter; sahnede kök, zemin
  yüksekliğinin 8 cm altına konur. Setin görüşü ya da geçişi kapatan duvarları `ModelGeometryCuts` ile kesilir. Mesh
  adları `Area_...` ile başlar, dosya adındaki `SM_` önekini taşımaz.
- Karakter modellerinin FBX kökünde 90°'lik bir X dönüşü vardır. Prefab'da bu dönüşün üstüne Y 180 eklenir, yerine
  yazılmaz; yoksa model yan yatar.
- Duvar paneli olan dekor (`PF_Prop_ApartmentDoor`) blockout duvarının içine değil önüne konur: panelin yüzü duvar
  yüzünün birkaç santim önünde durur, yoksa kapılar duvarın içinde kalır. Panelin ucu başka bir duvarın yüzeyiyle aynı
  düzlemde bırakılmaz (iki yüzey titreşir); uç, o duvarın içine sokulur.
- `PF_Prop_ApartmentDoor`'daki camgöbeği şerit yalnızca duvarda sürer. Kit'te kapı kanatlarının da kendi
  `M_FD_CyanGlow` yuvası vardı ve çizgi kapıların üstünden geçiyordu; prefab'da o yuva kanadın kendi rengiyle
  değiştirildi.
- `PF_Prop_BathroomMirror`'daki "WC →" yazısı ruj çıkartmasıdır: `Decal_Writing` (aynanın 4 mm önünde bir Quad,
  `Art/Materials/VFX/M_FX_MirrorWriting`, `Art/Textures/T_FX_MirrorWriting`). Kit yazıyı aynadan 5 cm çıkan kalın
  çubuklar olarak modellemişti; çubuk gibi duruyor ve çevresinde grenli bir gölge lekesi (SSAO) oluşuyordu. Çubuklar
  `ModelGeometryCuts` ile içe aktarmada kesilir. Çıkartma saydam olduğu için derinlik yazmaz, leke oluşmaz.
  Materyalin çizim sırası 2999'dur (Sorting Priority -1): opak aynanın üstünde durduğu için öteki saydamlardan
  (cam raf, zerrecikler) önce çizilir, rafın arkasından bakınca rafın önüne geçmez.
  Sanatçıya not: yazı modelden kaldırılmalı (`BathroomMirror_Clutter` içindeki `FD_Magenta` çubuklar).
- Kitin duvar panelleri (`TileWall`, `HospitalWall`, `ToiletMirror`, `ApartmentDoor`, `ShopWindow`) ve `Sink` önlerini
  modelin -Z yönüne verir. Sol duvara Y -90, sağ duvara Y 90 döndürülerek konur; panelin arka yüzü (yerel z 0.4) duvar
  yüzüne oturur. `MarketShelf` ise ürünlü yüzünü +Z'ye verir.
- Sanatçıya not: Blender'dan FBX alırken "Apply Transform" kapalı olsun. Açıkken bazı alt parçaların dönüşü iki kez
  uygulanıyor (`SM_Prop_ApartmentDoor`'daki kapılar, `SM_Prop_BathroomDoor`'daki havlu askısı); bu parçalar şimdilik
  prefab'da düzeltildi.
- Sanatçıya not: aynı düzlemde üst üste binen yüzeyler titreşir (z-fighting). `SM_Prop_BedroomSet`'in yatak başlığında
  bulut biçimli parçalarla arkalarındaki tahta aynı düzlemdeydi ve aralarında tırtıklı bir bant görünüyordu. Şimdilik bu
  modelin normalleri Unity'de yeniden hesaplanıyor (Model sekmesi: Normals = Calculate, Smoothing Angle = 45, Smoothing
  Source = From Angle): iki yüzey aynı ışığı aldığı için bant görünmüyor. Kalıcı çözüm modeldedir: parçalar tahtayla
  birleştirilmeli ya da birkaç milimetre öne alınmalı. Yeni bir modelde aynı bant görülürse önce modele bakılır.
  Aynı başlıkta ortadaki iki bulut parçasının arasında 11×14 cm'lik bir boşluk da var (arkası görünüyordu); prefab'da
  `Patch_HeadboardGap` ile kapatıldı, modelde de kapatılmalı.

## Dünya görseli

Rüya gecesi: mor-mavi tonlar, pembe ufuk, hilal ay. Yeni bir sahne aynı parçaları kullanır; en kolayı `L_01_DreamHome`'i
çoğaltmaktır.

- **Gökyüzü:** `Art/Materials/World/M_Sky_Dream` (`SH_Sky_Dream`, "FeverDream/Dream Sky"); Lighting > Environment >
  Skybox Material'a atanır. Renk geçişi, yıldızlar, bulutsu ve hilal ay shader'da üretilir, doku yoktur. Ay, sahnenin ana
  yönlü ışığının geldiği yönde çizilir: ayı taşımak için `Light_Moon` döndürülür, gölgeler kendiliğinden uyar.
- **Yüzeyler:** blockout küpleri `SH_WorldSurface` ("FeverDream/World Surface") kullanan materyalleri alır:
  `M_World_Floor` (dama zemin, hafif parlaklık), `M_World_Wall` (çizgili duvar kâğıdı), `M_World_WallRun` (parlayan
  camgöbeği çizgiler: üstünde koşulan duvar). Desen dünya konumundan hesaplanır: UV gerekmez, küp ölçeklenince desen
  uzamaz, ProBuilder şekillerinde de çalışır. Yüzey, en çok baktığı dünya eksenine göre izdüşürülür (kutu eşlemesi):
  eksenlere dik yüzeylerde ölçü tamdır, 45° döndürülmüş bir duvarda desen en fazla 1.4 kat uzar, eğri şekillerde
  izdüşüm ekseninin değiştiği yerde dikiş görünür. Aynı shader'dan yeni materyal türetilebilir (desen: yok, ızgara,
  dama, çizgi; boyut metre, açı derece). Shader yalnızca dünya uzayını kullanır: statik batching nesne uzayını yok
  ettiği için nesnenin kendi konumuna bağlı efekt eklenmez.
- **Işık:** `--- SETUP ---` altında `Light_Moon` (soğuk lavanta, yumuşak gölge) ve `Light_Fill` (pembe, gölgesiz dolgu,
  ayın karşı tarafından). Ortam ışığı Trilight (mavi-mor), sis üsteldir ve rengi ufka yakın mor-pembedir. Bölüm ışıkları
  (`Light_Kitchen` gibi) gölgesiz nokta ışıktır.
- **Yansımalar:** parlak yüzeyler (ayna, metal) gökyüzünü `Art/Textures/T_Env_<Sahne>.exr` dokusundan yansıtır
  (Lighting > Environment > Environment Reflections: Custom). Dokuyu **Fever Dream > Setup > Bake Sky Reflection** açık
  sahne için üretir ve sahneye atar. Gökyüzü materyali ya da `Light_Moon`'un yönü değişince yeniden çalıştırılır.
  `M_Sky_Dream` sahneler arasında ortaktır, doku ise sahneye özeldir: materyal değişince komut onu kullanan her
  sahnede (`L_01_DreamHome`, `MENU_Main`, çoğaltılan bölümler) ayrı ayrı çalıştırılır. Üretilen `T_Env_<Sahne>.exr` ve
  `.meta` dosyası sahneyle aynı commit'e girer. Çoğaltılan bir sahne, kendi dokusu üretilene kadar kaynağının dokusunu
  kullanır; sıfırdan kurulan bir sahnede komut çalıştırılmazsa yansımalarda Unity'nin varsayılan gündüz gökyüzü görünür.
- **Post-processing:** `Art/PostProcessing/VP_Dream` (bloom, vinyet, renk, split toning, hafif renk sapması, ACES).
  Değerler değişirse `ProjectDataSetup.CreateVolumeProfile` içindeki ilk değerler de güncellenir.
- **Zerrecikler:** `Art/VFX/FX_DreamMotes` (materyal `M_FX_Mote`, doku `T_FX_SoftDot`) havada süzülen ışık noktalarıdır.
  `PF_Player`'ın içindedir ve dünya uzayında simüle edilir (zerrecikler doğdukları yerde kalır). Doğma kutusu oyuncunun
  çevresinde 80 m'lik bir karedir: oyuncu nereye dönerse dönsün ve koşarken de çevresi dolu kalır. `AmbientParticles`
  bileşeni ışınlanmadan (yeniden doğma) sonra bulutu yeni yerde yeniden doldurur. Oyuncusu olmayan sahnelere (menü)
  elle konur.

## Arayüz stili

Arayüz manga/anime aksiyon stilindedir: eğik paneller, kalın koyu dış çizgi, sert ofset gölge, ekran tonu noktaları,
kombo için patlama, alter ego için konuşma balonu. Yeni bir ekran eklerken aynı parçalar kullanılır.

- **Yazı tipi:** başlık, düğme ve sayılar `UI/Fonts/UI_Font_Bangers` (Google Fonts, SIL OFL 1.1; lisans dosyası yanında).
  Türkçe harflerin hepsi var, ama yalnızca büyük harf çizer: Türkçe metin elle büyük harfle yazılır (`BİR`, `BEKLİYOR`),
  koddan gelen metin `TurkishText.Upper` (HUD'da `HudView.TurkishUpper`) ile i→İ, ı→I dönüşümünden geçer. Uzun cümleler (alter ego repliği)
  Unity'nin yerleşik yazı tipiyle kalır. Bangers satırları yerleşik yazı tipinden uzundur; metinlerde dikey taşma açıktır.
- **Yazı efekti:** Bangers metinleri `UiStickerOutline` kullanır (8-12 yöne eşit dış çizgi ve çizgili şeklin sert
  gölgesi). Unity'nin `Outline` bileşeni yalnızca dört köşegen kopya çizer ve kalın çizgide tırtıklı görünür; metinde
  kullanılmaz. Bileşen sırası: `UiGradient`, `UiSkew`, `UiStickerOutline`.
- **Sprite'lar (`UI/Sprites/`):**
  - Beyaz dolgu ve gömülü koyu çizgi; Image rengi yalnızca dolguyu boyar: `UI_Panel_Sticker` (panel ve düğme, 9-slice),
    `UI_SpeechBubble` (kuyruk sol altta, 9-slice), `UI_Burst` (kombo patlaması), `UI_Burst_Wide` (Aura plakasının
    arkasından taşan geniş patlama; büyük ödemede görünür), `UI_Crosshair`, `UI_GrappleMarker`.
  - Çizgisiz, boyanır: `UI_Bar_Chip` (can bölmesi, üstünde parlaklık bandı), `UI_Halftone` (soldan sağa sönen ekran tonu),
    `UI_Halftone_Corner` (sol alt köşeden dışa doğru sönen ekran tonu).
  - Renkleri gömülü ikonlar, Image rengi beyaz kalır: `UI_Icon_Heart`, `UI_Icon_Sparkle`.
- **Ekran tonu kuralı:** `UI_Halftone` yalnızca bir panelin içinde, panelle aynı eğimde ve kenarlarından içeride
  kullanılır. Ekran köşelerinde `UI_Halftone_Corner` kullanılır; kenarlara varmadan söner, dikdörtgen izi bırakmaz. Başka
  köşeler için ölçek -1 ile çevrilir (pivot ortada kalmalı, yoksa görüntü panelin dışına taşar). Bir kartın köşesinde
  kullanılacaksa kartın içine sığmayan kısmı kesilmelidir: ton, kartla aynı sprite ve eğimde, grafiği gizli bir `Mask`
  taşıyan `ToneClip` nesnesinin altına konur (`PF_ControlsPanel`'deki gibi). Kesilmeyen ton kartın dışında keskin bir
  kenarla biter.
- **Efekt bileşenleri (`Scripts/Runtime/UI/`):** `UiSkew` (eğim), `UiGradient` (dikey renk geçişi),
  `UiPunchOnChange` (izlediği metin değişince zıplatır), `UiIdleFloat` (yavaş süzülme; LayoutGroup içindeki öğelerde
  kullanılmaz, düzeni bozar), `UiPulse` (nabız ve dönme), `UiSegmentedBar` (bölmeli çubuk: değer düşünce sarsılır, azken
  yanıp söner), `UiStatBar` (mağaza kartındaki 5 üzerinden değer: çerçeveli yuvada ayrı bölmeler, dolu bölmeler
  silahın renginde, boşlar soluk), `UiMenuButton` (fareyle üstüne gelmek düğmeyi seçer; seçili düğme büyür ve işaretçisini gösterir).
  `UiPulse` ile `UiPunchOnChange` aynı nesnede birlikte kullanılmaz; ikisi de ölçeği yazar.
  `UiRollingCounter` (hane hane dönen sayaç: dönerken yalnızca değişen haneler parlar ve zıplar; haneler dönerken sabit
  ızgarada, dururken yazı tipinin kendi aralığında durur), `UiFlyInLabel` (yerinde belirip kısa bir an bekleyen, sonra
  hedefine uçup kaybolan etiket), `UiImpact` (tek seferlik vuruş: `Play` ile başlangıç pozuna atlar ve prefab'daki
  pozuna oturur; `CanvasGroup` verilirse çalınana kadar gizlidir, bekler ve söner; güç değeri vuruşu küçültür).
  `UiImpact` ölçeği ve dönüşü yazar; `UiPulse` ve `UiPunchOnChange` ile aynı nesnede kullanılmaz. `UiRollingCounter`
  hanelerinin, `UiFlyInLabel` kendi nesnesinin konumunu ve ölçeğini yazar; bu nesnelere başka hareket efekti konmaz.
  Üçü de tuvali (Canvas) kapalıyken bekler: oyun duraklayınca HUD gizlenir, yarım kalan animasyon menüden dönünce
  kaldığı yerden sürer. Uzun süren tek bir kare (takılma) animasyonu yutmaz; adım 0.1 sn ile sınırlıdır.
- **Aura sayacı (`PF_HUD` > `Aura`):** toplam tek bir metin değildir; `Total` altındaki `Digit_01` (birler) …
  `Digit_06` hanelerinde durur. Her hane tek karakterlik Bangers metnidir (`UiSkew`, `UiStickerOutline`); soldaki hane
  hiyerarşide önce gelir. Kombo ödenince "+N" plakanın altında belirir ve sayıya uçar, sayı ödemenin büyüklüğüne göre
  0.35-0.8 sn döner. Sayı oturduğu anda `HudView` iniş efektlerini ödemenin gücüyle çalar: sayı ve yıldız zıplar, ekran
  tonu pembe parlar (`ToneHeat`), yaklaşık 95 Aura'dan büyük ödemede plakanın arkasında patlama (`Burst`) görünür.
  Toplam yeni bir alter ego kademesine (600, 1500) ulaşınca "AURA" etiketinin üstüne pembe bir damga basılır
  (`TierStamp`; yazıları `HudView` üzerindeki "Aura Tier Callouts" listesindedir). Boştayken sayaçta hiçbir şey
  kıpırdamaz. Gizli duran efekt nesnelerinin (`Burst`, `ToneHeat`, `TierStamp`) `CanvasGroup` alfası prefab'da 1'dir;
  `UiImpact` oyun başlarken gizler.
- **Çift sert gölge:** Aura plakasında macenta gölgenin arkasında camgöbeği ikinci bir `Shadow` vardır. İkinci `Shadow`
  birincisiyle aynı mesafede (7, -7) olmalıdır: `Shadow` sprite'ın gömülü koyu çizgisini de kopyalar, daha kısa
  mesafede camgöbeği bu çizginin altında kalır ve görünmez.
- **Menü düğmeleri:** her zaman tek bir düğme vurguludur. Fare, klavye ve gamepad aynı seçimi paylaşır (`UiMenuButton`):
  - Fare bir düğmenin üstünde oynayınca o düğme seçilir. Menü duran imlecin altında açılırsa seçim değişmez.
  - Düğmelerde Highlighted rengi Normal ile aynıdır; vurguyu yalnızca seçim gösterir.
  - Sahnedeki `EventSystem`'de "Deselect On Background Click" kapalıdır; boşluğa tıklamak seçimi silmez.
  - UI Cancel (Esc, gamepad B) yalnızca seçili nesneye gider; `UiMenuButton` bunu üstündeki menüye iletir.
  - Bir sayfanın düğmesi, yerine geçtiği sayfadaki bir düğmeyle aynı yere konmaz: ikinci tıklama alttakine gider.
- **Kontrol listesi:** `Prefabs/UI/PF_ControlsPanel` tek kaynaktır; ana menü ve duraklatma menüsü aynı prefab'ı gösterir.
  Satırlar prefab'da elle düzenlenir ve `IA_Player` ile uyumlu tutulur. Oyun ekranında (HUD) kontrol listesi yoktur;
  bölümler hareketleri sırayla `TutorialHint` tetikleyicileriyle öğretir. İpuçlarındaki tuş adları bu listedeki gibidir.
- **Renkler:** mürekkep `#1F1238` (panel), erik `#5C339E` (düğme), pembe `#FF6BAD` (vurgu, can, seçili düğme), macenta
  `#D12485` (sert gölge), camgöbeği `#4DEBFF` (Aura, ikinci gölge), krem `#FAF2FF` (yazı), koyu `#120821` (dış çizgi).

- **Boss çubuğu (`PF_HUD` > `BossBar`, `HudBossBar`):** üst ortada isim etiketi ve 18 bölmeli can. Yalnızca
  `AlterEgoBoss.Engaged` ile `Disengaged` arasında görünür.

## İlerleme, bölümler ve silahlar

- **Kayıt:** `Progression/GameProgress` oyuncunun ilerlemesini JSON olarak `Application.persistentDataPath` altındaki
  `fever_dream_save.json` dosyasında tutar: cüzdandaki Aura Puanı, her bölümün en iyi Aura'sı, yıldızı ve süresi, satın
  alınan ve kuşanılan silah, alınan ve menüden kapatılan yetenekler. Sıfırlamak için dosya silinir (Windows: `%USERPROFILE%/AppData/LocalLow/DefaultCompany/FeverDream`).
- **Bölümler:** `Data/Progression/SO_Level_<NN>_<Ad>` (`LevelDefinition`): kayıt anahtarı (`id`, yayımlandıktan sonra
  değişmez), sahne adı, bölüm numarası, menü adı ve tanıtım cümlesi, renk, hedef mesajı ve 1-2-3 yıldız için gereken
  Aura. Oynanış sırası `SO_LevelCatalog`'dadır; bir bölüm, bir öncekini bir kez bitirince açılır.
- **Her bölüm sahnesinde** `--- GAMEPLAY ---` altında bir `LevelSession` (bölüm, katalog ve silah kataloğu bağlı) ve
  `--- UI ---` altında `PF_LevelResults` bulunur. `LevelSession` bölüm başında kuşanılan silahı verir, süreyi, öldürmeleri,
  en uzun komboyu ve düşüşleri sayar; hedefe varılınca Aura'yı yıldıza çevirip cüzdana ekler. Yeni bölüm sahnesi en
  kolay `L_01_DreamHome` çoğaltılıp bölüme özel içerik silinerek kurulur; build listesine eklenmeyi unutma.
- **Silahlar:** `Data/Progression/SO_Weapon_<Ad>` (`WeaponDefinition`): fiyat, hareket seti (`Data/Combat/SO_Tsunagi_<Ad>`),
  birinci şahıs görünümü (`Prefabs/Weapons/PF_Weapon_<Ad>`: `Model` ve uçta `TrailTip` iz; savuruşlar keskin tarafın
  görünümün -Y yönüne baktığı varsayımıyla yazılmıştır, model buna göre döndürülür; dururken başka açıda daha iyi
  duran silahın kökündeki `WeaponGrip` o açıyı verir: kancalı silahlar (`PF_Weapon_Orak`,
  `PF_Weapon_ZincirliKama`) aynı açıyla sağda dik durur, bıçakları içe döner; savuruş ve silaha bakma hareketleri yine takılış açısından çalışır), mağaza simgesi
  (`UI/Sprites/UI_Icon_Weapon_<Ad>`, modelden render edildi) ve 1-5 arası mağaza değerleri. Sıra `SO_WeaponCatalog`'dadır;
  ilki (Katana) baştan sahiptir. `TsunagiWeapon.Equip` formu ve görünümü değiştirir.
- **Yetenekler:** `Data/Progression/SO_Ability_<Ad>` (`AbilityDefinition`): hangi yeteneği açtığı (`PlayerAbility`, kayıt
  anahtarıdır; sayıları değişmez), ad, açıklama, tuş, kullanım cümlesi, fiyat, renk ve simge
  (`UI/Sprites/UI_Icon_Ability_<Ad>`). Sıra `SO_AbilityCatalog`'dadır. Alınan ve açık olan yetenekleri bölüm başında
  `LevelSession` oyuncuya verir; davranışları `PlayerMovement` ve `PlayerDodge` içinde, ayarları
  `SO_PlayerMovement_Default`'tadır. Yeni yetenek: `PlayerAbility`'ye bir değer, `LevelSession.GrantAbilities`'e bir satır,
  bir `SO_Ability_<Ad>`, katalogda bir sıra ve menüde bir `AbilityCard`.
- **Silah hareketleri:** her hareket setinin `motion` alanı `Data/Combat/SO_Motion_<Ad>` (`WeaponMotion`) dosyasını gösterir.
  Dosyada setin kullandığı her savuruş türü (`SwingType`) için bir hazırlık pozu ve vuruştan sonra geçilen pozlar, bir de
  silaha bakma (inceleme) anahtarları vardır. Pozlar kamera uzayındadır ve modelin takılış açısına göre yazılır. Bıçak
  kameraya doğru uzanırsa ucundan görünür ve kaybolur; bıçak ekranı çaprazlamasına kesmelidir. Silahlar birbirinden
  ayrışır: Katana hızlı yatay kesikler ve fırıldak gibi dönen bir gösteri; Devasa Kılıç ağır çapraz yarma, yere çakma,
  gösteride göz hizasında kaldırılıp yere saplanır; Orak geniş biçme yayları ve başın üstünde dönüş, gösteride kendi
  ekseninde döner; Zincirli Kama zincirle uzağa fırlatılıp geri sarılır, gösteride zincirinde fırıldak gibi döner.
  Setin kullandığı bir savuruş türü dosyada yoksa silah o hamlede kıpırdamaz ve konsola uyarı düşer.
- **Oynanış prefab'ları (`Prefabs/Gameplay/`):** `PF_Gate_Turnstile` ve `PF_Gate_SecurityBarrier` (`ArenaGate`): bağlı
  arenanın son düşmanı düşene kadar geçidi kapalı tutar, sonra kanatları açar veya şeritleri indirir. `PF_Goal_AuraElevator`:
  kapıları arena temizlenince açılan, içinde bölüm sonu tetikleyicisi olan asansör. `PF_Gate_DreamDoor`: setlerin
  kapı boşluğuna oturan enerji perdesi, aynı `ArenaGate` ile kalkar. `PF_Pickup_EnergyDrink`: canın %40'ını
  doldurur ve 12 sn boyunca kombo Aura'sını 1.5 ile çarpar. `PF_Pickup_ZincirliKama` (`ChainSicklePickup`): Zincirli Kama
  teslimi; sahnede durduğu sürece kanca kilitlidir, alınınca açılır, duyuru ve kanca ipucu çıkar. Ekrana kısa duyuru için
  `Core/GameMessages.Post`, hareket ipucu için `Core/GameHints.Show` (tuş ve metin; HUD'daki `HintPanel` gösterir).
- **Menü sayfaları (`MENU_Main`):** `LevelSelect` (`LevelSelectView`, beşerli iki sırada 10 `LevelCard`), `WeaponShop` (`WeaponShopView`,
  4 `WeaponCard`; kuşanılan silahın düğmesi koyu yazılı camgöbeğidir, satın al ve kuşan düğmeleri mor), `AbilityShop` (`AbilityShopView`,
  4 `AbilityCard`; alınan yeteneğin düğmesi onu açıp kapatır, açıkken aynı camgöbeği görünüm: `ActiveButtonStyle`), `Controls` (`PF_ControlsPanel`), `Credits` (`PF_CreditsPanel`, `CreditsPanel`: ekip, rol başına bir sütun;
  isimler prefab'daki metinlerdir), `Wallet` (`WalletLabel`, her sayfada sağ üstte). Kartlar `PF_PauseMenu`'deki kart, başlık ve düğme
  stilinden kopyalandı. HUD'da Aura sayacının altında `StarMeter` (`HudStarMeter`) bölümün yıldız ilerlemesini gösterir.

## Editör araçları

- **Fever Dream > Build > Windows Playtest** (`Scripts/Editor/Build/PlaytestBuild.cs`): build listesindeki sahneleri
  `Builds/FeverDream_Playtest/` altına derler (git'e girmez).
- `Scripts/Runtime/Playtest/`: yalnızca test için olanlar. `PlaytestCheats` (F1, 1000 Aura) ve `EnemyTestArena`.
- **Fever Dream > Setup > Create Missing Data** (`Scripts/Editor/Setup/ProjectDataSetup.cs`): katman adlarını ve çarpışma
  kurallarını, eksik `SO_` veri dosyalarını ilk değerleriyle ve `VP_Dream` volume profile'ını oluşturur. Var olan hiçbir
  asset'e, prefab'a veya sahneye dokunmaz. Katman adları yalnızca boşsa yazılır; başka bir ad kullanılıyorsa uyarır.
- **Fever Dream > Setup > Bake Sky Reflection** (`Scripts/Editor/Setup/SkyReflectionBaker.cs`): açık sahnenin
  gökyüzünü `Art/Textures/T_Env_<Sahne>.exr` küp dokusuna çizer ve sahnenin ortam yansıması yapar. Yalnızca gökyüzü
  çizilir; ışık haritası ya da başka bir şey üretilmez. Sonrasında sahne kaydedilir.
- Prefab'lar ve sahneler elle düzenlenir; artık kodla üretilmezler.
- Yeni bir sahne oynanabilir olunca build profile'ın sahne listesine eklenir. `MENU_Main` listede ilk sahnedir; menüler
  sahneleri adlarıyla yükler (`SceneFlow`). Her sahne değişimi `SceneTransition` ile kısa bir mor perdeden geçer (perde
  oyun sırasında kodla kurulur, sahnelere konmaz).

Bölüm blockout'u ProBuilder ile yapılır. Kurallar ve oyuncunun ölçüleri `Docs/LEVEL_BLOCKOUT.md`'dedir.
