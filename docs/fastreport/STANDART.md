# FastReport A4 Rapor Standardı (GamabelMVC) — v3.2

> Bu dosya standardın bağlayıcı tam metnidir. Kök dizindeki `FASTREPORT_A4_STANDART.md`, bu belgeye yönlendiren giriş noktasıdır.

> **Bağlayıcı olan bu dokümandaki kurallardır.** Kod ve FRX blokları, projede doğrulanmış uygulama yerine geçmeyen referans iskeletleridir; yeni rapora uyarlanmalı, derlenmeli ve FastReport Designer/PDF'de doğrulanmalıdır.
> Proje ve uygulanan rapor envanteri için [RAPOR_ENVANTERI.md./RAPOR_ENVANTERI.mdENVANTER.md, örnek kod ve test iskeletleri için [FASTREPORT_REFERANS_KOD.md./FASTREPORT_REFERANS_KOD.mdRAPOR_REHBERI.md, değişiklik geçmişi için [FASTREPORT_DEGISIKLIK_GECMISI.md./FASTREPORT_DEGISIKLIK_GECMISI.mdGECMIS.md dosyalarına bakın.

## 1. Bağlayıcı kurallar

1. Yeni rapor tasarımı `.frx` dosyasında yapılır; mevcut C# rapor yardımcıları kullanım yerleri doğrulanmadan silinmez veya topluca dönüştürülmez.
2. Sayfa boyutu A4'tür. Yön ve kullanılabilir alan, kenar boşlukları düşüldükten sonra hesaplanır.
3. İki yön de anlamlıysa ve iş gereksinimi destekliyorsa dikey/yatay şablon çifti oluşturulur. Tek yön yeterliyse ikinci şablon zorunlu değildir.
4. Önizleme ve PDF aynı `.frx` kaynağını kullanır. Nihai yerleşim PDF'de değerlendirilir.
5. Paket sürümü, `gamabelmvc.csproj` içindeki `FastReport.OpenSource.Web` sürümüyle aynı olmalıdır. Eski API kullanımları için [referans kod./FASTREPORT_REFERANS_KOD.md#4-paketler-ve-programcsRAPOR_REHBERI.md#4-paketler-ve-programcs bölümüne bakın.
6. Mevcut `Program.cs` FastReport kayıt/pipeline sırası, çalışan `.frx` dosyaları, route'lar ve yetki politikaları bu standart nedeniyle değiştirilmez.
7. Proje FastReport kullanır; yeni şablonlar `.frx` biçimindedir.
8. Rapor geliştirmeden önce mevcut `Rapor*` action'ları, view'lar ve `.frx` dosyaları envanterlenir. Aynı iş için ikinci, çakışan bir yol oluşturulmaz.
9. Her rapor aynı modülün mevcut yetkisini ve kayıt/birim kapsamını korur. Rol yetkisi ile kayıt kapsamı ayrı doğrulanır.
10. Şablonda kullanılan her `[Parametre]` Dictionary'de tanımlı olmalıdır. `ReferenceName` ve tablo adı da veri kaynağıyla birebir eşleşmelidir.
11. Yön parametresi verilmezse rapor tanımındaki `VarsayilanYon` kullanılır. Geçersiz yön ve raporun desteklemediği geçerli yön HTTP 400 ile, açıklayıcı ve desteklenen yönleri listeleyen mesajla reddedilir.
12. Hassas çıktıların HTTP yanıtı önbelleğe alınmaz. Sunucu tarafı rapor önbelleği hassas raporlarda varsayılan olarak kapalıdır.
13. Excel/HTML dahil her çıktı aynı yetki ve kayıt kapsamı kurallarına tabidir.
14. Derleme, test veya Designer/PDF doğrulaması yapılmadıysa tamamlanmış gibi sunulmaz; yapılmayan doğrulama özette belirtilir.

## 2. A4 ölçüleri, yön ve yerleşim

### 2.1 Ölçüler

| Özellik | Dikey | Yatay |
|---|---:|---:|
| Kağıt | 210 × 297 mm | 297 × 210 mm |
| 10 mm sol/sağ kenar boşluğuyla kullanılabilir genişlik | 190 mm / 718.2 px | 277 mm / 1047.06 px |
| PDF sayfa boyutu | yaklaşık 595 × 842 pt | yaklaşık 842 × 595 pt |

Yaklaşık dönüşüm `1 mm = 3.78 px`'tir. Genişlik `(kağıt eni - sol boşluk - sağ boşluk) × 3.78` ile hesaplanır. Gerçek Puantaj yatay şablonunda sol ve sağ boşluklar 10 mm'dir; kullanılabilir genişlik ve kolon toplamı 1047.06 px'tir. Ölçüler sabit varsayılmadan gerçek şablondan okunur.

### 2.2 Kolonlar

Kolon genişlikleri gerçek veri ve başlık uzunluklarına göre seçilir. Her nesne için `Left + Width` kullanılabilir genişliği aşamaz. Başlık (`Hdr*`) ve veri (`Col*`) nesnelerinin `Left` ve `Width` değerleri eşleşir. Uzun metinlerde `CanGrow`/`WordWrap` davranışı örnek veriyle doğrulanır. Kolon örnekleri ve doğrulama tablosu [referans kod./FASTREPORT_REFERANS_KOD.md#8-frx-örnekleri-ve-geometriRAPOR_REHBERI.md#8-frx-örnekleri-ve-geometri bölümündedir.

### 2.3 Yön seçimi ve hata davranışı

Kolonların toplam genişliği ile yön seçilir: dikey alana sığıyorsa dikey, yalnızca yatay alana sığıyorsa yatay, yataya da sığmıyorsa kolonlar azaltılır veya rapor bölünür. Kullanıcının seçtiği yön, şablonun gerçekten desteklediği yönlerden biri olmalıdır; taşma sessizce kabul edilmez.

- `yon == null` ise `RaporTanimi.VarsayilanYon` kullanılır.
- Tanınmayan değer HTTP 400 üretir.
- Tanınan ancak raporun `DesteklenenYonler` listesinde olmayan değer de HTTP 400 üretir; yanıt desteklenen yönleri açıkça söyler.

Controller ve tanım örnekleri [referans kod./FASTREPORT_REFERANS_KOD.md#5-yönlü-controller-akışıRAPOR_REHBERI.md#5-yönlü-controller-akışı bölümündedir.

## 8. FRX kuralları

1. A4 sayfa ölçüsü ve yönü açıkça belirtilir; şablon genişliği kullanılabilir alanı aşmaz.
2. Şablonun kullandığı her parametre Dictionary'de tanımlanır. Kullanılmayan, isteğe bağlı `BelgeNo`, QR ve logo temel şablona eklenmez.
3. Başlık her sayfada tekrarlanacaksa `PageHeaderBand`'de olur. Tablo kolon başlıkları veri bandıyla ilişkili `DataHeaderBand`'de ve gereken tekrar ayarıyla tanımlanır. İmza/sonuç alanı son sayfa düzeni için `ReportSummaryBand`'de değerlendirilir; ilgili FastReport özellikleri doğrulanmalıdır.
4. `ReportTitleBand` ve üç imzalı eski düzen yeni örneklerde kullanılmaz. Varsayılan imza düzeni Bölüm 10.5'teki iki parametreli imzadır.
5. `DataHeaderBand` ve `DataBand` nesne hiyerarşisi Designer'ın ürettiği FRX yapısıyla karşılaştırılmalıdır; doğrulanmış API davranışı gibi sunulmaz.
6. Sayı/tarih biçimi açık tanımlanır. Negatif sayı biçimi aynı değer türünü gösteren kolon ve toplam alanlarında tutarlı tutulur.
7. `DoublePass` yalnızca toplam sayfa gibi ikinci geçiş gerektiren alanlar varsa kullanılır ve gerçek PDF'de doğrulanır.
8. Şablon metadata'sında `ReportInfo.Version` ve `ReportInfo.Description` güncel tutulur.
9. Boş veri için, gerçek kayıt sayısını ayrı gösteren boş-veri satırı veya doğrulanmış boş durum bandı tasarlanır. PDF'de sıfır hazırlanmış sayfa ihtimali de sınanır.
10. Temel ve kurumsal varyantlar ayrılır: logo/belge no/QR ancak iş gereksinimi ve gerçek varlık/değer varsa kurumsal varyanta konur. Boş belge numarasıyla QR üretilmez.
11. 8.2/8.3 şablon örnekleri, parametre listeleri, hesaplanan kolon geometrileri ve QR/logo davranışı için [referans kod./FASTREPORT_REFERANS_KOD.md#8-frx-örnekleri-ve-geometriRAPOR_REHBERI.md#8-frx-örnekleri-ve-geometri bölümüne bakın.

### 8.1 Uygulanan şablon notları

Mevcut Mesai ve Puantaj şablonlarında kolon başlıkları `DataHeaderBand` içindedir; yeni standart örnekleri de bu yapıyı esas alır. Mevcut rapor düzenleri topluca değiştirilmez. FastReport Designer hiyerarşisi hakkında doğrulanması gereken teknik noktalar Bölüm 8.2'deki uyarı kutularındadır.

### 8.2 Dikey temel şablon

Dikey A4 örneğinin kullanılabilir genişliği 718.2 px'dir. Başlık `PageHeaderBand`'de, kolon başlıkları `DataHeaderBand`'de, veri satırları `DataBand`'de ve iki parametreli imza son sayfa özet bandındadır. `ReportTitleBand`, logo, belge no ve QR yoktur. FRX iskeleti [referans kod./FASTREPORT_REFERANS_KOD.md#82-dikey-temel-frxRAPOR_REHBERI.md#82-dikey-temel-frx bölümündedir.

### 8.3 Yatay temel şablon

Yatay A4 örneğinin kullanılabilir genişliği 1047.06 px'dir. 8.2 ile aynı band ve imza kuralları uygulanır; toplam kolon genişliği kullanılabilir alanı aşmaz. `ImzaBirimSorumlusu` ve `ImzaBelediyeBaskani` dahil kullanılan her parametre Dictionary'de tanımlıdır. FRX iskeleti [referans kod./FASTREPORT_REFERANS_KOD.md#83-yatay-temel-frxRAPOR_REHBERI.md#83-yatay-temel-frx bölümündedir.

### 8.4 Kolon geometri kontrolü

Her nesne ve başlık/veri eşleşmesi statik olarak kontrol edilir; `Left + Width` hesabı ve örnek şablonların ölçüm tablosu [referans kod./FASTREPORT_REFERANS_KOD.md#8-frx-örnekleri-ve-geometriRAPOR_REHBERI.md#8-frx-örnekleri-ve-geometri içindedir.

## 10.5 Başlık ve imza düzeni

- Kurum/rapor başlığı her sayfada tekrarlanacaksa `PageHeaderBand` kullanılır; `ReportTitleBand` kullanılmaz.
- Kolon başlıkları `DataHeaderBand`'de, veri bandına bağlı biçimde gösterilir.
- Varsayılan imza düzeni son sayfada iki imza alanıdır: `ImzaBirimSorumlusu` ve `ImzaBelediyeBaskani`. İsimler parametreyle verilir; bilinmiyorsa boş değer imza alanını kullanıcı adına doldurmaz.
- İmza `PageFooterBand`'e yerleştirilmez.
- İmza örneğinin koordinatları tek yerde, bu bölümün referans kodundaki ortak parçada tanımlanır; 8.2/8.3 örnekleri aynı geometriye atıf yapar.
- `ReportSummaryBand.KeepWithData` davranışı FastReport'un kullanılan sürümünde doğrulanmalıdır; kesin koşul gibi kabul edilmez.

> ⚠️ **DOĞRULA:** `ReportSummaryBand` için `KeepWithData` özelliğinin geçerliliği ve sayfa bölünmesi davranışı Designer ve PDF ile sınanmalıdır.

## 11. Türkçe, font ve Linux/Docker

| Konu | Kural |
|---|---|
| Dosya kodlaması | FRX UTF-8 |
| Font | Şablonda kullanılan fontu sunucu imajına kurun; Linux'ta bulunmayan font farklı satır kırılmasına yol açabilir. |
| Kültür | Türkçe dönüştürmede `CultureInfo.GetCultureInfo("tr-TR")` kullanın; `.frx` sayı/tarih biçimlerini de açıkça belirleyin. |
| Globalization | Docker/runtime'da `InvariantGlobalization` açıksa `tr-TR` kültür verisinin bulunup bulunmadığını kontrol edin. Türkçe büyük/küçük harf dönüşümünün bozulabileceği durumda üretim görüntüsünde test edin. |
| PDF kontrolü | `ÇÖŞĞÜİ çöşğüı`, uzun metin ve sayfa kırılımını Linux PDF çıktısında görsel kontrol edin. |

Docker font kurulumu, kültür kontrolü ve doğrulanması gereken PDF/font davranışları [referans kod./FASTREPORT_REFERANS_KOD.md#11-linux-font-ve-kültürRAPOR_REHBERI.md#11-linux-font-ve-kültür içindedir.

## 16. Rapor geliştirme akışı

1. Envanter ve mevcut `Rapor*` action/view/FRX çakışmalarını kontrol et ([RAPOR_ENVANTERI.md./RAPOR_ENVANTERI.mdENVANTER.md).
2. Raporlanacak alanları, tabloları, kayıt kapsamını ve modülün mevcut yetkisini belirle.
3. Gerçek kolon genişliklerine göre yönü ve tek/çift şablon ihtiyacını seç.
4. Veri kaynağı adı, kolonlar ve parametreleri FRX ile birebir eşleştir.
5. Temel FRX kuralları, boş veri, başlık/imza ve gerekiyorsa isteğe bağlı kurumsal öğeleri uygula.
6. Mevcut servis, paket, DI, route, middleware, çalışan FRX ve policy'leri koru; doküman güncellemesi bunlarda değişiklik talimatı değildir.
7. Her çıktı türünde aynı yetki ve veri kapsamını uygula; hassas yanıtlarda `no-store` kullan.
8. Statik kontrolleri ve mevcut hedefli testleri çalıştır; derlemeyi ve FastReport Designer/PDF görünümünü doğrula. Yapılamayan doğrulamayı raporla.
9. Çıktı değişikliği varsa eski bağlantıları, yetkiyi, arşiv/saklama ihtiyacını ve kullanıcı davranışını ayrıca değerlendir.

Kod örnekleri, test stratejisi ve servis/controller iskeletleri [FASTREPORT_REFERANS_KOD.md./FASTREPORT_REFERANS_KOD.mdRAPOR_REHBERI.md içindedir.

## 17. Birleşik doğrulama listesi

Bu tek liste önceki standart, gerçek uygulama ve yeni rapor kontrol listelerindeki kontrolleri birleştirir.

| # | Kontrol | Beklenen |
|---:|---|---|
| 1 | Envanter/çakışma | Mevcut action, view, route, FRX ve butonlar saptanmış; geriye dönük davranış korunmuş |
| 2 | A4 ve yön | Kağıt ölçüsü A4; istenen yön destekleniyor; kullanılabilir alan gerçek kenar boşluklarıyla hesaplanmış |
| 3 | Şablon kaynakları | Önizleme/PDF aynı FRX'ten; `ReferenceName`/tablo ve kolon adları birebir eşleşiyor |
| 4 | Parametreler | Her `[Parametre]` Dictionary'de var; gerekli değerler sağlanıyor |
| 5 | FRX geometrisi | Band/nesneler kullanılabilir alan içinde; `Hdr*` ve `Col*` Left/Width eşit |
| 6 | Band davranışı | Başlık/kolon başlıkları istenen sayfalarda; son sayfa özet/imza düzeni PDF'de doğrulanmış |
| 7 | Boş veri | Placeholder gerçek kayıt sayısını değiştirmiyor; önizleme ve PDF sıfır kayıtla denenmiş |
| 8 | Türkçe/font | Türkçe karakter, uzun metin ve Linux fontu kontrol edilmiş |
| 9 | PDF | Boyut, sayfa kırılımı, sayı/tarih, taşma, sayfa sayısı ve gerekli filigran/QR doğrulanmış |
| 10 | Yetki/kapsam | Eski modül policy'si ile kayıt/birim kapsamı korunuyor; yetkisiz/olmayan kayıt davranışı test edilmiş |
| 11 | Yön girdisi | Geçersiz ve desteklenmeyen yön HTTP 400; hata metni desteklenen yönleri bildiriyor |
| 12 | Çıktılar | Excel/HTML/PDF aynı kapsam ve yetkiye sahip; serbest metin Excel hücreleri formül olarak yorumlanmıyor |
| 13 | HTTP/önbellek | Hassas yanıt `no-store`; sunucu önbelleği ancak ölçüm ve güvenli kullanıcı/veri anahtarı varsa |
| 14 | Paket ve pipeline | Paket sürümü csproj Web sürümüyle aynı; mevcut `Program.cs` sırası ve FastReport kaydı bozulmamış |
| 15 | Kaynaklar | FastReport Web CSS/JS yolları ve sunucu fontları hedef ortamda doğrulanmış |
| 16 | Test/derleme | İlgili testler ve build başarılı; yapılamayan adım açıkça listelenmiş |
| 17 | Designer | FRX Designer'da açılmış; preview ve PDF görsel kontrolü tamamlanmış veya yapılamadığı belirtilmiş |
| 18 | Sürüm/audit | FRX sürümü ve açıklaması güncel; gerekli denetim ve saklama politikası belirlenmiş |
| 19 | Performans | Eşzamanlı üretim, timeout, bellek ve geçici dosya saklama davranışı ölçülmüş |
| 20 | Eski bağlantılar | Eski route/view ve indirme butonları çağrı yerleriyle karşılaştırılmış; işlev kaybı belirtilmiş |
