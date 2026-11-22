using Microsoft.Extensions.DependencyInjection;


namespace LibraryManagementSystem.Features.DeleteLibraryUser;

#region Related declarations

public static class DeleteLibraryUserRegistration
{
    public static IServiceCollection AddDeleteLibraryUserFeature(this IServiceCollection services) => services.AddTransient<DeleteLibraryUserService>();
}

#endregion
