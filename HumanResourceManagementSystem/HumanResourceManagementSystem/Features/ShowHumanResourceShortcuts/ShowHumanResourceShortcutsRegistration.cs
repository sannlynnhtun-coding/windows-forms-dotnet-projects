using Microsoft.Extensions.DependencyInjection;


namespace HumanResourceManagementSystem.Features.ShowHumanResourceShortcuts;

#region Related declarations

public static class ShowHumanResourceShortcutsRegistration
{
    public static IServiceCollection AddShowHumanResourceShortcutsFeature(this IServiceCollection services) => services.AddTransient<HumanResourceManagementSystem.ShortCutMenu>();
}

#endregion
