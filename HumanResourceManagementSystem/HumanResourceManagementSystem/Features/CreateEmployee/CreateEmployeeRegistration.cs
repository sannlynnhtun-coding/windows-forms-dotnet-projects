using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.CreateEmployee;

#region Related declarations

public static class CreateEmployeeRegistration
{
    public static IServiceCollection AddCreateEmployeeFeature(this IServiceCollection services) => services.AddTransient<CreateEmployeeService>();
}

#endregion
