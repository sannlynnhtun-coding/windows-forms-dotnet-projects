using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Reports.ActivityLogs;

#region Related declarations

public static class GetActivityLogsReportRegistration
{
    public static IServiceCollection AddGetActivityLogsReportFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmLogs>()
        .AddTransient<ActivityLogsGetActivityLogsReportService>();
}

#endregion
