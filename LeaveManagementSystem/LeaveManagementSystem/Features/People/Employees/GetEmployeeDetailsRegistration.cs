using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class GetEmployeeDetailsRegistration
{
    public static IServiceCollection AddGetEmployeeDetailsFeature(this IServiceCollection services) => services.AddTransient<EmployeesGetEmployeeDetailsService>();
}

#endregion
