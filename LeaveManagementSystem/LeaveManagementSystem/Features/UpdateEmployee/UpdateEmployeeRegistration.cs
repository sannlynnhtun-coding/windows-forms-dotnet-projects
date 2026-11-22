using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.UpdateEmployee;

#region Related declarations

public static class UpdateEmployeeRegistration
{
    public static IServiceCollection AddUpdateEmployeeFeature(this IServiceCollection services) => services.AddTransient<UpdateEmployeeService>();
}

#endregion
