using Microsoft.Extensions.DependencyInjection;

namespace RealEstateManagementSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add transient

        services.AddTransient<RealEstateManagementSystem.Login>();

        #endregion

        #region Return operation result

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
