using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Shared.EmploymentLookups;

#region Related declarations

public static class GetPositionsRegistration
{
    public static IServiceCollection AddGetPositionsFeature(this IServiceCollection services) => services

        .AddTransient<EmploymentLookupsGetPositionsService>();
}

#endregion
