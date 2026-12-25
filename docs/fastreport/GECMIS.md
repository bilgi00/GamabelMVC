# FastReport A4 — değişiklik geçmişi

> Güncel bağlayıcı kurallar [FASTREPORT_A4_STANDART.md./FASTREPORT_A4_STANDART.mdSTANDART.md v3.2'dedir. Eski tarihli notlar tarihsel kayıttır; güncel kuralın yerine geçmez.

## v2 hata/öneri kaydı

| Kod | Tür | Konu | İlk bölüm |
|---|---|---|---|
| H1 | Hata | PDF export paketi eksikti | 4 |
| H2 | Hata | Var olan rapor view/action/FRX ile çakışma riski | 3 |
| H3 | Hata | Yetki kontrolü eksikti | 6 |
| H4 | Hata | Sabit tablo adına bağlı veri bağlama | 5 |
| H5 | Hata | Doğrulanmamış şablon/iddia ve eksik yatay örnek | 1, 8, 16 |
| H6 | Hata | Tablo başlığı band yerleşimi | 8 |
| H7 | Hata | Toplam sayfa alanı için ikinci geçiş | 8 |
| H8 | Hata | Satır büyümesi/band koordinatı | 8 |
| H9 | Hata | Hassas PDF yanıtı ve nesne yaşam döngüsü | 5, 6 |
| H10 | Hata | Yön doğrulaması ve eksik veri hazırlama akışı | 2, 6 |
| Ö1 | Öneri | Yatay şablon ve kolon genişliği kuralı | 2, 8 |
| Ö2 | Öneri | Ortak rapor servisi/tanım | 5 |
| Ö3 | Öneri | Türkçe karakter, font ve biçim | 11 |
| Ö4 | Öneri | Otomatik doğrulama | 15 |
| Ö5 | Öneri | Kurumsal ortak öğeler | 10 |
| Ö6 | Öneri | Şablon kütüphanesi | 9 |
| Ö7 | Öneri | Çıktı denetimi ve belge numarası | 10 |
| Ö8 | Öneri | Excel/HTML/PDF çıktıları | 12 |
| Ö9 | Öneri | Büyük veri, arka plan ve cache | 13 |
| Ö10 | Öneri | Şablon sürümü ve yön seçici | 7, 14 |

## v3 — GamabelMVC uyarlaması

- Mevcut namespace, veri kaynakları, controller, view, route ve policy'ler dikkate alındı.
- A4 kullanılabilir alanı kenar boşluklarına göre hesaplandı.
- Geçiş rapor bazında tutuldu; route, şablon ve yetki topluca değiştirilmedi.
- Kurumsal logo/QR/imza/denetim seçenekleri gereksinime bağlı tanımlandı.

## v3.1 — 12 Ekim 2026 notu

Mesai/Puantaj yatay FRX başlıkları her sayfada tekrarlanacak banda taşındı; imza son sayfa düzeni olarak ele alındı. Bu kayıttaki eski band ve imza ayrıntıları tarihsel nottur; güncel yerleşim v3.2'nin Bölüm 8 ve 10.5'indedir.

## v3.2 — 23 Kasım 2026

- Bağlayıcı kurallar, referans kodu, rapor envanteri ve geçmiş ayrı dokümanlara ayrıldı.
- İki temel FRX örneğinde parametre sözlüğü ve imza düzeni tutarlı hale getirildi; temel şablonlardan belge no/QR/logo çıkarıldı.
- Yön varsayılanı, desteklenen yön, boş veri, logo yokluğu, önbellek, Excel formül enjeksiyonu ve veri saklama konuları netleştirildi.
- Excel örnek standardı ClosedXML'e indirildi.
- Hassas veri, denetim, PDF/A/e-imza kararları, Linux/font, eşzamanlılık ve doğrulanması gereken FastReport davranışları eklendi.
- Çalışan kod/FRX/route/policy değişikliği yapılmadı; repo bulguları envanterde, bulgu durumları değişiklik özetinde tutuldu.

