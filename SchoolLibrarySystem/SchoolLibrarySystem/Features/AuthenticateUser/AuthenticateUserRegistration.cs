using Microsoft.Extensions.DependencyInjection;

namespace SchoolLibrarySystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<SchoolLibrarySystem.frmLogin>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
