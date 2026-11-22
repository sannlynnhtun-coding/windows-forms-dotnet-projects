using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetActivityLogsReport;

#region Related declarations

public static class GetActivityLogsReportRegistration
{
    public static IServiceCollection AddGetActivityLogsReportFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmLogs>()
        .AddTransient<GetActivityLogsReportService>();
}

#endregion
