using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Administration.Users;

#region Related declarations

public static class UpdateLibraryUserRegistration
{
    public static IServiceCollection AddUpdateLibraryUserFeature(this IServiceCollection services) => services.AddTransient<UsersUpdateLibraryUserService>();
}

#endregion
