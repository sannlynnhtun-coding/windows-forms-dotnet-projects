using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.People.Employees;

#region Related declarations

public static class DeleteEmployeeRegistration
{
    public static IServiceCollection AddDeleteEmployeeFeature(this IServiceCollection services) => services.AddTransient<EmployeesDeleteEmployeeService>();
}

#endregion
