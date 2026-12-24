# Fever Dream: İlk Sayısal Değerler (Sprint 1, D3)

GDD 4.1.4 ve 7.5 tablolarındaki `<var>` değerlerinin ilk hâli. Karar: GDD'nin Aura formülü (vuruş başına artan çarpan)
koda eklenmedi; oyunun mevcut Aura sistemi 5 bölümün yıldız eşikleri ve silah fiyatlarıyla birlikte ayarlı olduğu için
GDD değerleri **mevcut sistemin karşılıklarına eşlendi**. GDD'deki formül metni bu karşılıklara göre güncellenmelidir.
Tüm değerler ilk değerdir, playtest'te (D5, D6) ayarlanır.

## Aura (GDD 4.1.4)

| GDD değeri | Değer | Koddaki karşılığı | Not |
| --- | --- | --- | --- |
| Base Aura per Hit | **10** | Hamlenin `auraValue`'su (`SO_Tsunagi_Katana`: kesik 10, saplama 14, bitirici 20) | Katana hafif vuruşu taban; ağır ve özel hamleler daha değerli |
| Multiplier Step | **0.2** | `SO_Aura_Default.varietyPerUniqueMove` | GDD'de "her ek vuruşta"; oyunda "kombodaki her farklı hamlede" artar. Aynı tuşa basmak yerine çeşitliliği ödüllendirir |
| Max Combo Multiplier | **3.0** | `SO_Aura_Default.maxMultiplier` | 11 farklı hamle gerekir; Katana'nın 9 hamlesi ve son an kaçınma ile pratikte en fazla ×2.8 |
| Kombo süresi (Max Combo Hold Time) | **2.5 sn** | `SO_Aura_Default.comboTimeout` | Son isabetten sonra kombo bu sürede biter ve ödenir |
| En az vuruş | **2** | `SO_Aura_Default.minHitsToAward` | Tek vuruş Aura vermez (son an kaçınma hariç) |
| Ek puanlar | havada 4, fırlatma 10, bitirici 60, çakılma 15, öldürme 25, son an kaçınma 40 | `SO_Aura_Default` | GDD'de yok; mevcut sistemin parçası, korunuyor |
| Alter ego kademeleri | tedirgin 600, panik 1500 (toplam Aura) | `SO_Aura_Default` | Bölüm 1 sonunda tedirgin kademeye girilir |

Hesap örneği (bir Piyade):
- Sade oyuncu, 5 hafif vuruş: (10 + 10 + 14 + 10 + 10) + öldürme 25 = 79 puan, 3 farklı hamle → ×1.4 = **~110 Aura**.
- Usta oyuncu, 3 hafif + bitirici: (10 + 10 + 14 + 20) + bitirici 60 + öldürme 25 = 139 puan, 4 farklı hamle → ×1.6 =
  **~220 Aura**.

## Düşmanlar (vuruş sayısı)

| Düşman | Can | Katana hafif vuruşuyla | Devasa Kılıç ile | GDD hedefi |
| --- | --- | --- | --- | --- |
| Piyade (`SO_Enemy_AlarmClockWorker`) | 45 | **5 vuruş** (ya da 3 hafif + bitirici) | 2 vuruş | 4-6 hafif vuruş ✓ |
| Kalkanlı (`SO_Enemy_ToiletLidShield`) | 60 | **6 vuruş** (kalkan kırıldıktan sonra) | 3 vuruş | Piyade'den dayanıklı ✓ |
| Palyaço (`SO_Enemy_ClownThrower`) | 25 | **3 vuruş** | 1 vuruş | GDD'deki Uçan 1-2 vuruş; palyaço menzilli olduğu için 3 bırakıldı |

Can değerleri değişmedi: GDD aralıklarının içindeler.

## Seviye (GDD 7.5)

| GDD değeri | Değer | Not |
| --- | --- | --- |
| Enemies per Area | **8** | Arena başına en fazla (D6). Bölüm 1 arenaları 4-8; ilk arena 4 |
| Max Simultaneous Attackers | **2-3** | `EnemyArena` (sahnede). Bölüm 1: ilk arena 2, sonrakiler 3 (D6) |
| Checkpoints per Chapter | **10-15** | Kural: her arenadan önce ve sonra, her zor geçişten sonra. `L_01_DreamHome` 15, `SB_L01_FurnitureIslands` 11 |
| Max Distance Between Checkpoints | **60 sn** | Bölüm 1'de en uzun aralık ~25 sn (yaklaşık 35 m) |
| Aura Gate Position | Bölüm 1'de yok | GDD 4.2.3; Bölüm 2-4 için D3 kapsamı dışında |

## Yıldız eşikleri (Bölüm 1)

`SO_Level_01_DreamHome.starThresholds`: **350 / 900 / 1700 → 600 / 1500 / 2800**.

Bölüm 1 artık 15 düşman (10 Piyade, 3 Kalkanlı, 2 Palyaço) taşıyor; eski eşikler 9 düşmana göreydi. Sade oyuncunun
bütün düşmanları yenmesi ~1650 Aura (2 yıldız), usta oyuncunun ~3300 Aura (3 yıldız) eder; düşmanların üçte birini yenen
oyuncu 1 yıldız alır. Bölüm 2-5'in eşiklerine dokunulmadı.

D6'da düşman sayısı artınca eşikler **800 / 2000 / 3800** oldu; ayrıntı `Docs/D6_BALANCE.md`.

## Kapsam dışı

Style Bonus, Max Style Multiplier ve Aura Cost (kombo dizileri ve fiyatlar) D4'te belirlenir.
