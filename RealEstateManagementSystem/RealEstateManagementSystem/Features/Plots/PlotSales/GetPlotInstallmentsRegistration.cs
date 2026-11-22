using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class GetPlotInstallmentsRegistration
{
    public static IServiceCollection AddGetPlotInstallmentsFeature(this IServiceCollection services) => services.AddTransient<PlotSalesGetPlotInstallmentsService>();
}

#endregion
