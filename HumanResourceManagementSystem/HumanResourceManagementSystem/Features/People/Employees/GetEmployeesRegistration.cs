using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Employees;

#region Related declarations

public static class GetEmployeesRegistration
{
    public static IServiceCollection AddGetEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Employee_Details>()
        .AddTransient<EmployeesGetEmployeesService>();
}

#endregion
