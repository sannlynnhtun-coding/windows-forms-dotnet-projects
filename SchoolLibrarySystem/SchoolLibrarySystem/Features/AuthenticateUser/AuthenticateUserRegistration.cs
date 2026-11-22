using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrarySystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add transient

        services.AddTransient<SchoolLibrarySystem.frmLogin>();

        #endregion

        #region Return operation result

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
