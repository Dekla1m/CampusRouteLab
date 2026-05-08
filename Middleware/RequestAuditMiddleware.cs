namespace CampusRouteLab.Middleware;
using CampusRouteLab.Services;

public class RequestAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAppInfoService _appInfo;

    public RequestAuditMiddleware(RequestDelegate next, IAppInfoService appInfo)
    {
        _next = next;
        _appInfo = appInfo;
    }

    public async Task InvokeAsync(HttpContext context, IRequestContextService reqCtx, ITransientMarkerService trans)
    {
        if (context.Request.Path.StartsWithSegments("/diag"))
            Console.WriteLine($"[Audit] Diag-запрос. Scoped/Transient разрешены через InvokeAsync.");

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-App-Instance"] = _appInfo.AppInstanceId.ToString();
            context.Response.Headers["X-Request-Id"] = reqCtx.RequestId.ToString();
            context.Response.Headers["X-Transient-Id"] = trans.MarkerId.ToString();
            return Task.CompletedTask;
        });

        await _next(context);
    }
}