using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Administration.Users;

#region Related declarations

public static class GetLibraryUsersRegistration
{
    public static IServiceCollection AddGetLibraryUsersFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmUser>()
        .AddTransient<UsersGetLibraryUsersService>();
}

#endregion
