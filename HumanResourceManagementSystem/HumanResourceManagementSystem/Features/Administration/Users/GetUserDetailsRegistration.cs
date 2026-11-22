using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Administration.Users;

#region Related declarations

public static class GetUserDetailsRegistration
{
    public static IServiceCollection AddGetUserDetailsFeature(this IServiceCollection services) => services.AddTransient<UsersGetUserDetailsService>();
}

#endregion
