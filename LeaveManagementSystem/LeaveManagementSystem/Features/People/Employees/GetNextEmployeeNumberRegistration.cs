using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class GetNextEmployeeNumberRegistration
{
    public static IServiceCollection AddGetNextEmployeeNumberFeature(this IServiceCollection services) => services.AddTransient<EmployeesGetNextEmployeeNumberService>();
}

#endregion
