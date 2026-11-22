using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Administration.Users;

#region Related declarations

public static class UpdateUserRegistration
{
    public static IServiceCollection AddUpdateUserFeature(this IServiceCollection services) => services.AddTransient<UsersUpdateUserService>();
}

#endregion
