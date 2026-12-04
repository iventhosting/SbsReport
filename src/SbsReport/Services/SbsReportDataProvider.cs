using System.Collections.Concurrent;
using System.Data;
using SbsReport.Models;

namespace SbsReport.Services;

/// <summary>
/// Host uygulamanın rapora veri sağladığı nokta. Web Designer önizlemesi ve sunucu tarafı dışa aktarma,
/// istekte veri gönderilmediğinde bu sağlayıcıyı çağırır. DataSet içindeki tablo adları raporun veri kaynağı
/// adlarıyla (Türkçe karakter ve büyük/küçük harf duyarsız) eşleştirilir; tek tablo varsa otomatik bağlanır.
/// null dönerse rapor kendi satır içi verisiyle veya demo veriyle çizilir.
/// </summary>
public interface ISbsReportDataProvider
{
    Task<DataSet?> GetDataAsync(SbsReportDocument report, CancellationToken cancellationToken);
}

internal sealed class DelegateSbsReportDataProvider(Func<SbsReportDocument, CancellationToken, Task<DataSet?>> load) : ISbsReportDataProvider
{
    public Task<DataSet?> GetDataAsync(SbsReportDocument report, CancellationToken cancellationToken) => load(report, cancellationToken);
}

/// <summary>
/// Büyük raporların önizlemesi için çizilmiş raporu kısa süre bellekte tutar; tarayıcı sayfaları parça parça ister.
/// </summary>
public sealed class SbsPreviewCache
{
    // Büyük raporlar (ör. 100.000 satır) yüzlerce MB tutar: az kayıt, aynı raporun eski önizlemesi hemen bırakılır
    private const int MaxEntries = 2;
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);
    private readonly ConcurrentDictionary<string, (RenderedReport Report, DateTime Touched)> _items = new();

    public string Add(RenderedReport report)
    {
        Evict();
        foreach (var kv in _items)
            if (string.Equals(kv.Value.Report.ReportName, report.ReportName, StringComparison.OrdinalIgnoreCase))
                _items.TryRemove(kv.Key, out _);
        var id = Guid.NewGuid().ToString("N");
        _items[id] = (report, DateTime.UtcNow);
        while (_items.Count > MaxEntries)
        {
            var oldest = _items.OrderBy(kv => kv.Value.Touched).First().Key;
            _items.TryRemove(oldest, out _);
        }
        return id;
    }

    public RenderedReport? Get(string id)
    {
        Evict();
        if (!_items.TryGetValue(id, out var item)) return null;
        _items[id] = (item.Report, DateTime.UtcNow);
        return item.Report;
    }

    private void Evict()
    {
        var limit = DateTime.UtcNow - Lifetime;
        foreach (var kv in _items)
            if (kv.Value.Touched < limit) _items.TryRemove(kv.Key, out _);
    }
}
