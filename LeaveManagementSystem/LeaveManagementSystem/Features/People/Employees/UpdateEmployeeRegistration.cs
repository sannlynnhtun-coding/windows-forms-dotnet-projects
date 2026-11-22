using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.People.Employees;

#region Related declarations

public static class UpdateEmployeeRegistration
{
    public static IServiceCollection AddUpdateEmployeeFeature(this IServiceCollection services) => services.AddTransient<EmployeesUpdateEmployeeService>();
}

#endregion
