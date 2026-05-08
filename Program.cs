using CampusRouteLab.Middleware;
using CampusRouteLab.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCampusServices();

var app = builder.Build();

app.UseRequestAudit();

// Бизнес-маршруты
app.MapGet("/", () => Results.Text("CampusRouteLab\nРазделы: /students, /reports, /portal, /files, /routes, /diag", "text/plain; charset=utf-8"));
app.MapGet("/students", (IStudentCatalogService catalog) =>
{
    var data = catalog.GetGroupNames().Select(g => new { Group = g, Count = catalog.GetStudentsByGroup(g).Count() });
    return Results.Json(data);
});

app.MapGet("/students/{group}", (string group, IStudentCatalogService catalog) =>
    Results.Json(new { Group = group, Students = catalog.GetStudentsByGroup(group) }));

app.MapGet("/students/{group}/{id}", (string group, string id, IStudentCatalogService catalog) =>
{
    var student = catalog.GetStudentById(group, id);
    return student is not null ? Results.Json(student) : Results.NotFound();
});

app.MapGet("/reports/{section?}", (string? section) =>
{
    section ??= "overview";
    return Results.Text($"Отчёт для раздела: {section}");
});

app.MapGet("/portal/{module=home}/{page=index}/{id?}", (string module, string page, string? id) =>
    Results.Text($"Module: {module} | Page: {page} | ID: {id ?? "null"}"));

app.MapGet("/files/{**path}", (string path) =>
    Results.Text($"Catch-all захватил: {path}"));

// Вынесенный обработчик
app.MapGet("/routes", ShowRegisteredRoutes);

// Диагностические маршруты
app.MapGet("/diag/lifetimes", (IAppInfoService appInfo, IRequestContextService reqCtx, ITransientMarkerService trans, DiagnosticsReportService report) =>
    Results.Json(new
    {
        Direct_Injection = new { appInfo.AppInstanceId, reqCtx.RequestId, trans.MarkerId },
        Via_ReportService = report.GenerateReport()
    }));

app.MapGet("/diag/lifetimes/check", (IServiceProvider sp) =>
{
    var t1 = sp.GetRequiredService<ITransientMarkerService>();
    var t2 = sp.GetRequiredService<ITransientMarkerService>();
    return Results.Json(new { Transient_1 = t1.MarkerId, Transient_2 = t2.MarkerId, Are_Different = t1.MarkerId != t2.MarkerId });
});

app.MapGet("/diag/request-services", (HttpContext context) =>
{
    var svc = context.RequestServices.GetRequiredService<IRequestContextService>();
    return Results.Json(new { RequestId = svc.RequestId, ResolvedVia = "HttpContext.RequestServices" });
});

app.MapGet("/diag/app-services", () =>
{
    var svc = app.Services.GetRequiredService<IAppInfoService>();
    return Results.Json(new { svc.AppInstanceId, svc.StartedAt, ResolvedVia = "app.Services" });
});

app.Run();

// Отдельный метод для демонстрации выноса логики
static IResult ShowRegisteredRoutes(EndpointDataSource dataSource)
{
    var routes = dataSource.Endpoints
        .OfType<RouteEndpoint>()
        .Select(e => e.RoutePattern.RawText)
        .ToArray();
    return Results.Text(string.Join("\n", routes), "text/plain");
}