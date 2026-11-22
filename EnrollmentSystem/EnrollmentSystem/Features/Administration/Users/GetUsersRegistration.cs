using Microsoft.Extensions.DependencyInjection;


namespace EnrollmentSystem.Features.Administration.Users;

#region Related declarations

public static class GetUsersRegistration
{
    public static IServiceCollection AddGetUsersFeature(this IServiceCollection services) => services
        .AddTransient<EnrollmentSystem.frmUser>()
        .AddTransient<UsersGetUsersService>();
}

#endregion
