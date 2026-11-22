using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.Administration.Users;

#region Related declarations

public static class DeleteLibraryUserRegistration
{
    public static IServiceCollection AddDeleteLibraryUserFeature(this IServiceCollection services) => services.AddTransient<UsersDeleteLibraryUserService>();
}

#endregion
