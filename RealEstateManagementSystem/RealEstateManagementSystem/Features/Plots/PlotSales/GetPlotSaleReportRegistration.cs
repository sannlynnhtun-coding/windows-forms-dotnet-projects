using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class GetPlotSaleReportRegistration
{
    public static IServiceCollection AddGetPlotSaleReportFeature(this IServiceCollection services) => services.AddTransient<PlotSalesGetPlotSaleReportService>();
}

#endregion
