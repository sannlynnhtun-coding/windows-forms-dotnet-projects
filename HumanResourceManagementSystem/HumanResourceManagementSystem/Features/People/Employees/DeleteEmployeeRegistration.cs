using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Employees;

#region Related declarations

public static class DeleteEmployeeRegistration
{
    public static IServiceCollection AddDeleteEmployeeFeature(this IServiceCollection services) => services.AddTransient<EmployeesDeleteEmployeeService>();
}

#endregion
