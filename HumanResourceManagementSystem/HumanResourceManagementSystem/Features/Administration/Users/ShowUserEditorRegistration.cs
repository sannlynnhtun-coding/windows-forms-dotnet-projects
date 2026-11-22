using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.Administration.Users;

#region Related declarations

public static class ShowUserEditorRegistration
{
    public static IServiceCollection AddShowUserEditorFeature(this IServiceCollection services) => services.AddTransient<HumanResourceManagementSystem.Users>();
}

#endregion
