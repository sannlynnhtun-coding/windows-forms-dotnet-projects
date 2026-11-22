using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Administration.Users;

#region Related declarations

public static class GetLibraryUsersRegistration
{
    public static IServiceCollection AddGetLibraryUsersFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmUser>()
        .AddTransient<UsersGetLibraryUsersService>();
}

#endregion
