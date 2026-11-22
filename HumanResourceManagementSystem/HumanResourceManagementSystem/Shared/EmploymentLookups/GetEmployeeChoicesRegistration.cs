using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Shared.EmploymentLookups;

#region Related declarations

public static class GetEmployeeChoicesRegistration
{
    public static IServiceCollection AddGetEmployeeChoicesFeature(this IServiceCollection services) => services.AddTransient<EmploymentLookupsGetEmployeeChoicesService>();
}

#endregion
