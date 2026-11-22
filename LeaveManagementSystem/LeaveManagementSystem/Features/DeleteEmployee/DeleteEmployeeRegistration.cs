using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.DeleteEmployee;

#region Related declarations

public static class DeleteEmployeeRegistration
{
    public static IServiceCollection AddDeleteEmployeeFeature(this IServiceCollection services) => services.AddTransient<DeleteEmployeeService>();
}

#endregion
