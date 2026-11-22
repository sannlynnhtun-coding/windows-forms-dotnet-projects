using Microsoft.Extensions.DependencyInjection;

namespace CafePointOfSaleSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<CafePointOfSaleSystem.LoginForm>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
