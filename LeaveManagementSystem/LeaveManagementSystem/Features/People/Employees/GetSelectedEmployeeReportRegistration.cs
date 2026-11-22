using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class GetSelectedEmployeeReportRegistration
{
    public static IServiceCollection AddGetSelectedEmployeeReportFeature(this IServiceCollection services) => services.AddTransient<EmployeesGetSelectedEmployeeReportService>();
}

#endregion
