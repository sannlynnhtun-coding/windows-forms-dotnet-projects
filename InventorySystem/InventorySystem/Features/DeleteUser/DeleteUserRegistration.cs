using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.DeleteUser;

#region Related declarations

public static class DeleteUserRegistration
{
    public static IServiceCollection AddDeleteUserFeature(this IServiceCollection services) => services.AddTransient<DeleteUserService>();
}

#endregion
