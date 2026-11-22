using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Shared.ActivityLogReads;

#region Related declarations

public static class GetActivityLogsReportRegistration
{
    public static IServiceCollection AddGetActivityLogsReportFeature(this IServiceCollection services) => services

        .AddTransient<ActivityLogReadsGetActivityLogsReportService>();
}

#endregion
