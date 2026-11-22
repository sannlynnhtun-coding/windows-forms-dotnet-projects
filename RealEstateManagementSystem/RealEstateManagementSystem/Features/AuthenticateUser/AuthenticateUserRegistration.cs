using Microsoft.Extensions.DependencyInjection;

namespace RealEstateManagementSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<RealEstateManagementSystem.Login>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
