using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Apply operation changes

        services.AddTransient<LibraryManagementSystem.frmLogin>();

        services.AddTransient<LibraryManagementSystem.frm_login>();

        #endregion

        #region Return operation result

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
