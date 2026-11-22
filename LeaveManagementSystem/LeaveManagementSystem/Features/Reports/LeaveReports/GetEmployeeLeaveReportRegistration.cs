using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Reports.LeaveReports;

#region Related declarations

public static class GetEmployeeLeaveReportRegistration
{
    public static IServiceCollection AddGetEmployeeLeaveReportFeature(this IServiceCollection services) => services.AddTransient<LeaveReportsGetEmployeeLeaveReportService>();
}

#endregion
