using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.FindEmployees;

#region Related declarations

public static class FindEmployeesRegistration
{
    public static IServiceCollection AddFindEmployeesFeature(this IServiceCollection services) => services.AddTransient<FindEmployeesService>();
}

#endregion
