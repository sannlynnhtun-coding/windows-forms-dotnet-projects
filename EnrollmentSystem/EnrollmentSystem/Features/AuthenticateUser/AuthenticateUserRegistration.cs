using Microsoft.Extensions.DependencyInjection;

namespace EnrollmentSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<EnrollmentSystem.frmLogin>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
