using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.People.Employees;

#region Related declarations

public static class FindEmployeesRegistration
{
    public static IServiceCollection AddFindEmployeesFeature(this IServiceCollection services) => services.AddTransient<EmployeesFindEmployeesService>();
}

#endregion
