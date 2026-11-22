using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class GetNextPlotSaleNumberRegistration
{
    public static IServiceCollection AddGetNextPlotSaleNumberFeature(this IServiceCollection services) => services.AddTransient<PlotSalesGetNextPlotSaleNumberService>();
}

#endregion
