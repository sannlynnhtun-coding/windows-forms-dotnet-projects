using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.CreateUser;

#region Related declarations

public static class CreateUserRegistration
{
    public static IServiceCollection AddCreateUserFeature(this IServiceCollection services) => services.AddTransient<CreateUserService>();
}

#endregion
