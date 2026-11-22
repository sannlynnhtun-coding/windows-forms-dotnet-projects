using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.CreateEmployee;

#region Related declarations

public static class CreateEmployeeRegistration
{
    public static IServiceCollection AddCreateEmployeeFeature(this IServiceCollection services) => services.AddTransient<CreateEmployeeService>();
}

#endregion
