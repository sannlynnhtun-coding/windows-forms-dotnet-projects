using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class CalculatePlotSaleRegistration
{
    public static IServiceCollection AddCalculatePlotSaleFeature(this IServiceCollection services) => services.AddTransient<PlotSalesCalculatePlotSaleService>();
}

#endregion
