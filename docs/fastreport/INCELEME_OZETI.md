# FastReport A4 v3.2 — değişiklik özeti

Dokümanlar ayrıldı: [FASTREPORT_A4_STANDART.md./FASTREPORT_A4_STANDART.mdSTANDART.md (bağlayıcı kurallar), [FASTREPORT_REFERANS_KOD.md./FASTREPORT_REFERANS_KOD.mdRAPOR_REHBERI.md (kod/test iskeletleri), [RAPOR_ENVANTERI.md./RAPOR_ENVANTERI.mdENVANTER.md (uygulama ve repo bulguları), [FASTREPORT_DEGISIKLIK_GECMISI.md./FASTREPORT_DEGISIKLIK_GECMISI.mdGECMIS.md (geçmiş). Uygulama kodu, çalışan FRX, route, Program.cs pipeline ve yetki policy'leri değiştirilmedi.

## A. Hatalar

| ID | Durum | Bölüm / not |
|---|---|---|
| A1 | Uygulandı | 8.2/8.3 örneklerinde kullanılan iki imza parametresi Dictionary'de; tüm parametreler için genel kural eklendi. |
| A2 | Uygulandı | Başlık `PageHeaderBand`, iki imza `ReportSummaryBand`; eski başlık bandı ve üç imzalı düzen kullanılmıyor. Tek imza koordinat kaynağı 10.5 ortak parçası. |
| A3 | Kısmen | Temel örneklerden belge no/QR/logo çıkarıldı; logo yokluğu için `File.Exists` örneği eklendi. Gerçek `RaporServisi.Hazirla` kodu değişmedi; halen logo path kontrolü yok. |
| A4 | Kısmen | Doküman örneği nullable yön, `VarsayilanYon`, `DesteklenenYonler` ve 400 davranışına göre düzeltildi; mevcut controller imzaları değiştirilmedi. |
| A5 | Uygulandı | Kullanıcı/veri kapsamı cache anahtarı, hassas raporların cache yasağı, no-store ve cache doğrulama uyarısı eklendi. |
| A6 | Uygulandı | İki çıktı yolunda boş veri placeholder'ı, ayrı gerçek kayıt sayısı ve PDF'de sıfır sayfa kontrolü dokümante edildi; uygulama kodu değiştirilmedi. |
| A7 | Kısmen | Kırık ödeme şablonu test verileri çalışan üç FRX ile değiştirildi; kök dizin bulma ve istenen test senaryoları referans plana eklendi. Mevcut test projesine test kodu eklenmedi/çalıştırılmadı. |

## B. Çelişkiler

| ID | Durum | Bölüm / not |
|---|---|---|
| B1 | Uygulandı | 8.1 kolon başlıklarının `DataHeaderBand`'de olduğunu söylüyor. |
| B2 | Uygulandı | Gerçek Puantaj kenar boşluğu 10 mm; kullanılabilir alan/kolon toplamı 1047.06 px olarak envanterlendi. Eski 6 mm örnek iddiası kaldırıldı. |
| B3 | Uygulandı | İkinci şablon, yalnızca işlevsel gereksinim ve uygunluk varsa oluşturulur. |
| B4 | Uygulandı | Excel referans standardı ClosedXML'e indirildi; doküman genelindeki eski Excel kütüphanesi anlatımı kaldırıldı. |
| B5 | Uygulandı | `IRaporServisi.Cikar(...)` ve `RaporCiktiTuru.Html`, gerçek sözleşmeye göre anlatıldı. |
| B6 | Uygulandı | Gerçek isim `RaporYon.TryCoz` olarak eşitlendi. |
| B7 | Uygulandı | View örneği gerçek shared view'in query/PDF URL/desteklenen yön kullanımına ve id'siz raporlara uyarlandı. |
| B8 | Uygulandı | Güncel sürüm v3.2; v3/v3.1 yalnızca geçmiş kaydında. |
| B9 | Uygulandı | Üst not kuralları bağlayıcı, kod/FRX bloklarını referans iskeleti olarak tanımlıyor. |
| B10 | Uygulandı | Tutar formatında negatif sayı biçimi toplam/kolon örneklerinde tutarlı. |

## C. Güvenlik ve KVKK

| ID | Durum | Bölüm / not |
|---|---|---|
| C1 | Uygulandı | Maskeleme iş kararı, tüm çıktı türlerinde yetki/kapsam ve kişisel veri saklama süresi kuralları eklendi. |
| C2 | Uygulandı | Ödeme/personel raporlarında audit kaydı güçlü gereksinim; diğerlerinde isteğe bağlı ve gerekçesi açık. |
| C3 | Uygulandı | Middleware authorization kapsamı uyarısı; cache kullanıcı kimliği/ömrü/bellek ölçüm notu eklendi. |
| C4 | Uygulandı | Excel serbest metnini metin olarak yazma ve toplam formülü istisnası eklendi. |

## D. Eksik konular

| ID | Durum | Bölüm / not |
|---|---|---|
| D1 | Uygulandı | Linux/Docker globalization ve font kurulumu, `GetCultureInfo("tr-TR")` eklendi. |
| D2 | Uygulandı | Senkron üretim, thread pool, ölçüm, concurrency/timeout ve çoklu sunucuda temp-file notları eklendi. |
| D3 | Uygulandı | Ödeme talimatı için PDF/A/e-imza açık karar olarak bırakıldı. |
| D4 | Uygulandı | Parametre, tablo adı, Linux fontu ve boş belge numarası/QR hataları eklendi. |
| D5 | Uygulandı | DataHeaderBand hiyerarşisi, PDFSimpleExport watermark/QR/font ve `KeepWithData` için `DOĞRULA` uyarıları eklendi. |

## E. Yapı

| ID | Durum | Bölüm / not |
|---|---|---|
| E1 | Uygulandı | Kurallar, referans kod, envanter ve değişiklik geçmişi dört dokümana ayrıldı; ana dosyada bölüm atıfları var. |
| E2 | Uygulandı | Eski kontrol listeleri tek Bölüm 17 listesinde birleştirildi. |
| E3 | Uygulandı | Paket sürümü dokümanda sabit numara değil, csproj Web sürümüyle eşleşme olarak tanımlı. |
| E4 | Uygulandı | Envanterde bekleyen dört Ödeme Talimatı işi için boş sahip/hedef tarih sütunları eklendi. |

## F. Repo bulguları

| ID | Durum | Sonuç |
|---|---|---|
| F1 | Uygulandı | Önceki Puantaj Excel/Cikti akışları git geçmişinde var; mevcutta yok. PDF preview karşılığı var, Excel eşdeğeri bulunmadı: işlev kaybı riski. |
| F2 | Uygulandı | Mesai personel filtresi aynı güncel FRX üzerinde çıktı üretir; eski ayrı personel-bazlı layout'un eşdeğerliği doğrulanmış değil. |
| F3 | Uygulandı | Puantaj ölçüleri ve toplam kolon genişliği kaynak FRX'ten kaydedildi. |
| F4 | Uygulandı | Gerçek Rapor servisi/tanım/yön imzaları ve HTML `Cikar` kullanımı kaydedildi. |
| F5 | Uygulandı | `RaporPdf2` action/Detay butonu ve Ödeme Talimatı report view/action bağlantıları listelendi; silme önerisi yapılmadı. |

## Açık kararlar

- IBAN/TCKN hangi kullanıcı ve çıktı türlerinde tam, hangilerinde maskeli gösterilecek?
- Bankaya verilen ödeme talimatı PDF'si için PDF/A veya e-imza gerekiyor mu?
- Ödeme Talimatı FRX geçişi, `RaporPdf2`, `Views/PRS/OdemeTalimat/Rapor.cshtml` ve Detay butonları için sahip ve hedef tarih nedir? Envanter tablosu bilerek boş bırakılmıştır.
- Hassas çıktı denetim kayıtlarının saklama süresi ve erişim politikası nedir?
- `RaporServisi` logo dosyası yokken nasıl davranmalı? Doküman örneği nesneyi gizler; ilgili FastReport özelliği kullanılan sürümde doğrulanmalıdır.

## Doğrulama

| Kontrol | Sonuç |
|---|---|
| 8.2 dikey: data 0+56.7, 56.7+476.7, 533.4+184.8; imza 0+340, 378.2+340 | 718.2 px; kullanılabilir alan 718.2 px; başlık/veri eşleşmesi tam; imza taşmıyor |
| 8.3 yatay: data 0+56.7, 56.7+805.56, 862.26+184.8; imza 60+400, 587.06+400 | 1047.06 px; kullanılabilir alan 1047.06 px; başlık/veri eşleşmesi tam; imza taşmıyor |
| 8.2/8.3 parametreleri | Her kullanılan parametre Dictionary'de; temel örneklerde BelgeNo/QR/logo yok |
| Çelişki araması | Eski 6 mm iddiası, eski Excel kütüphanesi adı, üç imzalı eski düzen ve tanımsız eski servis/enum adı gibi güncel içerik çelişkileri temizlendi. 1047.06 yalnızca doğrulanmış yatay genişlik olarak kaldı; `v3.1` yalnızca tarihsel değişiklik kaydında geçer. |
| Bölüm atıfları | Taşınan kod/enventer/geçmiş bölümlerine ana dokümandan dosya ve bölüm atıfları eklendi. |
| Build/test | Dokümantasyon değişikliği olduğu için build/test çalıştırılmadı. |
| Designer/PDF | FastReport Designer ve PDF görsel doğrulaması yapılmadı. |

## Repo Bulguları tablosu

F1–F5 ayrıntıları ve kaynak dosya/route durumu [RAPOR_ENVANTERI.md./RAPOR_ENVANTERI.md#f-repo-bulguları--yalnızca-incelemeENVANTER.md#f-repo-bulguları--yalnızca-inceleme içindedir. Bu görev kapsamında hiçbir uygulama kodu, test, çalışan FRX, route veya yetki politikası değiştirilmedi.

