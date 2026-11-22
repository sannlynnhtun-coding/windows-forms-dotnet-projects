using Microsoft.Extensions.DependencyInjection;

namespace InventorySystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<InventorySystem.frmLogin>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
