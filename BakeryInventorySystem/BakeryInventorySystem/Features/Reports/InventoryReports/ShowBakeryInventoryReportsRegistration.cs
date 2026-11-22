using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class ShowBakeryInventoryReportsRegistration
{
    public static IServiceCollection AddShowBakeryInventoryReportsFeature(this IServiceCollection services) => services.AddTransient<BakeryInventorySystem.frmInventoryReports>();
}

#endregion
