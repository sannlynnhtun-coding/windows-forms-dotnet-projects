using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.UpdateLibraryUser;

#region Related declarations

public static class UpdateLibraryUserRegistration
{
    public static IServiceCollection AddUpdateLibraryUserFeature(this IServiceCollection services) => services.AddTransient<UpdateLibraryUserService>();
}

#endregion
