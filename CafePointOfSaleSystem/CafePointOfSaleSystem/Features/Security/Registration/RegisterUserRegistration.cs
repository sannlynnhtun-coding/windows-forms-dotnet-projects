using Microsoft.Extensions.DependencyInjection;


namespace CafePointOfSaleSystem.Features.Security.Registration;

#region Related declarations

public static class RegisterUserRegistration
{
    public static IServiceCollection AddRegisterUserFeature(this IServiceCollection services) => services
        .AddTransient<CafePointOfSaleSystem.RegisterForm>()
        .AddTransient<RegistrationRegisterUserService>();
}

#endregion
