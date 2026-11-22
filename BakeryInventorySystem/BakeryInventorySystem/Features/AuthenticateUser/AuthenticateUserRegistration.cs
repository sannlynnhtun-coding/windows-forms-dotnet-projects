using Microsoft.Extensions.DependencyInjection;

namespace BakeryInventorySystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<BakeryInventorySystem.frmLogin>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
