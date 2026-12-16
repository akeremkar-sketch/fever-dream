# Fever Dream: Bölüm 1 (`L_01_DreamHome`) Yerleşimi

Bölüm 1, rüyadaki evin içinden geçen uzun, dar ve eşya dolu bir öğretici bölümdür. Önceki sürümün botla denenmiş ilk
yarısı (yatak odasından merdivenli hole kadar) korunmuş, ikinci yarı yeni mekanlarla ~240 m'den ~520 m'ye uzamıştır.
Ölçüler `LEVEL_BLOCKOUT.md`'deki "rahat" değerlere göredir. Yeni geçişler henüz Play'de baştan sona oynanmadı; ilk
playtest'te ölçüler doğrulanır.

## Tasarım ilkeleri

- **Ritim:** dar geçit (parkur, öğretim) → oda (dövüş veya keşif) → dar geçit. Her arenadan önce ve sonra, her zor
  geçişten sonra bir kontrol noktası.
- **Öğretim sırası (GDD 7.2.2):** önce tek tek hareketler (yürü, zıpla, koş, kay, wall run, tırman, saldır, kaçın, kanca,
  duvar sıçraması), ikinci yarıda birleşik geçişler (çift duvar koşusu, baca, kanca zinciri, labirent, raf tırmanışı).
- **Dövüş tercihtir (GDD 3.4.4):** arenalarda kapı yok; çıkışa savaşmadan da gidilir.
- **Zorluk artışı:** Piyade → Kalkanlı → Palyaço sırayla tanıtılır; son iki arena en kalabalık ve en dar olanlardır.
- **Sıkışıklık ve eşya:** eşyalar gerçeğin 4-5 katı; odaların kenarları ve köşeleri eşya ile dolu, rotalar ve duvar
  koşusu şeritleri boş. Arena ortaları açık kalır (düşmanlar yol bulmaz).

## Akış (yan kesit, oyuncu +Z yönünde ilerler)

```
y(m)
31                                                                                   raf ┌BANYO (hedef)
24                                         kanca zinciri ─ iniş ─ ÇAMAŞIRHANE ─ D ─ tırmanış┘
22                              ┌ÇOCUK─baca─ARENA C─balkon┘
15                  ┌merdiven─hol┘ (çift wall run)
 7        ┌ARENA B ┘
 0 YATAK─koridor─A─kanca─baca┘
   z: 0      60   100  140  190 216        282  321 333-363 368-388  388-440 440-470 470-498 498-518
```

## Alt mekanlar

| Section | Z / zemin y | İçerik |
| --- | --- | --- |
| `Section_01_Bedroom` | -6..20 / 0 | Yatak takımı, oyuncak sandığı, kitap yığını, dev çorap, oyuncak blokları, laptop. İpuçları: yürü, zıpla, koş |
| `Section_02_Parkour` | 20..66 / 0 | Kanepe altı kayma, 16 m boşlukta sağ duvar koşusu, 2.2 m tırmanma |
| `Section_03_Arena_A` (mutfak) | 66..98 / 0 | Tezgâh, buzdolabı, çamaşır makineleri, kasalar, mısır gevreği kutusu, kupa, çöp kovası |
| `Section_04_Parkour` | 98..141 / 0→7 | Kama teslimi, 2 kanca noktası, baca (duvar sıçraması) |
| `Section_05_Arena_B` (salon) | 141..181 / 7 | Kanepe, posta kutuları, çamaşır makineleri, oyuncak bloklar, lambader, kasalar, kumanda |
| `Section_06_StairHall` | 181..216 / 7→15.55 | Merdiven, daire kapıları (dinlenme) |
| `Section_07_KidsRoom` | 216..282 / 15.55 | 30 m boşlukta sağ→sol çift duvar koşusu (kitaplıklar), oyuncak kamyon, bloklar, boya kalemi; 4 m genişlik, 6 m baca ile Arena C'ye çıkış |
| `Section_08_Arena_C` (çatı katı) | 281..321 / 21.55 | Kanepe, buzdolabı, palyaço yükseltisi olarak çamaşır makineleri, eski TV, bavul, kasalar |
| `Section_09_Balcony` | 321..388 / 21.55→24.05 | Balkon, 3 noktalı kanca zinciri (10 m ara, 1.5 m yükselir), çamaşır ipleri, iniş platformu, saksılar |
| `Section_10_LaundryMaze` | 388..440 / 24.05 | İki sıra çamaşır makinesi (geçitler zıt uçlarda, 4 m koridor), asılı çamaşır altından kayma (1.3 m), 2.2 m kasa + 4.1 m makine duvarı tırmanışı, sepetler, deterjanlar, ütü masası |
| `Section_11_Arena_D` (kiler) | 440..470 / 24.05 | 18 m genişlikte dar arena: tezgâh, raf sütunları, mısır gevreği kutusu, kasalar, kavanoz |
| `Section_12_PantryClimb` | 470..498 / 24.05→30.65 | 6 m genişlikte koridor, üç 2.2 m'lik raf basamağı |
| `Section_13_Bathroom` | 498..518 / 30.65 | Banyo kapısı, ayna, duş perdesi, tuvalet (bölüm sonu) |

## Düşmanlar

| Arena | Boyut | Düşmanlar | Kurgu |
| --- | --- | --- | --- |
| A, mutfak | 24×32 | 3 Piyade | Önde 1 Piyade tek başına, 2'si arkada (tipi tanıtır) |
| B, salon | 26×40 | 2 Piyade + 1 Kalkanlı | Kalkanlı ilk kez, ortada; üstte kaçış için kanca noktası |
| C, çatı katı | 26×40 | 2 Piyade + 1 Kalkanlı + 2 Palyaço | Palyaçolar arkadaki çamaşır makinelerinin üstünde; üç tip birlikte |
| D, kiler | 18×30 | 3 Piyade + 1 Kalkanlı | Dar alan, raf sütunlarının arasında yakın dövüş |

Toplam 15 düşman (önceki sürümde 9). GDD 4.2.2 Bölüm 1'de yalnızca Piyade der; ekibin Bölüm 1'i üç tipi kullandığı
için tipler bölüm içinde sırayla tanıtılır.

## Eşya ve oynanış nesneleri

| Nesne | Adet | Yer |
| --- | --- | --- |
| `PF_Pickup_ZincirliKama` | 1 | z 102.6, ilk kanca noktasından önce |
| `PF_Pickup_EnergyDrink` | 4 | Arena B girişi, Arena C girişi ve ortası, Arena D girişi |
| `PF_GrapplePoint` | 7 | 2 Kama pratiği, Arena B ve C kaçış, 3 balkon zinciri |
| `PF_Checkpoint` | 15 | Her arenadan önce/sonra, her zor geçişten sonra (çocuk odası, balkon inişi, çamaşırhane, kiler tepesi) |
| `TutorialHint` | 13 | Yeni: `Hint_12_WallRunSwitch` (çift duvar koşusu), `Hint_13_GrappleChain` (kanca zinciri) |
| `KillVolume_Void` | 1 | y -15, z -145..535 |

## Açık konular

- Yeni geçişler (çift duvar koşusu, baca, kanca zinciri, makine duvarı, raf basamakları) ölçülere göre kuruldu ama
  oynanarak denenmedi.
- Yıldız eşikleri (`SO_Level_01_DreamHome`: 350 / 900 / 1700) düşman sayısı 9'dan 15'e çıktığı için gözden geçirilmeli.
- Eşyalar şimdilik renkli bloklar (`Prop_`), kitte modeli olmayanlar için yer tutucudur; modelciye liste olarak verilebilir.
