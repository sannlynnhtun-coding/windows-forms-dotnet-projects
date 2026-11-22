using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetAllEmployeesReport;

#region Related declarations

public static class GetAllEmployeesReportRegistration
{
    public static IServiceCollection AddGetAllEmployeesReportFeature(this IServiceCollection services) => services.AddTransient<GetAllEmployeesReportService>();
}

#endregion
