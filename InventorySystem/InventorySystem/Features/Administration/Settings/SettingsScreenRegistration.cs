using Microsoft.Extensions.DependencyInjection;

namespace InventorySystem.Features.Administration.Settings;

#region Related declarations

public static class SettingsScreenRegistration
{
    public static IServiceCollection AddSettingsScreen(this IServiceCollection services) => services.AddTransient<InventorySystem.frmSettings>();
}

#endregion
