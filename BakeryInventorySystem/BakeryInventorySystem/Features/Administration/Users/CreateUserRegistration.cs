using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Administration.Users;

#region Related declarations

public static class CreateUserRegistration
{
    public static IServiceCollection AddCreateUserFeature(this IServiceCollection services) => services.AddTransient<UsersCreateUserService>();
}

#endregion
