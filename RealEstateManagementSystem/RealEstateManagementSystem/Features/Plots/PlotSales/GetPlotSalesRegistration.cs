using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class GetPlotSalesRegistration
{
    public static IServiceCollection AddGetPlotSalesFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.PLOTSELLDETAIL>()
        .AddTransient<PlotSalesGetPlotSalesService>();
}

#endregion
