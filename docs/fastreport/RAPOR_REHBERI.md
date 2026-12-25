# FastReport A4 — referans kod ve test iskeletleri (v3.2)

> Buradaki kodlar uyarlanacak iskelettir; gerçek uygulama imzaları ve envanter [RAPOR_ENVANTERI.md./RAPOR_ENVANTERI.mdENVANTER.md içindedir. Kurallar [FASTREPORT_A4_STANDART.md./FASTREPORT_A4_STANDART.mdSTANDART.md, karar/geçmiş [FASTREPORT_DEGISIKLIK_GECMISI.md./FASTREPORT_DEGISIKLIK_GECMISI.mdGECMIS.md dosyalarındadır. Bu dosya uygulama kodu veya çalışan FRX'ler için değişiklik talimatı değildir.

## 4. Paketler ve Program.cs

PDF paketi csproj'daki `FastReport.OpenSource.Web` ile aynı sürümde olmalıdır:

```xml
<PackageReference Include="FastReport.OpenSource.Export.PdfSimple" Version="(Web paketiyle aynı)" />
<None Update="Reports\**\*.frx" CopyToOutputDirectory="PreserveNewest" />
```

Paket sürümünü csproj'ta tutun; dokümana sürüm numarası sabitlemeyin. `AddFastReport()`/`UseFastReport()` kaydı ve `Program.cs` sırası mevcut uygulamaya göre korunur; ikinci kez eklenmez.

> ⚠️ **DOĞRULA:** FastReport.Web'in `UseFastReport()` ile açtığı middleware uçları controller'daki `[Authorize]` kapsamına girmeyebilir. Kullanılan sürümde uçları ve erişim davranışını ayrıca denetleyin; pipeline sırasını bu dokümana göre değiştirmeyin.
>
> ⚠️ **DOĞRULA:** Rapor önbellek kimliğinin kullanıcıya bağlanıp bağlanmadığı, önbellek ömrü ve bellek tüketimi kullanılan sürümde ölçülmelidir.

## 5. Yönlü tanım ve servis sözleşmesi

Gerçek uygulamada yön çözümleyici `RaporYon.TryCoz`, enum `RaporYonu`, tanım `RaporTanimi`'dir. Aşağıdaki iskelet, yedinci `DesteklenenYonler` parametresini ve varsayılan yön davranışını gösterir:

```csharp
public sealed record RaporTanimi(
    string Modul,
    string Ad,
    string[] Tablolar,
    string YetkiPolitikasi,
    string? BelgeKodu = null,
    RaporYonu VarsayilanYon = RaporYonu.Dikey,
    RaporYonu[]? DesteklenenYonler = null)
{
    public RaporYonu[] Yonler() =>
        DesteklenenYonler ?? new[] { RaporYonu.Dikey, RaporYonu.Yatay };

    public bool YonDestekliyor(RaporYonu yon) => Yonler().Contains(yon);
}
```

Gerçek serviste önizleme `Onizleme(...)`, PDF `Pdf(...)`, dışa aktarım `Cikar(...)` ile alınır. `IRaporServisi` ayrıca `RaporCiktiTuru.Pdf/Html` türlerini içerir; Excel bu servisin `.frx` çıktısı değildir. Gerçek imzalar için envanterdeki `IRaporServisi` özeti esas alınır.

## 5.1 Hazırlama ve logo örneği

Boş `DataBand`'in sıfır hazırlanmış sayfa bırakabileceği için boş tabloya aynı kolon şemasında yer tutucu satır eklenir. Gerçek kayıt sayısı, veri hazırlanırken hesaplanıp `KayitSayisi` gibi ayrı bir parametreyle rapora aktarılır; placeholder gerçek kayıt sayısına dahil edilmez. İşlem, hem `Onizleme` hem `Pdf`/`Cikar` hazırlama yolundan önce uygulanmalıdır.

```csharp
private static void BosVeriYerTutucuEkle(DataTable tablo)
{
    if (tablo.Rows.Count != 0)
        return;

    var ilkMetinKolonu = tablo.Columns
        .Cast<DataColumn>()
        .FirstOrDefault(kolon => kolon.DataType == typeof(string));
    var satir = tablo.NewRow();

    foreach (DataColumn kolon in tablo.Columns)
    {
        if (kolon.DataType == typeof(string))
            satir[kolon] = kolon == ilkMetinKolonu ? "Kayıt bulunamadı" : string.Empty;
        else if (kolon.DataType == typeof(decimal))
            satir[kolon] = 0m;
        else if (kolon.DataType == typeof(int))
            satir[kolon] = 0;
    }

    tablo.Rows.Add(satir);
}
```

Üretimde şemanın başka zorunlu kolonları varsa varsayılan değerleri belirleyin; bu iskeletin desteklemediği kolon tiplerini körlemesine `DBNull` ile doldurmayın. PDF yolu da boş veriyle ayrıca test edilir; hazırlanan sayfa sayısı sıfırsa export davranışı ve hata yönetimi açıkça ele alınır.

Logo yalnızca şablonda `PicLogo` nesnesi varsa ve dosya mevcutsa yüklenir:

```csharp
var logoYolu = Path.Combine(_env.WebRootPath, "img", "logo.png");
if (report.FindObject("PicLogo") is PictureObject logo)
{
    if (File.Exists(logoYolu))
        logo.ImageLocation = logoYolu;
    else
        logo.Visible = false;
}
```

> ⚠️ **DOĞRULA:** Kullanılan FastReport sürümünde `PictureObject.Visible` ve bulunmayan görselin render davranışını Designer/preview ile kontrol edin. Görsel yokluğu rapor üretimini hata durumuna çevirmemelidir.

Temel şablonlarda logo, belge numarası ve QR bulunmaz. Kurumsal varyanta QR yalnızca boş olmayan ve geçerli belge numarasıyla eklenir; `BelgeNo` parametresi tanımlı ve değer kaynağı belli olmalıdır.

## 5.2 Yetki, kayıt kapsamı ve denetim

Controller sırası örneği:

1. Kullanıcının modül policy/oturum kontrolü.
2. Kayıt veya birim kapsamı kontrolü.
3. Parametre ve yön doğrulaması.
4. Verinin hazırlanması ve çıktı üretimi.
5. Hassas yanıtta `Cache-Control: no-store`.

Eksik/yetkisiz kayıt için 401/403/404 davranışı uygulamanın gerçek güvenlik politikasına göre seçilir; ID tahmini riski ve mevcut endpoint davranışı korunur. Çıktı logu hassas raporlarda zorunlu politika olarak ele alınmalı, diğer raporlarda isteğe bağlıdır. Log şeması/retention kararı verilmeden yeni tablo varsayılmaz.

## 5.3 Boş veri ve çıktı yaşam döngüsü

Önizlemenin sonraki isteklerde de rapor nesnesine erişmesi gerekebilir. `WebReport.Report` nesnesini ilk response tamamlandığında körlemesine dispose etmeyin. PDF üretiminde rapor ve export nesneleri kapatılır. Boş veri için hem önizleme hem PDF test edilir; PDF'de sıfır sayfa veya export hatası olasılığı ayrıca kontrol edilir.

## 5. Yönlü controller akışı

```csharp
var etkinYon = Tanim.VarsayilanYon;
if (yon is not null)
{
    if (!RaporYon.TryCoz(yon, out etkinYon))
        return BadRequest("Geçersiz yön. Geçerli değerler: dikey | yatay");
}

if (!Tanim.YonDestekliyor(etkinYon))
    return BadRequest(
        $"Bu rapor için desteklenen yönler: {string.Join(" | ", Tanim.Yonler().Select(x => x.ToString().ToLowerInvariant()))}");

// Bundan sonra mevcut policy/kapsam kontrolü, veri hazırlama ve çıktı akışı korunur.
```

## 7. Ortak önizleme view'i

Gerçek `Views/Shared/Rapor.cshtml`, `ViewBag.Yon`, `ViewBag.DesteklenenYonler`, `ViewBag.RaporQuery` ve isteğe bağlı `ViewBag.PdfUrl` kullanır. `KayitId` zorunlu değildir; dönem/birim filtresiyle çalışan id'siz raporlar da desteklenir. Yön seçicide yalnızca tanımın desteklediği seçenekler gösterilir.

```cshtml
@model FastReport.Web.WebReport
@using gamabelmvc.Services.Raporlama
@{
    Layout = null;
    var yon = (RaporYonu)ViewBag.Yon;
    var desteklenen = ViewBag.DesteklenenYonler as RaporYonu[]
        ?? new[] { RaporYonu.Dikey, RaporYonu.Yatay };
    var sorgu = ViewBag.RaporQuery as string ?? string.Empty;
    var ayrac = string.IsNullOrEmpty(sorgu) ? string.Empty : "&";
}
@foreach (var yonSecenegi in desteklenen)
{
    <a href="?@sorgu@(ayrac)yon=@yonSecenegi.ToString().ToLowerInvariant()">
        @yonSecenegi.Ad()
    </a>
}
@if (ViewBag.PdfUrl is string pdfUrl)
{
    <a href="@pdfUrl">PDF indir</a>
}
@await Model.Render()
```

Query string'i URL-encode ederek kurun; üretim view'i gerçek uygulamadaki encode edilmiş query yapısını esas alır.

## 8. FRX örnekleri ve geometri

Bu örnekler temel şablon içindir; kurumsal logo/belge no/QR eklenmemiştir. Başlık `PageHeaderBand`'dedir, `ReportTitleBand` yoktur. Parametre sözlüğü ve imza parametreleri her örnekte tanımlıdır. İki imzanın nesne/koordinat tanımı yalnızca 10.5 ortak parçasında gösterilmiştir.

> ⚠️ **DOĞRULA:** `DataHeaderBand`'in `DataBand` içinde yerleştirilmesi Designer'ın oluşturduğu FRX yapısıyla uyumlu mu, kullanılan FastReport sürümünde Designer'dan kaydedilen şablonla karşılaştırın.
>
> ⚠️ **DOĞRULA:** `ReportSummaryBand.KeepWithData` özelliğinin geçerliliğini ve son sayfa yerleşimine etkisini doğrulayın.
>
> ⚠️ **DOĞRULA:** `PDFSimpleExport`'un filigran, QR render etme ve font gömme davranışları kullanılan pakette PDF çıktısıyla sınanmalıdır.

### Ortak imza koordinat kataloğu (10.5)

Bu iki imza düzeni `ReportSummaryBand` içine eklenir. Şablon yönüne uygun satır seçilir; koordinatlar yalnızca bu katalogda tanımlanır. Dikeyde her imza 340 px, yatayda 400 px genişliğindedir.

```xml
<Parameter Name="ImzaBirimSorumlusu" DataType="System.String" AsString=""/>
<Parameter Name="ImzaBelediyeBaskani" DataType="System.String" AsString=""/>
```

| Yön | Birim unvan/isim `Left` | Başkan unvan/isim `Left` | Her alan `Width` | En sağ `Left+Width` |
|---|---:|---:|---:|---:|
| Dikey | 0 | 378.2 | 340 | 718.2 |
| Yatay | 60 | 587.06 | 400 | 987.06 |

Her yönde unvan nesnesi `Top=42`, `Height=14`; imza çizgisi/isim nesnesi `Top=78`, `Height=19` kullanır. Dictionary parametreleri yukarıdaki iki örnekte ortak ve değişmezdir.

```xml
<TextObject Name="TxtImzaBirimUnvan" Height="14" Text="BİRİM SORUMLUSU"
            HorzAlign="Center" Font="Arial, 8.5pt, style=Bold"/>
<TextObject Name="TxtImzaBirimCizgi" Height="19" Border.Lines="Top"
            Text="[ImzaBirimSorumlusu]" HorzAlign="Center" VertAlign="Center" Font="Arial, 8pt"/>
<TextObject Name="TxtImzaBasUnvan" Height="14" Text="BELEDİYE BAŞKANI"
            HorzAlign="Center" Font="Arial, 8.5pt, style=Bold"/>
<TextObject Name="TxtImzaBasCizgi" Height="19" Border.Lines="Top"
            Text="[ImzaBelediyeBaskani]" HorzAlign="Center" VertAlign="Center" Font="Arial, 8pt"/>
```

Nesnelerin `Left`, `Top`, `Width` değerleri yalnızca yukarıdaki yön tablosundan alınır.

### 8.2 Dikey temel FRX

```xml
<Report ScriptLanguage="CSharp" ReportInfo.Version="1.0.0" ReportInfo.Description="Temel A4 raporu">
  <Dictionary>
    <TableDataSource Name="Satirlar" ReferenceName="Data.Satirlar" Enabled="true">
      <Column Name="SiraNo" DataType="System.Int32"/>
      <Column Name="Aciklama" DataType="System.String"/>
      <Column Name="Tutar" DataType="System.Decimal"/>
    </TableDataSource>
    <Parameter Name="BaslikAdi" DataType="System.String" AsString=""/>
    <Parameter Name="OlusturanAd" DataType="System.String" AsString=""/>
    <Parameter Name="Tarih" DataType="System.String" AsString=""/>
    <Parameter Name="SablonSurum" DataType="System.String" AsString=""/>
    <Parameter Name="KayitSayisi" DataType="System.Int32" AsString=""/>
    <Parameter Name="ImzaBirimSorumlusu" DataType="System.String" AsString=""/>
    <Parameter Name="ImzaBelediyeBaskani" DataType="System.String" AsString=""/>
    <Total Name="ToplamTutar" Expression="[Satirlar.Tutar]" Evaluator="Data1" PrintOn="ReportSummary1"/>
  </Dictionary>
  <ReportPage Name="Page1" Landscape="false" PaperWidth="210" PaperHeight="297"
              LeftMargin="10" RightMargin="10">
    <PageHeaderBand Name="PageHeader1" Width="718.2" Height="37.8">
      <TextObject Name="TxtBaslik" Width="718.2" Height="37.8" Text="[BaslikAdi]"
                  HorzAlign="Center" VertAlign="Center"/>
    </PageHeaderBand>
    <DataBand Name="Data1" Width="718.2" Height="22.68" DataSource="Satirlar">
      <DataHeaderBand Name="DataHeader1" Width="718.2" Height="28.35" RepeatOnEveryPage="true">
        <TextObject Name="HdrSira" Width="56.7" Height="28.35" Text="Sıra"/>
        <TextObject Name="HdrAciklama" Left="56.7" Width="476.7" Height="28.35" Text="Açıklama"/>
        <TextObject Name="HdrTutar" Left="533.4" Width="184.8" Height="28.35" Text="Tutar"/>
      </DataHeaderBand>
      <TextObject Name="ColSira" Width="56.7" Height="22.68" Text="[Satirlar.SiraNo]"/>
      <TextObject Name="ColAciklama" Left="56.7" Width="476.7" Height="22.68" Text="[Satirlar.Aciklama]"/>
      <TextObject Name="ColTutar" Left="533.4" Width="184.8" Height="22.68"
                  Text="[Satirlar.Tutar]" Format="Number" Format.UseLocale="false"
                  Format.DecimalDigits="2" Format.DecimalSeparator="," Format.GroupSeparator="."
                  Format.NegativePattern="1"/>
    </DataBand>
    <ReportSummaryBand Name="ReportSummary1" Width="718.2" Height="132.3">
      <TextObject Name="TxtToplam" Left="533.4" Width="184.8" Height="22.68"
                  Text="[ToplamTutar]" Format="Number" Format.UseLocale="false"
                  Format.DecimalDigits="2" Format.DecimalSeparator="," Format.GroupSeparator="."
                  Format.NegativePattern="1"/>
      <!-- Bu bölüme ortak imza kataloğunun dikey satırını ekleyin. Koordinatlar Bölüm 10.5'te. -->
    </ReportSummaryBand>
    <PageFooterBand Name="PageFooter1" Width="718.2" Height="18.9">
      <TextObject Name="TxtAltSol" Width="500" Height="18.9"
                  Text="[OlusturanAd] · Kayıt: [KayitSayisi] · Şablon v[SablonSurum]"/>
      <TextObject Name="TxtTarih" Left="518.4" Width="199.8" Height="18.9" Text="[Tarih]" HorzAlign="Right"/>
    </PageFooterBand>
  </ReportPage>
</Report>
```

### 8.3 Yatay temel FRX

```xml
<Report ScriptLanguage="CSharp" ReportInfo.Version="1.0.0" ReportInfo.Description="Temel A4 raporu">
  <Dictionary>
    <TableDataSource Name="Satirlar" ReferenceName="Data.Satirlar" Enabled="true">
      <Column Name="SiraNo" DataType="System.Int32"/>
      <Column Name="Aciklama" DataType="System.String"/>
      <Column Name="Tutar" DataType="System.Decimal"/>
    </TableDataSource>
    <Parameter Name="BaslikAdi" DataType="System.String" AsString=""/>
    <Parameter Name="OlusturanAd" DataType="System.String" AsString=""/>
    <Parameter Name="Tarih" DataType="System.String" AsString=""/>
    <Parameter Name="SablonSurum" DataType="System.String" AsString=""/>
    <Parameter Name="KayitSayisi" DataType="System.Int32" AsString=""/>
    <Parameter Name="ImzaBirimSorumlusu" DataType="System.String" AsString=""/>
    <Parameter Name="ImzaBelediyeBaskani" DataType="System.String" AsString=""/>
    <Total Name="ToplamTutar" Expression="[Satirlar.Tutar]" Evaluator="Data1" PrintOn="ReportSummary1"/>
  </Dictionary>
  <ReportPage Name="Page1" Landscape="true" PaperWidth="297" PaperHeight="210"
              LeftMargin="10" RightMargin="10">
    <PageHeaderBand Name="PageHeader1" Width="1047.06" Height="37.8">
      <TextObject Name="TxtBaslik" Width="1047.06" Height="37.8" Text="[BaslikAdi]"
                  HorzAlign="Center" VertAlign="Center"/>
    </PageHeaderBand>
    <DataBand Name="Data1" Width="1047.06" Height="22.68" DataSource="Satirlar">
      <DataHeaderBand Name="DataHeader1" Width="1047.06" Height="28.35" RepeatOnEveryPage="true">
        <TextObject Name="HdrSira" Width="56.7" Height="28.35" Text="Sıra"/>
        <TextObject Name="HdrAciklama" Left="56.7" Width="805.56" Height="28.35" Text="Açıklama"/>
        <TextObject Name="HdrTutar" Left="862.26" Width="184.8" Height="28.35" Text="Tutar"/>
      </DataHeaderBand>
      <TextObject Name="ColSira" Width="56.7" Height="22.68" Text="[Satirlar.SiraNo]"/>
      <TextObject Name="ColAciklama" Left="56.7" Width="805.56" Height="22.68" Text="[Satirlar.Aciklama]"/>
      <TextObject Name="ColTutar" Left="862.26" Width="184.8" Height="22.68"
                  Text="[Satirlar.Tutar]" Format="Number" Format.UseLocale="false"
                  Format.DecimalDigits="2" Format.DecimalSeparator="," Format.GroupSeparator="."
                  Format.NegativePattern="1"/>
    </DataBand>
    <ReportSummaryBand Name="ReportSummary1" Width="1047.06" Height="132.3">
      <TextObject Name="TxtToplam" Left="862.26" Width="184.8" Height="22.68"
                  Text="[ToplamTutar]" Format="Number" Format.UseLocale="false"
                  Format.DecimalDigits="2" Format.DecimalSeparator="," Format.GroupSeparator="."
                  Format.NegativePattern="1"/>
      <!-- Bu bölüme ortak imza kataloğunun yatay satırını ekleyin. Koordinatlar Bölüm 10.5'te. -->
    </ReportSummaryBand>
    <PageFooterBand Name="PageFooter1" Width="1047.06" Height="18.9">
      <TextObject Name="TxtAltSol" Width="800" Height="18.9"
                  Text="[OlusturanAd] · Kayıt: [KayitSayisi] · Şablon v[SablonSurum]"/>
      <TextObject Name="TxtTarih" Left="847.26" Width="199.8" Height="18.9" Text="[Tarih]" HorzAlign="Right"/>
    </PageFooterBand>
  </ReportPage>
</Report>
```

### 8.4 Ölçüm tablosu

| FRX | Kullanılabilir genişlik | Veri kolonları (Left + Width) | Toplam | Header/veri eşleşmesi |
|---|---:|---|---:|---|
| 8.2 Dikey | 718.2 | `0+56.7`, `56.7+476.7`, `533.4+184.8`; toplam `533.4+184.8`; imzalar `0+340`, `378.2+340` | 718.2 | Sıra, Açıklama, Tutar: birebir |
| 8.3 Yatay | 1047.06 | `0+56.7`, `56.7+805.56`, `862.26+184.8`; toplam `862.26+184.8`; imzalar `60+400`, `587.06+400` | 1047.06 | Sıra, Açıklama, Tutar: birebir |

Her iki şablonda da son kolon ve imza nesneleri kullanılabilir genişliği aşmaz. 8.2 ve 8.3 parametreleri `BaslikAdi`, `OlusturanAd`, `Tarih`, `SablonSurum`, `KayitSayisi`, `ImzaBirimSorumlusu`, `ImzaBelediyeBaskani`'dir; `[Parametre]` kullanımları Dictionary tanımlarıyla eşleşir.

## 9. Excel ve HTML

Yeni standart örneklerinde Excel ClosedXML ile veri tablosundan oluşturulur; `.frx`'ten otomatik türetilmez. Kolon/başlık eşlemesi elle korunur. Tek kütüphaneye indirgeme, farklı lisans koşulları ve bakım yolları arasındaki belirsizliği azaltır.

- Metin hücreleri, kullanıcı/veri kaynağından gelen serbest metin dahil, açıkça metin türünde yazılır; başındaki `=`, `+`, `-`, `@` işaretleri formül olarak çalıştırılmaz.
- Toplam satırının formülü uygulamanın ürettiği formülle yazılabilir; bu kuralın istisnasıdır.
- Formül çalışmadığını doğrulamak için dışa aktarılan XLSX'te metin hücresi formül içermediği test edilir.
- HTML çıktısı kullanılıyorsa mevcut `RaporCiktiTuru.Html`/`IRaporServisi.Cikar(...)` sözleşmesiyle aynı yetki ve kayıt kapsamından üretilir.

> Bu metin kütüphane lisansı hakkında hukuki görüş değildir; kurulu paket sürüm ve lisans koşulları ayrıca kontrol edilir.

## 10. Hassas veri ve çıktı politikası

| Kural | Uygulama |
|---|---|
| IBAN/TCKN maskeleme | Hangi rollerin/çıktıların tam, hangilerinin maskeli değer göstereceği iş birimi ve veri sorumlusu kararı gerektirir. Karar verilmeden yeni maskeleme davranışı uydurulmaz. |
| Yetki/kapsam | PDF, önizleme, Excel ve HTML aynı authorization ve kayıt/birim filtresine tabidir. |
| Saklama | Çıktı ve denetim kayıtları kişisel veri içerebilir; saklama süresi, erişimi ve silme yöntemi belirlenmeden kalıcı depolama eklenmez. |
| Hassas cache | Ödeme talimatı ve personel raporları için varsayılan olarak kapalıdır. Açılacaksa kullanıcı, yetki kapsamı, veri sürümü ve invalidation anahtarı güvenli olmalıdır. |
| Denetim | Ödeme talimatı ile Puantaj/Mesai gibi personel verisi raporlarında çıktı denetim kaydı zorunlu gereksinim olarak değerlendirilir; hukuki/kurumsal politika ile kesinleştirilir. Diğer raporlarda isteğe bağlıdır. |

Ödeme talimatı için bankaya sunulan belgenin PDF/A veya e-imza gereksinimi olup olmadığı açık iş/uyum kararıdır; bu doküman yanıt varsaymaz.

## 11. Linux, font ve kültür

```dockerfile
# Debian/Ubuntu tabanlı bir imaj için örnek; dağıtıma göre paket adları değişebilir.
RUN apt-get update \
    && apt-get install -y --no-install-recommends fonts-liberation fontconfig \
    && rm -rf /var/lib/apt/lists/*
```

Globalization invariant ayarı açıksa imajda `tr-TR` kültür verisinin bulunduğunu doğrulayın. Türkçe dönüşümlerinde `CultureInfo.GetCultureInfo("tr-TR")` kullanın. Font paketinin kurulması PDF font gömme davranışını garanti etmez.

> ⚠️ **DOĞRULA:** `PDFSimpleExport` font gömme/alt kümeleme, filigran ve QR davranışını Linux'ta oluşturulan gerçek PDF ile sınayın. Bu doküman FastReport sürüm davranışını garanti etmez.

## 12. Performans, eşzamanlılık ve cache

- PDF üretimi mevcut controller akışında senkron olabilir; yük altında thread pool etkisini ölçmeden arka plan sistemine geçiş varsaymayın.
- Eşzamanlı rapor üretimine sınır ve işlem timeout'u belirlenmesi, ölçüme dayalı kapasite kararıdır. Bellek, CPU, cevap süresi, veri boyutu ve iptal davranışını test edin.
- Geçici dosyaları 15 dakika sonra silme örneği tek sunucuda uygulanabilir; çok sunuculu/depolama paylaşımlı ortamda dosyayı silen worker ve indirme yapan sunucu farklı olabilir. Paylaşımlı depolama veya merkezi yaşam döngüsü tasarlanmadan süreyi güvence saymayın.
- Cache anahtarı kullanıcıyı ve tüm veri kapsamını içermeli; verinin güncellenmesi cache'i geçersiz kılmalıdır. Kullanıcı/saat gibi değişken alanları içeren PDF'i kullanıcılar arasında paylaşmayın.
- Hassas raporlarda cache varsayılan olarak kapalıdır. Açılması ancak güvenlik değerlendirmesi ve ölçümle kararlaştırılır; istemci yanıtı `no-store` kalır.

## 15. Statik ve davranış testleri

Mevcut test projesi `gamabelmvc.PrsApi.Tests` ve xUnit kullanır. Testlerde proje kökünü çalışma dizinine bağlamayın; üst dizinlerde `.csproj` arayın:

```csharp
private static string ProjeKokuBul()
{
    var dizin = new DirectoryInfo(AppContext.BaseDirectory);
    while (dizin is not null)
    {
        if (File.Exists(Path.Combine(dizin.FullName, "gamabelmvc.csproj")))
            return dizin.FullName;
        dizin = dizin.Parent;
    }
    throw new DirectoryNotFoundException("gamabelmvc.csproj bulunamadı.");
}
```

Var olan örnek FRX'ler için dosya denetimi aşağıdaki dosyaları kullanır:

```csharp
[Theory]
[InlineData(@"Reports\Mesai\Mesai.Yatay.frx", true, 297, 210)]
[InlineData(@"Reports\Puantaj\Puantaj.Yatay.frx", true, 297, 210)]
[InlineData(@"Reports\StokSayim\StokSayim.Yatay.frx", true, 297, 210)]
public void Uygulanan_frx_dosyasi_mevcut_ve_a4(
    string goreliYol, bool landscape, int paperWidth, int paperHeight)
{
    var yol = Path.Combine(ProjeKokuBul(), goreliYol);
    Assert.True(File.Exists(yol), $"Şablon bulunamadı: {yol}");
    var doc = XDocument.Load(yol);
    var sayfa = doc.Descendants("ReportPage").Single();
    Assert.Equal(landscape.ToString().ToLowerInvariant(), (string?)sayfa.Attribute("Landscape"));
    Assert.Equal(paperWidth.ToString(CultureInfo.InvariantCulture), (string?)sayfa.Attribute("PaperWidth"));
    Assert.Equal(paperHeight.ToString(CultureInfo.InvariantCulture), (string?)sayfa.Attribute("PaperHeight"));
}
```

Ek kontroller (mevcut API/model ve test altyapısına uyarlanır):

1. Her FRX'teki `[Parametre]` token'ı Dictionary'de var; token listesinden total/kolon referansları hariç tutularak parametre çözümleme yapılır.
2. Eşleşen `Hdr*`/`Col*` nesnelerinin `Left` ve `Width` değerleri eşit; her nesne için `Left + Width <= kullanılabilir genişlik`.
3. Her `RaporKaydi` girdisinin FRX dosyası var; `ReferenceName` kök tablosu ve DataTable adı tanımın `Tablolar` değeriyle eşleşir.
4. Boş veriyle preview ve PDF hata vermeden açık boş durum üretir; gerçek `KayitSayisi` sıfır kalır.
5. Türkçe test verisi `ÇÖŞĞÜİ çöşğüı` PDF/Excel çıktısında korunur.
6. Yetkisiz istek 401, yetki kapsamı dışı istek uygulamanın politikasına göre 403 veya gizleme politikasıyla 404, olmayan kayıt 404 döner.
7. Geçersiz veya raporun desteklemediği `yon` HTTP 400 döndürür; mesaj desteklenen yönleri içerir.
8. Excel serbest metin hücresinde `=`, `+`, `-`, `@` ile başlayan değer formül değildir; toplam satırı formülü doğru aralığı toplar.

HTTP yetki/yön testleri integration test olmalıdır; örnek test listesi mevcut test projesinin gerçek controller/servis bağımlılıklarına göre uygulanır. Statik XML testleri Designer davranışını kanıtlamaz.

### 15.1 Elle doğrulama

FRX'i FastReport Designer'da açın; önizleme ve PDF üretin. Türkçe karakter, uzun açıklama, boş/dolu veri, sayfa kırılımı, başlık tekrarı, imza, gerekiyorsa logo/QR ve sayfa numaralarını kontrol edin. Designer veya PDF doğrulanamadıysa raporda açıkça belirtin.

## 18. Sık karşılaşılan hatalar

| Belirti | Kontrol |
|---|---|
| `Parametre bulunamadı` / tanımsız parametre | FRX'te kullanılan her `[Parametre]` Dictionary'de tanımlı mı; servis değer gönderiyor mu? |
| Veri kaynağı veya tablo adı eşleşmiyor | FRX `ReferenceName`, `RaporTanimi.Tablolar` ve DataSet/DataTable adı birebir mi? |
| Linux'ta font bulunamadı veya satır taşması | Font paketini ve gerçek PDF font/render davranışını kontrol edin. |
| Boş `BelgeNo` ile QR hatası/boş QR | Temel şablondan QR'ı çıkarın veya kurumsal varyantta yalnızca doğrulanmış, boş olmayan belge numarasıyla üretin. |
| Preview `PreparedPages.GetPageSize(0)` hatası | Boş DataBand'in sayfa oluşturmadığını kontrol edin; önizleme ve PDF'de gerçek kayıt sayısını koruyan placeholder/empty-state ekleyin. |
| Preview siyah yükleme dairesi | FastReport Web CSS/JS istekleri ve yayımlanmış statik dosya yollarını kontrol edin. |

