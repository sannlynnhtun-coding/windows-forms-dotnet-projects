using Microsoft.Extensions.DependencyInjection;


namespace SchoolLibrarySystem.Features.DeleteLibraryUser;

#region Related declarations

public static class DeleteLibraryUserRegistration
{
    public static IServiceCollection AddDeleteLibraryUserFeature(this IServiceCollection services) => services.AddTransient<DeleteLibraryUserService>();
}

#endregion
