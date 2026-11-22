using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class GetAllEmployeesReportRegistration
{
    public static IServiceCollection AddGetAllEmployeesReportFeature(this IServiceCollection services) => services.AddTransient<EmployeesGetAllEmployeesReportService>();
}

#endregion
