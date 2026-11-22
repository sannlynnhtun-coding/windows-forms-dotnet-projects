using Microsoft.Extensions.DependencyInjection;


namespace PayrollSystem.Features.Administration.Users;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<PayrollSystem.frm_user>()
        .AddTransient<UsersGetUsersService>();
}

#endregion
