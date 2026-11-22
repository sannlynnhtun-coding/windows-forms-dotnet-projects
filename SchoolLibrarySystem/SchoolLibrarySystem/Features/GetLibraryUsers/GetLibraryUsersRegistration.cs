using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.GetLibraryUsers;

#region Related declarations

public static class GetLibraryUsersRegistration
{
    public static IServiceCollection AddGetLibraryUsersFeature(this IServiceCollection services) => services
        .AddTransient<SchoolLibrarySystem.frmUser>()
        .AddTransient<GetLibraryUsersService>();
}

#endregion
