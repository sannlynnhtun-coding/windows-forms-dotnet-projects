using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.CreateLibraryUser;

#region Related declarations

public static class CreateLibraryUserRegistration
{
    public static IServiceCollection AddCreateLibraryUserFeature(this IServiceCollection services) => services.AddTransient<CreateLibraryUserService>();
}

#endregion
