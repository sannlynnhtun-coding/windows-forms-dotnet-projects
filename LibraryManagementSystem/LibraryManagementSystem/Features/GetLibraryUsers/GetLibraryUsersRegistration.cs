using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.GetLibraryUsers;

#region Related declarations

public static class GetLibraryUsersRegistration
{
    public static IServiceCollection AddGetLibraryUsersFeature(this IServiceCollection services) => services
        .AddTransient<LibraryManagementSystem.frmUser>()
        .AddTransient<GetLibraryUsersService>();
}

#endregion
