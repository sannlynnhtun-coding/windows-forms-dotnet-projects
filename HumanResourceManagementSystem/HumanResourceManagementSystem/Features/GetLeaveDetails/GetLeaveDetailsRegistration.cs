using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.GetLeaveDetails;

#region Related declarations

public static class GetLeaveDetailsRegistration
{
    public static IServiceCollection AddGetLeaveDetailsFeature(this IServiceCollection services) => services.AddTransient<GetLeaveDetailsService>();
}

#endregion
