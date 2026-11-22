using Microsoft.Extensions.DependencyInjection;

namespace PayrollSystem.Features.Security.SignIn;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add transient

        services.AddTransient<PayrollSystem.frm_login>();

        #endregion

        #region Return operation result

        return services.AddTransient<SignInAuthenticateUserService>();

        #endregion
    }
}
