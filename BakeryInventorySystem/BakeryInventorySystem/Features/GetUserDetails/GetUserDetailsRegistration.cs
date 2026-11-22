using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetUserDetails;

#region Related declarations

public static class GetUserDetailsRegistration
{
    public static IServiceCollection AddGetUserDetailsFeature(this IServiceCollection services) => services.AddTransient<GetUserDetailsService>();
}

#endregion
