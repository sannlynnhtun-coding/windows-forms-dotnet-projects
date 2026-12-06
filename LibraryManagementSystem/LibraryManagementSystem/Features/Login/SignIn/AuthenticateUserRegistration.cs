using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystem.Features.Security.SignIn;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add transient

        services.AddTransient<LibraryManagementSystem.frmLogin>();

        services.AddTransient<LibraryManagementSystem.frm_login>();

        #endregion

        #region Return operation result

        return services.AddTransient<SignInAuthenticateUserService>();

        #endregion
    }
}
