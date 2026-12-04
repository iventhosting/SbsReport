using System.Data;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using SbsReport.Models;
using SbsReport.Services;

namespace SbsReport;

public class SbsReportOptions
{
    /// <summary>
    /// Rapor .sbs dosyalarının saklanacağı klasör yolu. Boş bırakılırsa ContentRoot/Reports kullanılır.
    /// </summary>
    public string? ReportsDirectory { get; set; }

    /// <summary>
    /// Web Designer ve Viewer UI'ının yayınlanacağı URL öneki (varsayılan: /sbs-report).
    /// </summary>
    public string RoutePrefix { get; set; } = "/sbs-report";

    /// <summary>
    /// True yapılırsa /sbs-report ve API uçları ASP.NET Core Authorization ile korunur.
    /// </summary>
    public bool RequireAuthorization { get; set; }

    /// <summary>
    /// RequireAuthorization=true iken kullanılacak opsiyonel Policy adı (boşsa varsayılan auth policy).
    /// </summary>
    public string? AuthorizationPolicy { get; set; }
}

public static class SbsReportExtensions
{
    public static IServiceCollection AddSbsReport(this IServiceCollection services, Action<SbsReportOptions>? configure = null)
    {
        var options = new SbsReportOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<DemoDataService>();
        services.AddSingleton<ReportRenderEngine>();
        services.AddSingleton<ReportExportService>();
        services.AddSingleton<SbsReportEngine>();
        services.AddSingleton<ReportStorageService>();
        services.AddSingleton<SbsPreviewCache>();

        return services;
    }

    /// <summary>
    /// Web Designer önizlemesine ve sunucu tarafı dışa aktarmaya host uygulamanın verisini bağlar.
    /// Örnek: builder.Services.AddSbsReportDataProvider&lt;PersonelVeriSaglayici&gt;();
    /// </summary>
    public static IServiceCollection AddSbsReportDataProvider<TProvider>(this IServiceCollection services)
        where TProvider : class, ISbsReportDataProvider
    {
        services.AddSingleton<ISbsReportDataProvider, TProvider>();
        return services;
    }

    /// <summary>
    /// Web Designer önizlemesine ve sunucu tarafı dışa aktarmaya veriyi bir temsilciyle bağlar.
    /// Örnek: builder.Services.AddSbsReportDataProvider(async (rapor, ct) => await VeriOku(ct));
    /// </summary>
    public static IServiceCollection AddSbsReportDataProvider(this IServiceCollection services,
        Func<SbsReportDocument, CancellationToken, Task<DataSet?>> load)
    {
        services.AddSingleton<ISbsReportDataProvider>(new DelegateSbsReportDataProvider(load));
        return services;
    }

    public static IApplicationBuilder UseSbsReport(this IApplicationBuilder app, string? routePrefix = null)
    {
        var options = app.ApplicationServices.GetRequiredService<SbsReportOptions>();
        var prefix = (routePrefix ?? options.RoutePrefix).TrimEnd('/');
        if (string.IsNullOrEmpty(prefix))
            prefix = "/sbs-report";

        app.UseStaticFiles();

        if (app is IEndpointRouteBuilder endpoints)
        {
            MapSbsEndpoints(endpoints, prefix, options);
        }

        return app;
    }

    public static void MapSbsEndpoints(IEndpointRouteBuilder endpoints, string prefix = "/sbs-report", SbsReportOptions? options = null)
    {
        prefix = prefix.TrimEnd('/');
        var group = endpoints.MapGroup(prefix);
        if (options?.RequireAuthorization == true)
        {
            if (!string.IsNullOrWhiteSpace(options.AuthorizationPolicy))
                group.RequireAuthorization(options.AuthorizationPolicy);
            else
                group.RequireAuthorization();
        }

        // Serve embedded UI files directly so NuGet consumers need zero extra static-file config
        group.MapGet("/", () => ServeEmbeddedAsset("index.html", "text/html; charset=utf-8"));
        group.MapGet("/styles.css", () => ServeEmbeddedAsset("styles.css", "text/css; charset=utf-8"));
        group.MapGet("/i18n.js", () => ServeEmbeddedAsset("i18n.js", "application/javascript; charset=utf-8"));
        group.MapGet("/app.js", () => ServeEmbeddedAsset("app.js", "application/javascript; charset=utf-8"));
        group.MapGet("/favicon.ico", () => ServeEmbeddedAsset("favicon.ico", "image/x-icon"));
        endpoints.MapGet("/favicon.ico", () => ServeEmbeddedAsset("favicon.ico", "image/x-icon"));

        var api = group.MapGroup("/api");

        api.MapGet("/reports", (ReportStorageService storage) =>
            Results.Ok(storage.ListReports()));

        api.MapGet("/reports/{name}", (string name, ReportStorageService storage) =>
        {
            var doc = storage.LoadReport(name);
            return doc is null ? Results.NotFound(new { error = "Rapor bulunamadı." }) : Results.Ok(doc);
        });

        api.MapPost("/reports/{name}", (string name, SbsReportDocument doc, ReportStorageService storage) =>
        {
            storage.SaveReport(name, doc);
            return Results.Ok(new { saved = true, name = doc.Name, fileName = doc.Name + ".sbs" });
        });

        api.MapDelete("/reports/{name}", (string name, ReportStorageService storage) =>
        {
            return storage.DeleteReport(name)
                ? Results.Ok(new { deleted = true })
                : Results.NotFound(new { error = "Rapor bulunamadı." });
        });

        api.MapPost("/reports/render", async (RenderRequest request, HttpContext http, ReportRenderEngine engine, ReportStorageService storage, SbsPreviewCache cache) =>
        {
            var provider = http.RequestServices.GetService<ISbsReportDataProvider>();
            var (rendered, dataLoadMs) = await RenderWithDataAsync(request, engine, storage, provider, http.RequestAborted);
            var total = rendered.Pages.Count;
            var window = request.PageWindow is > 0 ? request.PageWindow.Value : 0;
            if (window == 0 || total <= window)
                return Results.Ok(PreviewResult.From(rendered, rendered.Pages, 0, null, dataLoadMs));

            var id = cache.Add(rendered);
            return Results.Ok(PreviewResult.From(rendered, rendered.Pages.GetRange(0, window), 0, id, dataLoadMs));
        });

        // Büyük önizlemelerde sayfa penceresi: /reports/render/{renderId}/pages?from=0&count=50
        api.MapGet("/reports/render/{renderId}/pages", (string renderId, int? from, int? count, SbsPreviewCache cache) =>
        {
            var rendered = cache.Get(renderId);
            if (rendered is null) return Results.NotFound(new { error = "Önizleme süresi doldu, yenileyin." });
            var total = rendered.Pages.Count;
            var start = Math.Clamp(from ?? 0, 0, Math.Max(0, total - 1));
            var take = Math.Clamp(count ?? 50, 1, 200);
            take = Math.Min(take, total - start);
            return Results.Ok(PreviewResult.From(rendered, rendered.Pages.GetRange(start, take), start, renderId, null));
        });

        api.MapPost("/reports/export/{format}", async (string format, RenderRequest request, HttpContext http, ReportRenderEngine engine, ReportExportService exporter, ReportStorageService storage) =>
        {
            var provider = http.RequestServices.GetService<ISbsReportDataProvider>();
            var (rendered, _) = await RenderWithDataAsync(request, engine, storage, provider, http.RequestAborted);
            var (bytes, contentType, ext) = exporter.Export(rendered, format);
            var fileName = (string.IsNullOrWhiteSpace(request.Report.Name) ? "Rapor" : request.Report.Name) + ext;
            return Results.File(bytes, contentType, fileName);
        });

        api.MapGet("/datasources/demo", (DemoDataService demo) =>
            Results.Ok(demo.GetAvailableDemoDataSources()));

        api.MapGet("/datasources/demo/{name}/rows", (string name, DemoDataService demo) =>
        {
            var rows = demo.ResolveRows(new SbsReportDocument(), name, null);
            return Results.Ok(rows);
        });
    }

    /// <summary>İstekte veri yoksa host veri sağlayıcısından DataSet alır ve raporu çizer.</summary>
    private static async Task<(RenderedReport Rendered, double? DataLoadMs)> RenderWithDataAsync(
        RenderRequest request, ReportRenderEngine engine, ReportStorageService storage, ISbsReportDataProvider? provider, CancellationToken ct)
    {
        SbsReportDocument? masterDoc = null;
        if (!string.IsNullOrWhiteSpace(request.Report.MasterReportName) &&
            !string.Equals(request.Report.MasterReportName, request.Report.Name, StringComparison.OrdinalIgnoreCase))
        {
            masterDoc = storage.LoadReport(request.Report.MasterReportName);
        }

        if ((request.Data is null || request.Data.Count == 0) && provider is not null)
        {
            var sw = Stopwatch.StartNew();
            var dataSet = await provider.GetDataAsync(request.Report, ct);
            sw.Stop();
            if (dataSet is { Tables.Count: > 0 })
                return (engine.Render(request.Report, dataSet, null, masterDoc), Math.Round(sw.Elapsed.TotalMilliseconds, 1));
        }

        return (engine.Render(request.Report, request.Data, masterDoc), null);
    }

    private static IResult ServeEmbeddedAsset(string fileName, string contentType)
    {
        var assembly = typeof(SbsReportExtensions).Assembly;
        var resourceName = $"SbsReport.wwwroot.{fileName}";
        var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
            return Results.NotFound($"Asset not found: {resourceName}");
        return Results.Stream(stream, contentType);
    }
}

public class RenderRequest
{
    public SbsReportDocument Report { get; set; } = new();
    public Dictionary<string, List<Dictionary<string, JsonElement>>>? Data { get; set; }

    /// <summary>
    /// Önizleme için ilk yanıtta dönecek en fazla sayfa sayısı. Rapor daha uzunsa kalan sayfalar
    /// /reports/render/{renderId}/pages ile parça parça alınır. Boşsa tüm sayfalar döner.
    /// </summary>
    public int? PageWindow { get; set; }
}

/// <summary>Önizleme yanıtı: RenderedReport alanları + sayfa penceresi bilgisi.</summary>
public class PreviewResult
{
    public string ReportName { get; set; } = string.Empty;
    public double PageWidthMm { get; set; }
    public double PageHeightMm { get; set; }
    public double RenderTimeMs { get; set; }
    public double? DataLoadMs { get; set; }
    public SbsWatermark? Watermark { get; set; }
    public int TotalPages { get; set; }
    public int PageOffset { get; set; }
    public string? RenderId { get; set; }
    public List<RenderedPage> Pages { get; set; } = new();

    internal static PreviewResult From(RenderedReport r, List<RenderedPage> pages, int offset, string? renderId, double? dataLoadMs) => new()
    {
        ReportName = r.ReportName,
        PageWidthMm = r.PageWidthMm,
        PageHeightMm = r.PageHeightMm,
        RenderTimeMs = r.RenderTimeMs,
        DataLoadMs = dataLoadMs,
        Watermark = r.Watermark,
        TotalPages = r.Pages.Count,
        PageOffset = offset,
        RenderId = renderId,
        Pages = pages,
    };
}
