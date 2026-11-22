using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.UpdateUser;

#region Related declarations

public static class UpdateUserRegistration
{
    public static IServiceCollection AddUpdateUserFeature(this IServiceCollection services) => services.AddTransient<UpdateUserService>();
}

#endregion
