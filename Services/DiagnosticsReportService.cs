namespace CampusRouteLab.Services;

public class DiagnosticsReportService
{
    private readonly IAppInfoService _appInfo;
    private readonly IRequestContextService _reqCtx;
    private readonly ITransientMarkerService _transient;

    public DiagnosticsReportService(IAppInfoService appInfo, IRequestContextService reqCtx, ITransientMarkerService transient)
    {
        _appInfo = appInfo;
        _reqCtx = reqCtx;
        _transient = transient;
    }

    public object GenerateReport() => new
    {
        Singleton_AppId = _appInfo.AppInstanceId,
        Scoped_RequestId = _reqCtx.RequestId,
        Transient_MarkerId = _transient.MarkerId
    };
}