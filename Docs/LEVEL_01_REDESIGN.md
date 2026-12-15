# Fever Dream: Bölüm 1 Yeniden Tasarımı, "Mobilya Adaları"

Sahne: `Scenes/Sandbox/SB_L01_FurnitureIslands`. Mevcut `L_01_DreamHome`'dan bağımsız, sıfırdan kurulmuş bir öneri.
Beğenilirse `Scenes/Levels/` altına `L_01_<Ad>` olarak taşınıp `SO_Level_01_DreamHome` ve build listesine bağlanır.

## Fikir

Jack'in dairesi gece yarısı dağılmış; dev mobilyalar mor rüya boşluğunda ada ada yüzüyor. Hedef yine tuvalet. Bölüm
GDD 7.2.2'deki sırayı izler: yatak odası → salon → mutfak → banyo kapısı. Yerleşimde **hiç düz küp yok**: zeminler
mobilyaların üst yüzeyleri, duvar koşusu yüzeyleri dolap kapıları ve uzatılmış bir buzdolabı. Her model ölçeğiyle
oynanarak yeni bir role sokuldu (masa → arena, posta kutuları → kayma engeli, dosya dolabı → çekmece merdiveni).

## Akış

| # | Ada (Section) | Model ve ölçek | Öğretilen / olay |
| --- | --- | --- | --- |
| 1 | Yatak adası (`Section_01_BedIsland`) | `BedroomSet` ×(2.4, 1, 2): 18×19 m yatak | Uyanış, yürü, zıpla (ipucu 1-2) |
| 2 | Çekmece merdiveni | `FilingCabinets` ×(1, 1, 1.2), 2.2 m boşluktan sonra 5 basamak (3.8→10.6 m) | Zıpla-tırman (ipucu 3) |
| 3 | Kanepe (`Section_02_LivingRoom`) | `GiantCouch` ×(1.2, 1, 2), oturak 6 m | 4.6 m aşağı atlayış, koş (ipucu 4), kontrol noktası 1 |
| 4 | Dolap kapıları | `ApartmentDoor` ×(1, 1.07, 1), 27 m duvar | 17 m boşlukta sağ duvar koşusu (ipucu 5) |
| 5 | Sehpa | `OfficeDesk` ×(2, 0.8, 1.5); ekranlar ortada siper | İniş, kontrol noktası 2 |
| 6 | Yüzen posta kutuları | `MailboxRow` ×(2.1, 0.6, 1), alt kenarı masanın 1.3 m üstünde | Kayma (ipucu 6) |
| 7 | Ayakkabılık | `MailboxRow` ×(1.5, 0.46, 2.5), 2.2 m yüksek | 2.8 m boşluk + kenara tırmanma, kontrol noktası 3 |
| 8 | Yemek masası, Arena A (`Section_03_Kitchen`) | `OfficeDesk` ×(2.4, 1, 2): 21×19 m; sandalyeler basamak | Saldırı, kaçınma (ipucu 8-9); 3 Piyade |
| 9 | Sonsuz buzdolabı | `GiantFridge` ×(1, 1.6, 5.5): 18.6 m uzun yan yüz | 17 m boşlukta duvar koşusu (ipucu 10), kontrol noktası 4 |
| 10 | Tezgâh koridoru | `KitchenCounter` ×(1.6, 1, 2.2), uzunlamasına; üst dolapların altı 1.9 m | Dar geçit, eğil (ipucu 11), kontrol noktası 5-6 |
| 11 | Çamaşır makinesi tarlası, Arena B | 6 × `WashingMachine` ×(2.5, 1, 2): 15×24 m; ortada dev buzdolabı sütunu | Havada kombo (ipucu 12); 2 Piyade + 1 Kalkanlı; enerji içeceği; **Zincirli Kama** |
| 12 | Kanca zinciri (`Section_04_Bathroom`) | 3 kanca noktası (10 m ara, 1.5 m yükselir), üstlerinde asılı dev tuvalet kâğıtları | Kanca zinciri (ipucu 13) |
| 13 | Lavabo adası, Arena C | `Sink` ×(2.2, 1, 4): 12×21 m tezgâh, sağda 7.5 m'lik fayans duvar ve "WC" aynası | 2 Piyade + 1 Kalkanlı + 2 Palyaço (sabunluk olarak küçültülmüş çamaşır makinelerinin üstünde); kontrol noktası 7, enerji içeceği |
| 14 | Banyo kapısı ve tuvalet | `BathroomDoor`, `CurtainRail`, `PF_Goal_DreamToilet` | Bölüm sonu |

Rotanın çevresinde, ulaşılamayan yükseklik ve uzaklıklarda eğik açılarla süzülen 16 parça dekor var
(`Section_05_DreamDebris`): kanepe, buzdolabı, çamaşır makineleri, yatak, merdiven, kapı duvarları, tezgâh, posta
kutuları, lavabo, çamaşır ipleri, perde, tuvalet kâğıdı, borular.

## Ölçüler (`LEVEL_BLOCKOUT.md`'ye göre)

- Aynı yükseklikteki boşluklar en fazla 2.8 m (rahat sınır 5 m). Aşağı atlayışlar 4.6-5.5 m ve 0.7-4.6 m düşüşlü.
- Tırmanmalar 1.3-2.2 m (otomatik tırmanma 0.9-2.4 m).
- Duvar koşuları 17 m boşluk, duvar kalkış zemininin 5 m altından en az 9 m üstüne uzanır, oyuncunun yolu duvara 0.6 m.
- Kayma engelinin altı 1.3 m (1.1-1.7 m aralığı); sağdaki 5 m'lik şeritte 9 m koşu payı var.
- Kanca: ilk nokta kalkıştan 10 m ileride ve 6 m yukarıda; iniş, son noktanın 6.5 m altında, 5-26 m ötesinde.
- Arenalar tek düz yüzeyde (masa, makine tarlası, tezgâh); düşmanlar kenarlardan düşmez, ortalar açık.

## Sayılar

11 düşman (8 Piyade, 2 Kalkanlı, 2 Palyaço; tipler sırayla tanıtılır), 7 kontrol noktası, 3 kanca noktası,
2 enerji içeceği, 1 Zincirli Kama, 13 ipucu. Rota ~225 m, yükseklik 3 m'den 10 m'ye çıkar.

## Açık konular

- Play'de konsol temiz, ama bölüm oynanarak baştan sona denenmedi: ilk playtest'te özellikle iki duvar koşusu, kayma
  şeridi ve kanca zinciri doğrulanmalı.
- Ölçeklenmiş modeller bazı yerlerde orantısız görünür (uzatılmış buzdolabı, basık posta kutuları); bilinçli bir rüya
  tuhaflığı olarak bırakıldı, sanatçı isterse özel modellerle değiştirilebilir.
- Sahne, `L_01_DreamHome`'un gökyüzü yansıma dokusunu kullanıyor; taşınırsa **Fever Dream > Setup > Bake Sky Reflection**
  çalıştırılmalı.
