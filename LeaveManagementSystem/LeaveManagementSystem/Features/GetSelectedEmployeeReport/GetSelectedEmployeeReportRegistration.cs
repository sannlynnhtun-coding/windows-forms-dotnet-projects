using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetSelectedEmployeeReport;

#region Related declarations

public static class GetSelectedEmployeeReportRegistration
{
    public static IServiceCollection AddGetSelectedEmployeeReportFeature(this IServiceCollection services) => services.AddTransient<GetSelectedEmployeeReportService>();
}

#endregion
