# Fever Dream: Bölüm 1 Kombo Dizileri ve Fiyat Listesi (Sprint 2, D4)

GDD 3.2.2.1 (zincir kuralları), 3.2.2.3 (Style Bonus), 4.1.2-4.1.4 (harcama, Aura Cost, Max Style Multiplier) için ilk
değerler. Fiyatlar D3'teki Aura değerlerine ve oyunun mevcut ekonomisine göre ölçeklendi. Hepsi ilk değerdir, denge
turunda (D6) ayarlanır.

## Kurallar (GDD)

- Dizi, girdilerin sabit sırasıdır: **L** hafif (Katana), **H** ağır (Devasa Kılıç), **O** Orak, **K** Zincirli Kama.
  Bölüm 1'de O ve K yoktur; Bölüm 1 dizileri yalnızca L ve H kullanır.
- Hiçbir dizi başka bir dizinin ön eki olamaz; ikisi her zaman bir adımda ayrışır. Başlangıç dizileri `L,L,L` ve
  `L,L,H` olduğu için yeni diziler ya `H` ile ya da `L,H` ile başlar.
- Satın alınan dizi tamamlanınca Style Bonus komboya eklenir. Kombo bitince Style Multiplier
  `min(1 + toplam Style Bonus, Max Style Multiplier)` olarak ödemeyi çarpar. Aynı dizinin art arda ikinci tamamlanışı
  bonus vermez; hasarla kopan komboda bonus kaybolur.
- Fiyat sabittir; satın alma kalıcıdır, iade yoktur.

## Ekonomi

| Kaynak | Aura |
| --- | --- |
| Bölüm 1, sade oynanış (bütün düşmanlar) | ~1650 |
| Bölüm 1, usta oynanış | ~3300 |
| Bölüm 1 yıldız eşikleri | 800 / 2000 / 3800 (D6) |
| Silahlar (mevcut mağaza) | Zincirli Kama 1200, Orak 2800, Devasa Kılıç 5000 |

Hedef: oyuncu Bölüm 1'in ilk yarısında ilk diziyi, bölüm sonunda ikinci ya da üçüncüyü alabilsin; dizilerle silahlar
arasında gerçek bir seçim olsun ("önce Kama mı, iki dizi mi?").

## Diziler

| # | Dizi | Girdi | Style Bonus | Aura Cost | Ne zaman alınabilir | Not |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | Temel Hafif Zincir | L, L, L | 0 | Başta açık | | GDD |
| 0 | Temel Ağır Zincir | L, L, H | 0 | Başta açık | | GDD |
| 1 | Çift Darbe | H, H | +0.20 | **300** | Arena A'dan sonra | En ucuz, ilk deneme |
| 2 | Kahve Molası | L, H, L | +0.25 | **600** | Bölüm ortası | Ağırdan sonra hafife dönüşü öğretir |
| 3 | Alarm Ertele | H, L, H | +0.30 | **900** | Bölüm sonu | |
| 4 | Mesai Sonu | H, L, L, H | +0.40 | **1400** | Bölüm 1'i usta bitirince | Kama ile aynı fiyat bandı |
| 5 | Pazartesi Sabahı | L, H, H, L | +0.50 | **2000** | Bölüm 2'de | Bölüm 1'den hedef olarak görünür |
| 6 | Fazla Mesai | L, H, H, H, L | +0.60 | **2800** | Bölüm 2-3'te | Orak ile aynı fiyat |

Ön ek kontrolü: `H,H` / `H,L,H` / `H,L,L,H` ikinci ya da üçüncü adımda ayrışır; `L,H,L` / `L,H,H,L` / `L,H,H,H,L`
üçüncü ya da dördüncü adımda ayrışır; hiçbiri `L,L,L` ya da `L,L,H` ile başlamaz.

**Max Style Multiplier: 2.0.** İlk iki dizi birlikte +0.45 verir; bölüm 1'in sonunda tipik bir kombo ×1.2-1.5 Style
Multiplier ile biter.

Hesap örneği: 200 Aura'lık bir kombo içinde Çift Darbe ve Kahve Molası tamamlanırsa Style Multiplier
1 + 0.20 + 0.25 = 1.45 → 290 Aura. Aynı kombo içinde Çift Darbe ikinci kez art arda tamamlanırsa bonus eklenmez.

## Bilinmesi gerekenler

- Oyunun şu anki dövüşü GDD'deki dizi sistemini kullanmıyor: her silahın kendi hafif zinciri (L, L, L), fırlatması (H)
  ve 3 hafiften sonra bitiricisi (L, L, L, H) var, Style Bonus yok. Diziler ve mağazası kodlanınca (dizi eşleştirici,
  Style Multiplier, kontrol noktası mağazası) bu tablo veri olarak girilir.
- GDD harcamayı kontrol noktalarında ister; oyundaki mağaza ana menüdedir. Dizilerin hangi menüde satılacağına
  ekip karar vermeli (öneri: silah mağazasının yanında "Kombolar" sekmesi).
- Fiyatlar bankanın bölüm bölüm birikmesine göre seçildi; bölüm tekrar oynanarak Aura kasılabildiği için ilk iki dizi
  bilerek ucuz.
