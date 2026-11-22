using Microsoft.Extensions.DependencyInjection;

namespace PayrollSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<PayrollSystem.frm_login>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
