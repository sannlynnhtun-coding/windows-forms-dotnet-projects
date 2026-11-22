using Microsoft.Extensions.DependencyInjection;


namespace InventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class ShowInventoryReportsRegistration
{
    public static IServiceCollection AddShowInventoryReportsFeature(this IServiceCollection services) => services.AddTransient<InventorySystem.frmReport>();
}

#endregion
