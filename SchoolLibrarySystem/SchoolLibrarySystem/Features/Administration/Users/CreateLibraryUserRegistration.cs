using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.Administration.Users;

#region Related declarations

public static class CreateLibraryUserRegistration
{
    public static IServiceCollection AddCreateLibraryUserFeature(this IServiceCollection services) => services.AddTransient<UsersCreateLibraryUserService>();
}

#endregion
