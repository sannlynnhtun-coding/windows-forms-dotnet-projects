using Microsoft.Extensions.DependencyInjection;

namespace BakeryInventorySystem.Features.Security.SignIn;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add transient

        services.AddTransient<BakeryInventorySystem.frmLogin>();

        #endregion

        #region Return operation result

        return services.AddTransient<SignInAuthenticateUserService>();

        #endregion
    }
}
