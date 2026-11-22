using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Shared.EmploymentLookups;

#region Related declarations

public static class GetDepartmentChoicesRegistration
{
    public static IServiceCollection AddGetDepartmentChoicesFeature(this IServiceCollection services) => services.AddTransient<EmploymentLookupsGetDepartmentChoicesService>();
}

#endregion
