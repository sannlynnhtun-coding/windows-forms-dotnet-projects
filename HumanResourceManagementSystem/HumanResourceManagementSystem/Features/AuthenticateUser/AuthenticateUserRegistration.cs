using Microsoft.Extensions.DependencyInjection;

namespace HumanResourceManagementSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<HumanResourceManagementSystem.Login>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
