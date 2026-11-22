using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.ShowBakeryInventoryReports;

#region Related declarations

public static class ShowBakeryInventoryReportsRegistration
{
    public static IServiceCollection AddShowBakeryInventoryReportsFeature(this IServiceCollection services) => services.AddTransient<BakeryInventorySystem.frmInventoryReports>();
}

#endregion
