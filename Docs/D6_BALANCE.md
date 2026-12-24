# Fever Dream: Denge Turu (Sprint 2, D6)

Dayanak: Playtest 1 (D5). 5 kişi Bölüm 1'i bitirdi; dövüş kolay bulundu, düşman sayısının artırılması istendi.

## Düşmanlar

| Arena | `L_01_DreamHome` | `SB_L01_FurnitureIslands` | Aynı anda saldıran |
| --- | --- | --- | --- |
| A | 3 → **4 Piyade** | 3 → **4 Piyade** | 2 |
| B | 2 Piyade + 1 Kalkanlı → **4 + 2** | 2 + 1 → **4 + 2** | 2 → **3** |
| C | 2 Piyade + 1 Kalkanlı + 2 Palyaço → **4 + 2 + 2** | 2 + 1 + 2 → **4 + 1 + 2** | 2 → **3** |
| D | 3 Piyade + 1 Kalkanlı → **5 + 2** | 2 + 1 → **3 + 1** (küçük arena) | 2 → **3** |
| Toplam | 15 → **25** | 14 → **21** | |

İlk arena bilerek kolay kaldı. Düşman canı ve hasarı, kombo ve Aura kuralları ile mağaza fiyatları değişmedi: bunlar on
bölümün ortak değerleri, playtest ise yalnızca Bölüm 1'i kapsadı.

## Yıldız eşikleri

`SO_Level_01_DreamHome`: 600 / 1500 / 2800 → **800 / 2000 / 3800**. Düşman sayısına göre ölçeklenmiş bir tahmindir,
oyuncuyla doğrulanmadı. Yeni bölüm tasarımı aynı eşikleri kullanır.

## Kontrol

Play modunda otomatik oynayan bir bot (yavaş tepki, acemi ayarı) ile birer koşu:

| `L_01_DreamHome` | Önce | Sonra |
| --- | --- | --- |
| Alınan hasar, A / B / C / D | 12 / 48 / 68 / 40 | 12 / 56 / 90 / 164 |
| Arena süresi (sn), A / B / C / D | 9 / 13 / 22 / 15 | 10 / 23 / 33 / 43 |
| Ölüm | 0 | 1 (D) |

`SB_L01_FurnitureIslands`: hasar önce 36 / 32 / 36 / 156 (1 ölüm), sonra 36 / 44 / 76 / 76 (ölüm yok). B ve C zorlaştı, D'deki
fark şanstan; toplamda artış bu koşularda görünmedi. Tek koşu şansa bağlıdır: sonuç gerçek oyuncunun yaşayacağı zorluğu
ölçmez, yalnızca arenaların oynanıp temizlenebildiğini ve kaba yönü gösterir.

## Açık konular

- Arena D bir sonraki playtest'te özellikle izlenmeli: zorluk en çok orada arttı.
- Arenalarda kapı yok, oyuncu yeni düşmanların yanından koşup geçebilir.
- Playtest'in ikinci kararı (parkurun daha ayrıntılı tasarlanması) bu tura dahil değildir.
