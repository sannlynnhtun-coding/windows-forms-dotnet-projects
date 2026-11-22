using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.DeleteEmployee;

#region Related declarations

public static class DeleteEmployeeRegistration
{
    public static IServiceCollection AddDeleteEmployeeFeature(this IServiceCollection services) => services.AddTransient<DeleteEmployeeService>();
}

#endregion
