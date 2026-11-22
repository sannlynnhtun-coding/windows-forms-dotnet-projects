using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetUsers;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<BakeryInventorySystem.frmUser>()
        .AddTransient<GetUsersService>();
}

#endregion
