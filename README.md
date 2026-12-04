<div align="center">

<img src="https://raw.githubusercontent.com/iventhosting/SbsReport/main/assets/banner.svg" alt="SbsReport Banner" width="100%" />

<br/><br/>

[![NuGet Version](https://img.shields.io/nuget/v/SbsReport?style=for-the-badge&logo=nuget&color=004880)](https://www.nuget.org/packages/SbsReport)
[![NuGet Downloads](https://img.shields.io/nuget/dt/SbsReport?style=for-the-badge&logo=nuget&color=0ea5e9)](https://www.nuget.org/packages/SbsReport)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Zero Dependencies](https://img.shields.io/badge/Dependencies-ZERO-10b981?style=for-the-badge&logo=checkmarx&logoColor=white)](#-neden-sbsreport)
[![License: MIT](https://img.shields.io/badge/License-MIT-f59e0b?style=for-the-badge)](LICENSE)
[![GitHub Stars](https://img.shields.io/github/stars/iventhosting/SbsReport?style=for-the-badge&logo=github&color=6366f1)](https://github.com/iventhosting/SbsReport/stargazers)

<h3>
  🚀 Sıfır harici bağımlılıklı, saf C# .NET 10 raporlama motoru, gömülü <b>Web Designer IDE</b> ve <b>100.000 satırı 5.2 saniyede</b> PDF/Excel'e çeviren kurumsal baskı kütüphanesi.
</h3>

<p>
  <a href="#-hızlı-başlangıç"><b>⚡ Hızlı Başlangıç</b></a> ·
  <a href="#-performans-benchmark-3836--100000-satır"><b>📊 Benchmarklar</b></a> ·
  <a href="#-gömülü-web-designer-ide"><b>🎨 Web Designer</b></a> ·
  <a href="#-11-yerel-dışa-aktarma-formatı"><b>📦 Export Formatları</b></a> ·
  <a href="#-detaylı-dokümantasyon"><b>📖 Dokümantasyon</b></a>
</p>

</div>

---

## ✨ Neden SbsReport?

Kurumsal .NET projelerinde raporlama için yüksek lisans bedelleri ödemek, Chromium/wkhtmltopdf süreçleri yönetmek veya SkiaSharp/GDI+ native DLL bağımlılıklarıyla uğraşmak zorunda değilsiniz.

| Özellik | SbsReport | Geleneksel Ticari / Native Motorlar |
| :--- | :---: | :---: |
| **Harici NuGet / Native Bağımlılık** | ✅ **0 (Saf C# .NET 10)** | ❌ Skia / Chromium / GDI+ / Lisans DLL |
| **Lisans & Maliyet** | ✅ **%100 Açık Kaynak (MIT)** | ❌ Yüksek geliştirici/sunucu lisansı |
| **Gömülü Web Designer IDE** | ✅ **Tek satır `app.UseSbsReport()`** | ⚠️ Ayrı paket / ek ücret |
| **PDF Boyutu (TrueType Subsetting)** | ✅ **24.9 KB** (1 syf) · **590 KB** (3.8k satır) | ⚠️ 49 KB – 3+ MB |
| **Gerçek OOXML Excel (`.xlsx`)** | ✅ **Uyarı vermeden doğrudan açılır** | ⚠️ Sıklıkla 3. parti kütüphane gerekir |
| **100.000 Satır Stres Performansı** | ✅ **5.2 sn · 1.59 GB RAM · 14.0 MB PDF** | ❌ 11–15+ sn · 9+ GB RAM |
| **İkili Snapshot (`.sbsdoc`)** | ✅ **316 KB** (3.8k) · **7.98 MB** (100k) | ❌ 8.6 MB – 225+ MB |
| **Tam Türkçe Karakter & Arama** | ✅ **1-Byte Win1254 + Unicode CID + `/ToUnicode`** | ⚠️ Encoding / font sorunları |

---

## 🎬 Canlı Test: PostgreSQL'den 100.000 Satır, Designer Önizlemesi

<img src="https://raw.githubusercontent.com/iventhosting/SbsReport/main/assets/canli-100k-onizleme.gif" alt="SbsReport Designer: PostgreSQL'den 100.000 satır, 5.883 sayfa önizleme" width="100%" />

Gerçek ekran kaydı (kesintisiz, hızlandırmasız): PostgreSQL'deki 100.000 satırlık tablo `AddSbsReportDataProvider` ile Designer'a bağlanır; Önizleme'ye basınca veritabanı okuma **0,23 sn**, 5.883 sayfaya dizme **1,24 sn**. "Sayfaya git" ile 5883. sayfa anında açılır; aynı raporun tamamı PDF olarak (12,8 MB) **6,6 sn**'de iner. *Intel Core i5-14400 · 16 GB · .NET 10 Release · PostgreSQL 17 (Docker) · çalışan sunucu · kurgusal veri.*

---

## 📊 Performans Benchmark (`3.836` & `100.000` Satır)

Gerçek 9 kolonlu kurumsal personel listesi + Master Header/Footer şablonu üzerinde, `.NET 10 Release` derlemesiyle ölçülmüştür:

| Senaryo | Cold-Start | Warm Baskı | Snapshot → PDF | Snapshot → Excel (`.xlsx`) | Bellek (GC Alloc) | Snapshot Boyutu | PDF Boyutu |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Tek Sayfa Form (1 Kayıt)** | ~120 ms | ~18 ms | ~10 ms | ~8 ms | **~2 MB** | **1.6 KB** | **24.9 KB** |
| **Orta/Büyük Liste (3.836 Satır · 226 Syf)** | **554 ms** | **276 ms** | **184 ms** | **162 ms** (`208 KB`) | **64.1 MB** | **316 KB** | **590.7 KB** |
| **Ağır Stres Testi (100.000 Satır · 5.883 Syf)** | **5.20 sn** | **5.15 sn** | **3.95 sn** | **2.09 sn** (`5.23 MB`) | **1.59 GB** | **7.98 MB** | **14.04 MB** |

> 💡 **Sıfır Kayıplı Snapshot:** İlk üretilen PDF ile sonradan `ExportFromSnapshot(snap, "pdf")` üzerinden üretilen PDF **%100 byte-byte aynıdır**. Veritabanını tekrar sorgulamadan tek snapshot'tan anında PDF, Excel (`.xlsx`), Word, HTML veya CSV alabilirsiniz.

---

## 🏗️ Mimari Akış

```mermaid
flowchart LR
    DS["DataSet / DataTable\n(Zero-JSON Hızlı Yol)"] --> RE["ReportRenderEngine\n(Master Form + Bant Motoru)"]
    RE --> SC["SbsSnapshotCodec\n(SBSS Binary + String Intern + GZip)"]
    RE --> PW["SbsPdfWriter\n(Saf C# PDF 1.4 + glyf Subsetting)"]
    SC -->|"ExportFromSnapshot"| PW
    SC -->|"ExportFromSnapshot"| XL["ExportXlsx\n(Gerçek OOXML .xlsx ZipArchive)"]
    SC -->|"ExportFromSnapshot"| EX["HTML · Word · CSV · RTF\nTXT · XML · JSON · SVG"]
```

---

## ⚡ Hızlı Başlangıç

### 1. NuGet Paketini Kurun

```bash
dotnet add package SbsReport
```

### 2. ASP.NET Core `Program.cs` Entegrasyonu (2 Satır)

```csharp
using SbsReport;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSbsReport(options =>
{
    options.ReportsDirectory = Path.Combine(builder.Environment.ContentRootPath, "Reports");
    options.RoutePrefix = "/sbs-report";
    // Opsiyonel: Üretim ortamında oturum/politika zorunluluğu
    // options.RequireAuthorization = true;
    // options.AuthorizationPolicy = "ReportManagement";
});

var app = builder.Build();
app.UseSbsReport(); // Web Designer IDE & Viewer hazır!
app.Run();
```

Tarayıcınızdan **`/sbs-report`** adresine gidin — gömülü Web Designer IDE anında açılır.

#### Designer Önizlemesini Kendi Veritabanınıza Bağlayın (Veri Sağlayıcı)

Web Designer önizlemesi ve sunucu tarafı dışa aktarma, istekte veri gönderilmediğinde host uygulamanızın veri sağlayıcısını çağırır. DataSet içindeki tablo adı raporun veri kaynağı adıyla eşleştirilir (tek tablo varsa otomatik bağlanır); `null` dönerseniz rapor kendi satır içi/demo verisiyle çizilir.

```csharp
builder.Services.AddSbsReportDataProvider(async (rapor, ct) =>
{
    if (rapor.Name != "personel_listesi") return null;

    await using var db = new NpgsqlConnection(connectionString);
    await db.OpenAsync(ct);
    var tablo = new DataTable("SqlDataSource1");
    tablo.Load(await new NpgsqlCommand("SELECT ... FROM personel ORDER BY id", db).ExecuteReaderAsync(ct));
    var veri = new DataSet();
    veri.Tables.Add(tablo);
    return veri;
});
// veya sınıf olarak: builder.Services.AddSbsReportDataProvider<PersonelVeriSaglayici>();  (ISbsReportDataProvider)
```

Büyük raporlarda önizleme sayfa penceresiyle çalışır: tarayıcıya ilk 40 sayfa gelir, diğer sayfalar (ör. 5.883 sayfalık 100.000 satırlık rapor) "Sayfaya git" kutusu veya Önceki/Sonraki ile sunucudan parça parça istenir. Yazdır/PDF ve Excel düğmeleri bu durumda raporun tamamını sunucuda üretir.

### 3. C# Kodundan Headless Rapor Basma (`DataSet` → PDF & Excel)

```csharp
using System.Data;
using SbsReport.Services;

// 1. Tek seferde Snapshot + PDF üret (Zero-JSON DataSet hızlı yolu)
var (snapshotBytes, pdfBytes) = sbsEngine.RenderHeadless(
    reportTemplatePath: "Reports/sozlesmeli_personel_listesi.sbs",
    parameters: new Dictionary<string, object> { ["KurumAdi"] = "İl Sağlık Müdürlüğü" },
    dataSet: myDataSet);

// 2. Veritabanına tekrar gitmeden Snapshot'tan anında Excel (.xlsx), Word veya HTML al!
byte[] excelBytes = sbsEngine.ExportFromSnapshot(snapshotBytes, "xlsx");
byte[] htmlBytes  = sbsEngine.ExportFromSnapshot(snapshotBytes, "html");
```

---

## 🎨 Gömülü Web Designer IDE

Tek bir NuGet paketiyle uygulamanızın içine gömülen tam teşekküllü sürükle-bırak rapor tasarımcısı:

- **Bant Mimarisi:** `ReportTitle`, `PageHeader`, `GroupHeader`, `Header`, `Data` (çok sütunlu `Columns` 1–12), `Table`, `HierarchicalData`, `EmptyBand`, `OverlayBand`, `Footer`, `GroupFooter`, `ReportSummary`, `PageFooter` — **sürükle-bırak ile bant sıralama**, klavye okları ve fare tutamacıyla **üst üste binmeyen yükseklik ayarlama**.
- **Master Form Kalıtımı:** Kurumsal antet ve altbilgiyi tek bir Master şablonda (`IsMasterTemplate = true`) tanımlayın; tüm raporlar otomatik miras alsın.
- **Zengin Bileşenler:** Metin (`AllowHtmlTags`, `GrowToHeight`, `ShrinkFontToFit`, `ProcessingDuplicates`, `HideZeros`), **`TextInCells`** (TC/IBAN karakter kutucukları), Giriş Kutusu (çok satırlı HTML destekli), Onay Kutusu, Radyo, Açılır Liste, Tarih Seçici, İmza, Buton, Resim/Logo (`ImageFit`), Şekil, Çizgi, Barkod/QR, Grafik, Etkileşimli Tablo (`+Satır/+Sütun`), Panel.
- **Kurumsal IDE Araçları:** Canlı **Rapor Denetleyici**, **Stil Tasarımcısı**, **Kenarlık Ayarları**, sabit boyutlu **Sayfa Yapısı** ve **İfade Düzenleyici**, **Hesaplanan Sütunlar**, kompakt 3 sekmeli Şeffaf destekli renk paleti (`Palet` / `Web` / `Özel`), canlı özellik arama/filtreleme ve alfabetik sıralama, 4 ayrı sağ tık menüsü (Obje / Bant / Sayfa / Sözlük), tıklayınca anında görünen 8 boyutlandırma tutamacı, **`Shift+Ok`** ızgara adımı boyutlandırma / **`Ctrl+Ok`** taşıma, Açık/Koyu tema ve canlı **TR / EN** dil desteği.

---

## 📦 12 Yerel Dışa Aktarma Formatı

| Format | Uzantı | Özellik |
| :--- | :---: | :--- |
| **PDF 1.4** | `.pdf` | Saf C# `SbsPdfWriter`, TrueType `glyf/loca` font subsetting, 1-byte Türkçe Win1254 + Unicode CID, `/ToUnicode` |
| **Excel** | `.xlsx` | Gerçek ECMA-376 OOXML ZIP paketi (`ZipArchive`), gerçek sayısal hücre (`#,##0.00`), kimlik/tarih koruması, otomatik sütun genişliği |
| **Word** | `.docx` / `.doc` | Gerçek ECMA-376 OOXML Word (`.docx`) ve ofis uyumlu `.doc` çıktısı |
| **HTML5** | `.html` | Birebir `mm` koordinatlı, XSS korumalı `AllowHtmlTags` ve `@media print` + `print-color-adjust: exact` yazdırma destekli |
| **Snapshot** | `.sbsdoc` | `SBSS` ikili format + String Interning + GZip (28x daha küçük) |
| **CSV** | `.csv` | UTF-8 BOM + `;` ayraç (Türkçe Excel doğrudan bozulmadan açar) |
| **RTF / TXT / XML / JSON / SVG** | `.rtf` `.txt` `.xml` `.json` `.svg` | Entegrasyon, arşivleme ve vektör önizleme formatları |

---

## 🧮 İfade Motoru ve Sistem Değişkenleri

<details>
<summary><b>Desteklenen ifade, toplama fonksiyonları ve sistem değişkenlerini görüntüle</b></summary>

- **Veri Alanları:** `{SqlDataSource1.AD_SOYAD}`, `{Data.UNVAN}` (Türkçe karakter ve büyük/küçük harf duyarsız)
- **Türkçe Yazıyla Tutar & Sayı:** `{ToCurrencyWordsTr(Sum(Data.TUTAR))}`, `{ToWordsTr(Data.ADET)}`
- **Toplama & Analiz Fonksiyonları:** `Sum`, `Count`, `Avg`, `Min`, `Max`, `CountDistinct`, `SumDistinct`, `RunningSum`, `RunningCount`, `Median`, `First`, `Last`
- **Metin, Tarih, Mantık & Matematik:** `IIF`, `Switch`, `Choose`, `Format`, `Left`, `Right`, `Substring`, `Replace`, `ProperCase`, `DateDiff`, `MonthName`, `AddDays`, `Ceiling`, `Floor`, `Pow`, `Sqrt`
- **Sistem Değişkenleri:** `{PageNumber}`, `{TotalPageCount}`, `{PageNofM}`, `{IsFirstPage}`, `{IsLastPage}`, `{Line}`, `{GroupLine}`, `{LineThrough}`, `{Today}`, `{Time}`, `{ReportName}`

</details>

<details>
<summary><b>Web Designer Kısayol Tuşları</b></summary>

| Kısayol | İşlev |
| :--- | :--- |
| `Ctrl + S` | Raporu kaydet |
| `Ctrl + Z` / `Ctrl + Y` | Geri al / Yinele |
| `Ctrl + C` / `Ctrl + V` | Seçili bileşeni kopyala / yapıştır |
| `Delete` | Seçili bileşeni sil |
| `Ctrl + ↑ ↓ ← →` (veya `↑ ↓ ← →`) | Bileşeni ızgara adımı kadar taşı |
| `Shift + ↑ ↓ ← →` | Seçili bileşenin genişlik / yüksekliğini ızgara adımı kadar büyüt / küçült |

</details>

---

## 📖 Detaylı Dokümantasyon

- [🚀 Başlangıç Rehberi](docs/getting-started.md)
- [🎨 Web Designer & Master Form Kullanımı](docs/web-designer.md)
- [⚙️ Headless Render & Snapshot Mimarisi](docs/headless-rendering.md)
- [🔌 API & Endpoint Referansı](docs/api-reference.md)
- [📝 Sürüm Geçmişi (CHANGELOG)](CHANGELOG.md)

---

## 🤝 Katkıda Bulunma, Geliştirici & Lisans

<table>
  <tr>
    <td align="center" width="120">
      <a href="https://github.com/iventhosting">
        <img src="https://raw.githubusercontent.com/iventhosting/SbsReport/main/assets/avatar.jpg" width="90" alt="Serdar ÖZDEMİR" />
      </a>
    </td>
    <td>
      <b>Serdar ÖZDEMİR</b> (<a href="https://github.com/iventhosting">@iventhosting</a>)<br/>
      Senior .NET Architect &amp; Creator of <b>SbsReport</b><br/>
      Katkılarınız memnuniyetle karşılanır! Ayrıntılar için <a href="CONTRIBUTING.md">CONTRIBUTING.md</a> dosyasına göz atabilirsiniz.<br/>
      Bu proje <a href="LICENSE"><b>MIT Lisansı</b></a> altında açık kaynak olarak sunulmaktadır.
    </td>
  </tr>
</table>

<div align="center">

<br/>

⭐ **SbsReport işinize yaradıysa GitHub'da yıldız vererek destek olabilirsiniz!** ⭐

[![Star History Chart](https://api.star-history.com/svg?repos=iventhosting/SbsReport&type=Date)](https://star-history.com/#iventhosting/SbsReport&Date)

</div>
