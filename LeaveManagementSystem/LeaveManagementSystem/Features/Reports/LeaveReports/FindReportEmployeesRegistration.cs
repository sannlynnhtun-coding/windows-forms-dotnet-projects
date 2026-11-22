using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Reports.LeaveReports;

#region Related declarations

public static class FindReportEmployeesRegistration
{
    public static IServiceCollection AddFindReportEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmReports>()
        .AddTransient<LeaveReportsFindReportEmployeesService>();
}

#endregion
