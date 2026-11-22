using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetLeaveEmployee;

#region Related declarations

public static class GetLeaveEmployeeRegistration
{
    public static IServiceCollection AddGetLeaveEmployeeFeature(this IServiceCollection services) => services.AddTransient<GetLeaveEmployeeService>();
}

#endregion
