using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class UpdatePlotSaleRegistration
{
    public static IServiceCollection AddUpdatePlotSaleFeature(this IServiceCollection services) => services.AddTransient<PlotSalesUpdatePlotSaleService>();
}

#endregion
