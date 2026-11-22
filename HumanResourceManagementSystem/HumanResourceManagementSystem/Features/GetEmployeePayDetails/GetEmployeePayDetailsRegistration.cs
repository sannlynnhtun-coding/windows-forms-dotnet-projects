using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetEmployeePayDetails;

#region Related declarations

public static class GetEmployeePayDetailsRegistration
{
    public static IServiceCollection AddGetEmployeePayDetailsFeature(this IServiceCollection services) => services.AddTransient<GetEmployeePayDetailsService>();
}

#endregion
