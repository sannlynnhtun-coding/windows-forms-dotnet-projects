using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetEmployees;

#region Related declarations

public static class GetEmployeesRegistration
{
    public static IServiceCollection AddGetEmployeesFeature(this IServiceCollection services) => services
        .AddTransient<HumanResourceManagementSystem.Employee_Details>()
        .AddTransient<GetEmployeesService>();
}

#endregion
