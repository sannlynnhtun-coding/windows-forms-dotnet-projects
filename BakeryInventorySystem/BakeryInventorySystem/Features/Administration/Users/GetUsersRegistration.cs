using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Administration.Users;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmUser>()
        .AddTransient<UsersGetUsersService>();
}

#endregion
