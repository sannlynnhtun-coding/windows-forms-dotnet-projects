using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.GetUsers;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<InventorySystem.frmUsers>()
        .AddTransient<GetUsersService>();
}

#endregion
