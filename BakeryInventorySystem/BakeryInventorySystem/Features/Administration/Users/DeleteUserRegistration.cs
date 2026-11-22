using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Administration.Users;

#region Related declarations

public static class DeleteUserRegistration
{
    public static IServiceCollection AddDeleteUserFeature(this IServiceCollection services) => services.AddTransient<UsersDeleteUserService>();
}

#endregion
