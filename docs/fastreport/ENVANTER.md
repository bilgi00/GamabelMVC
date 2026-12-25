# GamabelMVC FastReport envanteri (v3.2)

> Bu dosya depodaki uygulanmış rapor ve geçiş bekleyen öğelerin envanteridir; kurallar [FASTREPORT_A4_STANDART.md./FASTREPORT_A4_STANDART.mdSTANDART.md, referans kod [FASTREPORT_REFERANS_KOD.md./FASTREPORT_REFERANS_KOD.mdRAPOR_REHBERI.md içindedir. Envanter mevcut uygulamayı değiştirme talimatı değildir.

## 3.1 Geçiş durumu

| Mevcut öğe | Bugünkü durum | Not |
|---|---|---|
| Mesai | Uygulanmış | `Reports/Mesai/Mesai.Yatay.frx`; `/Mesai/Rapor`, `/Mesai/RaporPdf`, `/Mesai/RaporHtml`, `/Mesai/RaporExcel` mevcut. Eski FastReport preview/PDF/Excel uçları ve iki eski `.frx` kaldırılmış. |
| Puantaj | Uygulanmış, yalnızca yatay FRX | `Reports/Puantaj/Puantaj.Yatay.frx`; `/Puantaj/Rapor` ve `/Puantaj/RaporPdf` mevcut. Eski `Preview`, `Pdf`, `Excel`, `Cikti` action'ları ve eski preview/cikti view'ları kaldırılmış. |
| Puantaj İşçi | Uygulanmış, yatay FRX | `/PuantajIsci/RaporPdf` ve `/PuantajIsci/RaporExcel` kayıt detayını; `/PuantajIsci/TopluRaporPdf` ve `/PuantajIsci/TopluRaporExcel` personel bazında gün/saat/çalışma günü toplamlarını üretir. Her çıktı aynı ay/birim/ad filtresi ve aktif Part Time İşçi kapsamını kullanır. |
| Stok Sayım | Uygulanmış, yalnızca yatay FRX | `Reports/StokSayim/StokSayim.Yatay.frx`; id bazlı preview/PDF/Excel uçları mevcut. Excel ClosedXML servisiyle oluşturulur. |
| Ödeme Talimatı | Geçiş bekliyor | `Reports/OdemeTalimat/OdemeTalimat.frx` korunuyor. Bankaya verilen belge düzeni ve gereksinimler karşılaştırılmadan yönlü standarda taşınmış sayılmaz. |

Excel standardı yeni örneklerde ClosedXML'dir. Mevcut Mesai Excel action'ı farklı bir writer kullanır; repo ve paket bağımlılığı bu dokümantasyon değişikliği kapsamında değiştirilmemiştir.

## 20.1 Ortak raporlama katmanı — gerçek imzalar

| Kaynak | Depodaki gerçek durum |
|---|---|
| `RaporYonu.cs` | `RaporYonu { Dikey, Yatay }`; `RaporYon.TryCoz(string? yon, out RaporYonu sonuc)` ve `Ad()` extension metodu |
| `RaporTanimi.cs` | 7 parametreli record: `Modul`, `Ad`, `Tablolar`, `YetkiPolitikasi`, `BelgeKodu`, `VarsayilanYon`, `DesteklenenYonler`; `Yonler()` ve `YonDestekliyor()` |
| `IRaporServisi.cs` | `Onizleme(...)`, `Pdf(...)`, `Cikar(..., RaporCiktiTuru, ...)`; çıktı türleri `Pdf` ve `Html` |
| `RaporServisi.cs` | FRX yükleme, tablo denetimi, placeholder satır, parameter binding, logo path atama, filigran ve `PDFSimpleExport`/HTML export |
| `Views/Shared/Rapor.cshtml` | `ViewBag.Yon`, `DesteklenenYonler`, `RaporQuery`, `PdfUrl`; id bağımlılığı yok; desteklenen yönleri döngüyle gösterir |

> `RaporServisi` mevcut kodunda logo dosyası için `File.Exists` kontrolü bulunmuyor. Bu dokümantasyon görevi nedeniyle servis değiştirilmedi; logo varlığı ve yokluğu yönetimi bir repo bulgusu olarak açık kalır.

## 20.2 Uygulanan kayıtlar

| Kayıt | Tablo | Policy | Varsayılan / desteklenen yön |
|---|---|---|---|
| `RaporKaydi.Mesai` | `Mesai` | `PrsAdmin` | Yatay / yatay |
| `RaporKaydi.Puantaj` | `Puantaj` | `PrsMenuPuantaj` | Yatay / yatay |
| `RaporKaydi.PuantajIsci` | `Kayitlar` | `PrsMenuPuantaj` | Yatay / yatay |
| `RaporKaydi.PuantajIsciToplu` | `PersonelToplamlari` | `PrsMenuPuantaj` | Yatay / yatay |
| `RaporKaydi.StokSayim` | `Satirlar` | `StsAdmin` | Yatay / yatay |

## 20.3 Route, FRX ve çıktı envanteri

| Modül | Önizleme | PDF | HTML | Excel | FRX |
|---|---|---|---|---|---|
| Mesai | `GET /Mesai/Rapor` | `GET /Mesai/RaporPdf` | `GET /Mesai/RaporHtml` | `GET /Mesai/RaporExcel` | `Reports/Mesai/Mesai.Yatay.frx` |
| Puantaj | `GET /Puantaj/Rapor` | `GET /Puantaj/RaporPdf` | — | — | `Reports/Puantaj/Puantaj.Yatay.frx` |
| Puantaj İşçi | — | `GET /PuantajIsci/RaporPdf`, `GET /PuantajIsci/TopluRaporPdf` | — | `GET /PuantajIsci/RaporExcel`, `GET /PuantajIsci/TopluRaporExcel` | `Reports/PuantajIsci/PuantajIsci.Yatay.frx`, `Reports/PuantajIsci/PuantajIsciToplu.Yatay.frx` |
| Stok Sayım | `GET /StokSayim/Rapor/{id}` | `GET /StokSayim/RaporPdf/{id}` | — | `GET /StokSayim/RaporExcel/{id}` | `Reports/StokSayim/StokSayim.Yatay.frx` |
| Ödeme Talimatı | `GET /OdemeTalimat/Rapor/{id}` | `GET /OdemeTalimat/RaporPdf/{id}` | — | — | `Reports/OdemeTalimat/OdemeTalimat.frx` |

Mesai/Puantaj/Stok Sayım şablonları A4 yataydır. Gerçek Puantaj FRX kenar boşlukları `LeftMargin="10"`/`RightMargin="10"` mm, kullanılabilir genişlik 1047.06 px'dir. 36 kolonun sonu `Left=990`, `Width=57.06`; toplam `1047.06` px. Başlık ve veri kolonları `Left/Width` bakımından eşleşir.

## 20.4 Geçiş bekleyen işler

| İş | Durum | Sahip | Hedef tarih |
|---|---|---|---|
| Ödeme Talimatı FRX'ini ve bankaya verilen belge gereksinimini karşılaştır; geçiş gerekip gerekmediğine karar ver | ⏳ Bekliyor |  |  |
| `RaporPdf2` çağrılarını ve davranışını değerlendir; mevcut route'u koru | ⏳ Bekliyor |  |  |
| `Views/PRS/OdemeTalimat/Rapor.cshtml` için shared view'e geçiş gerekip gerekmediğini değerlendir | ⏳ Bekliyor |  |  |
| Ödeme Talimatı `Detay.cshtml` rapor butonlarının route ve davranışını değerlendir | ⏳ Bekliyor |  |  |

Boş `Sahip` ve `Hedef tarih` hücreleri bilerek doldurulmamıştır.

## F. Repo bulguları — yalnızca inceleme

| ID | Bulgu |
|---|---|
| F1 — Puantaj Excel/Cikti | Git geçmişindeki önceki `PuantajController`'da `Cikti`, `Excel`, `Preview` ve `Pdf` akışları ile `CreatePuantajExcel` bulunuyordu. Mevcut uygulamada `Rapor` ve `RaporPdf` kaldı; Excel endpoint'i ve `Cikti` görünümü yok. PDF preview karşılığı var, Excel için doğrudan eşdeğer görünmüyor: **işlev kaybı riski**. |
| F2 — Mesai personel bazlı rapor | Önceki kodda `personelBazli` modu ayrı başlık/düzen ve dosya adıyla FastReport preview/PDF akışında kullanılıyordu. Şimdiki `/Mesai/Rapor`, `RaporPdf`, `RaporHtml` ve `RaporExcel` `personel` filtresini kabul ediyor; veri o personelle sınırlanıp aynı `Mesai.Yatay.frx` üzerinden üretiliyor. Personel filtresiyle çıktı devam ediyor; eski özel personel-bazlı düzenle birebir eşdeğer olduğu doğrulanmış değil. |
| F3 — Puantaj geometri | `Puantaj.Yatay.frx`: A4 yatay, sağ/sol margin 10 mm; kullanılabilir genişlik 1047.06 px; son kolon `990 + 57.06 = 1047.06` px. Önceki 6 mm örnek hesabı bu şablona uygulanamaz. |
| F4 — gerçek API imzaları | `RaporYon.TryCoz(string?, out RaporYonu)`; `RaporTanimi` 7 alanla `DesteklenenYonler` içeriyor; `IRaporServisi` `Onizleme`, `Pdf`, `Cikar` ve `RaporCiktiTuru.Pdf/Html` içeriyor. `Cikar` Mesai HTML akışında kullanılıyor. |
| F5 — `RaporPdf2`/Ödeme Talimatı view çağrıları | `RaporPdf2(int id)` `OdemeTalimatController` içinde oturum/admin/id kontrollerinden sonra `Rapor` action'ına yönlendiriyor. Çağrı yeri `Views/PRS/OdemeTalimat/Detay.cshtml` içindeki “PDF2 Önizleme / Yazdır” bağlantısı. `Rapor` action'ı `Views/PRS/OdemeTalimat/Rapor.cshtml`'i kullanıyor; bu view `Model.Render()` çağırıyor. Aynı Detay view'da `Rapor/{id}` ve `RaporPdf/{id}` bağlantıları da var. |

