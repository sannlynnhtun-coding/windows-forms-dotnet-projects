using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Administration.Users;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmUsers>()
        .AddTransient<UsersGetUsersService>();
}

#endregion
