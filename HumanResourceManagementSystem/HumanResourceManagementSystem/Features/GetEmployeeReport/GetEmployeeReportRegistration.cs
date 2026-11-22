using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetEmployeeReport;

#region Related declarations

public static class GetEmployeeReportRegistration
{
    public static IServiceCollection AddGetEmployeeReportFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Emp_RPT>()
        .AddTransient<GetEmployeeReportService>();
}

#endregion
