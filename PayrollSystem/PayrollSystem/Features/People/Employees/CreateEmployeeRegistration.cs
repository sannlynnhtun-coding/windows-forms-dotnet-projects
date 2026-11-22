using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.People.Employees;

#region Related declarations

public static class CreateEmployeeRegistration
{
    public static IServiceCollection AddCreateEmployeeFeature(this IServiceCollection services) => services.AddTransient<EmployeesCreateEmployeeService>();
}

#endregion
