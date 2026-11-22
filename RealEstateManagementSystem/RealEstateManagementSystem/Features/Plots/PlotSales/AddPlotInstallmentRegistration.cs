using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotSales;

#region Related declarations

public static class AddPlotInstallmentRegistration
{
    public static IServiceCollection AddAddPlotInstallmentFeature(this IServiceCollection services) => services.AddTransient<PlotSalesAddPlotInstallmentService>();
}

#endregion
