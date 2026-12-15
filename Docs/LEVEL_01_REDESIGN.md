# Fever Dream: Bölüm 1 Yeniden Tasarımı, "Mobilya Adaları"

Sahne: `Scenes/Sandbox/SB_L01_FurnitureIslands`. Mevcut `L_01_DreamHome`'dan bağımsız, sıfırdan kurulmuş bir öneri.
Beğenilirse `Scenes/Levels/` altına `L_01_<Ad>` olarak taşınıp `SO_Level_01_DreamHome` ve build listesine bağlanır.

## Fikir

Jack'in dairesi gece yarısı dağılmış; dev mobilyalar mor rüya boşluğunda ada ada yüzüyor. Hedef yine tuvalet. Sıra
GDD 7.2.2'yi izler: yatak odası → salon → koridor → mutfak → banyo. Yerleşimde **hiç düz küp yok**; her model ölçeğiyle
oynanarak yeni bir role sokuldu (dosya dolabı → çekmece merdiveni, posta kutuları → kayma engeli, buzdolabı → duvar
koşusu kanyonu, basık çamaşır makinesi → arena zemini).

- **Arenalar** düz, geniş ve engelsiz yüzeylerdir (21-25 m kenar). Kenarlarda yükselti yok, ortalarda siper yok.
- **Parkur** arenaların arasında uzun ve çeşitlidir; rota altı kez yön değiştirir (+Z, +X, +Z, -X, +Z, +X, +Z) ve
  3 m'den 21 m yüksekliğe çıkar.

## Rota (üstten)

```
                                          +Z
            (6) lavabo adası C ── tuvalet
                    ↑ yükselen taşlar
  makine arenası B ──── kanca zinciri ───────→ iniş ─→
          ↑ merdiven
          ↑ tezgâh koridoru
          ↑ buzdolabı kanyonu (sağ→sol)
  (3) misafir yatağı A ←──── koridor duvar koşusu ──── ayakkabılık
                                                         ↑ sehpa + posta kutusu kayması
                                                         ↑ dolap kapısı duvar koşusu
                                                         ↑ kanepe
  (1) yatak → çekmeceler → makine taşları ──────────────→┘
```

## Akış

| # | Bölüm | Model ve ölçek | Olay |
| --- | --- | --- | --- |
| 1 | Yatak (`Section_01_Bedroom`) | `BedroomSet` ×(2.4, 1, 2) | Uyanış: yürü, zıpla |
| 2 | Çekmece merdiveni | `FilingCabinets` ×(1, 1, 1.2), 5 basamak 3.8 → 10.6 m | Zıpla-tırman |
| 3 | Makine taşları (sağa dönüş) | 3 × `WashingMachine` ×(1, 0.5, 1), 3 m boşluk, her biri 1 m alçalır | Ada ada atla |
| 4 | Kanepe (`Section_02_LivingRoom`) | `GiantCouch` ×(1.2, 1, 2) | Koş; kontrol noktası |
| 5 | Dolap kapıları | `ApartmentDoor` ×(1, 1.07, 1) | 17 m boşlukta sağ duvar koşusu |
| 6 | Sehpa | `OfficeDesk` ×(2, 0.8, 1.5) + yüzen `MailboxRow` ×(2.1, 0.6, 1), alt kenar 1.3 m | Kayma; kontrol noktası |
| 7 | Ayakkabılık | `MailboxRow` ×(1.5, 0.46, 2.5), 2.2 m | Kenara tırmanma; kontrol noktası |
| 8 | Koridor (sola dönüş, `Section_03_GuestBed`) | `ApartmentDoor` ×(0.74, 1.07, 1) | 16 m boşlukta sağ duvar koşusu |
| 9 | **Arena A**, misafir yatağı | `BedroomSet` ×(3.2, 0.7, 2.6): 25×24 m düz yatak | 3 Piyade; enerji içeceği |
| 10 | Buzdolabı kanyonu (`Section_04_Kitchen`) | 2 × `GiantFridge` ×(1, 1.6, 5.5), yüzler arası 6 m | 32 m boşlukta sağ→sol çift duvar koşusu |
| 11 | Tezgâh koridoru | `KitchenCounter` ×(1.6, 1, 2.2), üst dolapların altı 1.9 m | Dar geçit, eğil; kontrol noktası |
| 12 | Dev merdiven | `StairRailing`, 8.5 m tırmanış | Kontrol noktası |
| 13 | **Arena B**, çamaşır makinesi kapağı | `WashingMachine` ×(8, 0.6, 6.5): 24×26 m düz | 2 Piyade + 1 Kalkanlı; enerji içeceği; **Zincirli Kama** |
| 14 | Kanca zinciri (sağa dönüş, `Section_05_GrappleChain`) | 3 kanca noktası (10 m ara, 1.5 m yükselir), asılı dev tuvalet kâğıtları; iniş adası `WashingMachine` ×(3, 0.6, 3) | Kanca zinciri; kontrol noktası |
| 15 | Yükselen taşlar | 3 × `WashingMachine` ×(1, 0.5, 1), her biri 0.9 m yükselir | Kontrol noktası |
| 16 | **Arena C**, lavabo (sola dönüş, `Section_06_Bathroom`) | `Sink` ×(2.4, 1, 7): 21×23 m düz tezgâh, sağda fayans duvar ve "WC" aynası | 2 Piyade + 1 Kalkanlı + 2 Palyaço (arka köşelerdeki sabunluklarda); enerji içeceği |
| 17 | Tuvalet adası | `WashingMachine` ×(3, 0.6, 3), `BathroomDoor`, `CurtainRail`, `PF_Goal_DreamToilet` | Bölüm sonu |

Rotanın iki yanında, ulaşılamayan yerlerde eğik açılarla süzülen 14 mobilya ve 5 asılı parça var
(`Section_07_DreamDebris`).

## Ölçüler (`LEVEL_BLOCKOUT.md`'ye göre)

- Atlayışlar 2.2-3.5 m (rahat sınır 5 m); taşlar 1 m alçalır ya da 0.9 m yükselir.
- Tırmanmalar 1.3-2.2 m (otomatik tırmanma 0.9-2.4 m).
- Duvar koşuları: 16-17 m'lik tekli boşluklar, kanyonda 6 m arayla karşılıklı iki 18.6 m'lik yüz. Duvarlar kalkış
  zemininin 5 m altından başlar, oyuncunun yolu yüze 0.6 m.
- Kayma engelinin altı 1.3 m; önünde 9 m koşu payı.
- Kanca: ilk nokta 10 m ileride ve 6 m yukarıda; iniş adası son noktanın 6.5 m altında, 5-14 m ötesinde.

## Sayılar

11 düşman (7 Piyade, 2 Kalkanlı, 2 Palyaço; tipler sırayla tanıtılır), 8 kontrol noktası, 3 kanca noktası,
3 enerji içeceği, 1 Zincirli Kama, 14 ipucu. Rota yaklaşık 330 m, kapladığı alan 103×218 m.

## Açık konular

- Play'de konsol temiz; bölüm oynanarak baştan sona denenmedi. İlk playtest'te özellikle buzdolabı kanyonu (çift duvar
  koşusu), koridor duvar koşusu ve kanca zinciri doğrulanmalı.
- Ölçeklenmiş modeller bazı yerlerde orantısız görünür (uzun buzdolapları, basık makineler); bilinçli bir rüya
  tuhaflığı olarak bırakıldı.
- Sahne, `L_01_DreamHome`'un gökyüzü yansıma dokusunu kullanıyor; taşınırsa **Fever Dream > Setup > Bake Sky Reflection**
  çalıştırılmalı.
