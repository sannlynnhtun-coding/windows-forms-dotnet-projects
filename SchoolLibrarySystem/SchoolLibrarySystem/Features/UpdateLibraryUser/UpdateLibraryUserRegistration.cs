using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.UpdateLibraryUser;

#region Related declarations

public static class UpdateLibraryUserRegistration
{
    public static IServiceCollection AddUpdateLibraryUserFeature(this IServiceCollection services) => services.AddTransient<UpdateLibraryUserService>();
}

#endregion
