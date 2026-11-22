using Microsoft.Extensions.DependencyInjection;


namespace LeaveManagementSystem.Features.Administration.Users;

#region Related declarations

public static class GetUserDetailsRegistration
{
    public static IServiceCollection AddGetUserDetailsFeature(this IServiceCollection services) => services.AddTransient<UsersGetUserDetailsService>();
}

#endregion
