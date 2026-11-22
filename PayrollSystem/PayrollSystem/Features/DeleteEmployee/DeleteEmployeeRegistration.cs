using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.DeleteEmployee;

#region Related declarations

public static class DeleteEmployeeRegistration
{
    public static IServiceCollection AddDeleteEmployeeFeature(this IServiceCollection services) => services.AddTransient<DeleteEmployeeService>();
}

#endregion
