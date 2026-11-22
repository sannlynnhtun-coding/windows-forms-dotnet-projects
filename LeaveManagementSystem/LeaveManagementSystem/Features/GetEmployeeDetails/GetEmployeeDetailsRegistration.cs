using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.GetEmployeeDetails;

#region Related declarations

public static class GetEmployeeDetailsRegistration
{
    public static IServiceCollection AddGetEmployeeDetailsFeature(this IServiceCollection services) => services.AddTransient<GetEmployeeDetailsService>();
}

#endregion
