# Depo çalışma yönergeleri

## Proje özeti

GamabelMVC; ASP.NET Core MVC, C# ve Razor ile geliştirilmiş, MySQL kullanan bir uygulamadır. Başlıca alanları PRS (personel, mesai ve puantaj) ile STS (sevkiyat takibi) modülleridir. Raporlama için FastReport ve `.frx` şablonları kullanılır. Genel bakış, yerel kurulum ve çalıştırma adımları için [README.md./README.mdREADME.md dosyasına bakın.

## Çalışma ilkeleri

- Önce değişiklikle doğrudan ilgili controller, servis, model, view, veritabanı betiği ve mevcut testleri inceleyin. Benzer bir akış varsa onu örnek alın.
- Kapsamı dar tutun; mevcut davranışı, URL'leri, rol/policy kurallarını ve veri kapsamını açık bir gereksinim olmadıkça değiştirmeyin.
- Çalışma ağacındaki kullanıcı değişikliklerini koruyun. İlgisiz dosyaları geri almayın veya düzenlemeyin.
- Veritabanına erişirken mevcut MySqlConnector/EF Core kullanım biçimini izleyin. SQL sorgularında parametre kullanın; istemciden gelen değerleri doğrudan SQL'e eklemeyin.
- Şema değişikliklerinde mevcut SQL migration ve dağıtım düzenini inceleyin. Yeni tablo/kolonları yalnızca mevcut bir runtime şema güncelleme örüntüsü uygunsa uygulama açılışında oluşturun; aksi halde migration/deployment ihtiyacını açıkça belirtin.
- Yetkilendirmeyi yalnızca menü veya arayüzde değil, sunucu tarafında da doğrulayın. Rol kontrolüyle birlikte kullanıcının erişebileceği kayıt kapsamını (ör. şube/birim) koruyun.
- Hataları görünür ve anlamlı biçimde ele alın. Geniş `catch`, sessiz hata yutma veya başarı gibi görünen varsayılan sonuçlar eklemeyin.
- Mevcut adlandırma, biçimlendirme, Türkçe metinler ve UI kalıplarını izleyin. Doğrudan ilgili dokümantasyonu değişiklikle birlikte güncelleyin.
- İlgisiz genel sorunları düzeltmeye çalışmayın. Değişikliğin gerektirdiği en küçük build/test/doğrulama komutunu çalıştırın; yapılmayan kontrolleri sonuçta belirtin.

## İşe göre okunacak dokümanlar

Her görevde yalnızca ilgili başlıkları okuyun; bütün dokümanları her seferinde taramayın. Tarihli analizleri, değişiklik özetlerini ve backlog'ları güncel uygulamanın kesin açıklaması saymayın. Doküman ile kaynak kod, yapılandırma veya veritabanı betikleri çelişirse önce mevcut uygulamayı doğrulayın.

| İş alanı | Başvurulacak dokümanlar ve kullanım amacı |
|---|---|
| Mimari, modüller, tablolar ve teknik genel bakış | [Teknik dokümantasyon](docs/TECHNICAL_DOCUMENTATION.md); mevcut yapıyı kod ve şemayla doğrulayın. |
| Kurulum, yapılandırma, migration, dağıtım ve geri dönüş | [Dağıtım rehberi](docs/DEPLOYMENT_GUIDE.md); komutları ve migration sırasını güncel betiklerle karşılaştırın. |
| PRS API uçları ve örnek istekler | [PRS API](docs/PRS_API.md); endpoint ve yapılandırmaları uygulama koduyla doğrulayın. |
| Roller, yetkiler ve erişim matrisi | [Rol ve yetkilendirme raporu](docs/guvenlik/ROL_VE_YETKILENDIRME_RAPORU.md), [yeni sayfa güvenlik kuralları](docs/guvenlik/SAYFA_GUVENLIK_KURALLARI.md), [depo sorumlusu rol değişikliği](docs/guvenlik/DEPO_SORUMLUSU_ROL_DEGISIKLIK_OZETI.md); güncel yetki için controller ve policy'leri inceleyin. |
| Yeni sayfa güvenliği ve kayıt kapsamı | [Sayfa güvenlik kuralları](docs/guvenlik/SAYFA_GUVENLIK_KURALLARI.md): modül/policy seçimi, sunucu tarafı veri kapsamı ve form/istek korumaları. |
| Yeni Razor sayfası ve arayüz | [Yeni sayfa standardı](docs/arayuz/Yeni_Sayfa_Standardı.md) ve [CSS tasarım sistemi](docs/arayuz/CSS_DESIGN_SYSTEM.md): sayfa iskeleti, bileşenler, erişilebilirlik ve stiller. |
| CSS tokenleri, sınıflar ve stylesheet yapısı | [CSS tasarım sistemi](docs/arayuz/CSS_DESIGN_SYSTEM.md). |
| STS sevkiyat akışı, route'lar ve soft-delete | [Faz 2 sevkiyat yönetimi](docs/is-akislari/FASE_2_SEVKIYAT_YONETIMI_TR.md) ve [depo sorumlusu rol değişikliği](docs/guvenlik/DEPO_SORUMLUSU_ROL_DEGISIKLIK_OZETI.md); güncel davranışı controller/view'larda doğrulayın. |
| STS liste filtreleri ve session davranışı | [Filtre özelliği dokümantasyonu](docs/is-akislari/FILTER_FEATURE_DOCUMENTATION.md). |
| Hızlı mesai girişi | [Hızlı mesai girişi rehberi](docs/is-akislari/HIZLI_MESAI_GIRISI_KILAVUZ.md): iş kuralları, endpoint'ler, veritabanı beklentileri ve elle test adımları. |
| Ödeme talimatı e-posta kuyruğu | [Ödeme e-postası notları](docs/is-akislari/ödememail.md); önerileri uygulamadan önce mevcut servisi kontrol edin. |
| FastReport raporu oluşturma/değiştirme | Önce kök dizindeki [FastReport A4 girişini](./FASTREPORT_A4_STANDART.md), ardından bağlayıcı standardın [tam metnini](docs/fastreport/STANDART.md) okuyun. Gerektiğinde [rapor envanterini](docs/fastreport/ENVANTER.md), [referans kod ve test iskeletlerini](docs/fastreport/RAPOR_REHBERI.md) ve [değişiklik geçmişini](docs/fastreport/GECMIS.md) izleyin. Örnek kodlar doğrulanmış uygulama değildir. |
| FastReport inceleme/değişiklik özeti | [FastReport değişiklik özeti](docs/fastreport/INCELEME_OZETI.md); inceleme kaydıdır, uygulama talimatı değildir. |
| Sürüm ve yapılan iş geçmişi | [Değişiklik günlüğü](docs/CHANGELOG_TR.md) ve [uygulama özeti](docs/arsiv/IMPLEMENTATION_SUMMARY_TR.md); geçmiş notları güncelliğini yitirmiş olabilir. |
| Proje, güvenlik ve performans analizi | [Proje analizi](docs/arsiv/PROJECT_ANALYSIS_TR.md) ve [proje inceleme raporu](docs/arsiv/PROJE_INCELEME_RAPORU.md); bulguları kod üzerinde yeniden doğrulayın. |
| Bilinen sorunlar ve iyileştirme önerileri | [Sorunlar backlog'u](docs/sorunlar.md) ve [iyileştirme önerileri](docs/iyilestirme.md); bir maddeyi çözmeden önce hâlâ geçerli olup olmadığını kontrol edin. |
| Eski yazdırma/Excel kodları | [Eski yazdırma notları](docs/arsiv/eskiyazdirma.md); arşiv amaçlıdır, güncel uygulamaya doğrudan kopyalamayın. |
| FastReport çalışma notları | [FastReport çalışma kaydı](docs/fastreport/CALISMA_NOTLARI.md); tarihsel bağlam içindir. |

## Dokümantasyonun konumu

- `AGENTS.md` ve `README.md` kök dizinde kalır. 
- Diğer proje dokümanları `docs/` altında tutulur. Dosya taşınır veya adı değişirse Markdown bağlantılarını da güncelleyin.
- `.github/` altındaki yükseltme/assessment kayıtları ve `wwwroot/` altındaki üçüncü taraf lisans dosyaları kendi konumlarında kalır.

