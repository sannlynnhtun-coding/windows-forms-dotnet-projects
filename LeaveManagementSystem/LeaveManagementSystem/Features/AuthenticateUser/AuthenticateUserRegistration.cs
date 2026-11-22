using Microsoft.Extensions.DependencyInjection;

namespace LeaveManagementSystem.Features.AuthenticateUser;

public static class AuthenticateUserRegistration
{
    public static IServiceCollection AddAuthenticateUserFeature(this IServiceCollection services)
    {
        #region Add Authenticate User Feature

        services.AddTransient<LeaveManagementSystem.frmLogin>();

        return services.AddTransient<AuthenticateUserService>();

        #endregion
    }
}
