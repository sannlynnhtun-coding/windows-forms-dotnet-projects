using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetDepartmentDetails;

#region Related declarations

public static class GetDepartmentDetailsRegistration
{
    public static IServiceCollection AddGetDepartmentDetailsFeature(this IServiceCollection services) => services.AddTransient<GetDepartmentDetailsService>();
}

#endregion
