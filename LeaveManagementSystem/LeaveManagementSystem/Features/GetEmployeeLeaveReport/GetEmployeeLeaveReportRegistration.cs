using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetEmployeeLeaveReport;

#region Related declarations

public static class GetEmployeeLeaveReportRegistration
{
    public static IServiceCollection AddGetEmployeeLeaveReportFeature(this IServiceCollection services) => services.AddTransient<GetEmployeeLeaveReportService>();
}

#endregion
