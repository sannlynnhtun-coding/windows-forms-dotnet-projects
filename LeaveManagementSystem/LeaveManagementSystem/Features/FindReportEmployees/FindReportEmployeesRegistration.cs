using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.FindReportEmployees;

#region Related declarations

public static class FindReportEmployeesRegistration
{
    public static IServiceCollection AddFindReportEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<LeaveManagementSystem.frmReports>()
        .AddTransient<FindReportEmployeesService>();
}

#endregion
