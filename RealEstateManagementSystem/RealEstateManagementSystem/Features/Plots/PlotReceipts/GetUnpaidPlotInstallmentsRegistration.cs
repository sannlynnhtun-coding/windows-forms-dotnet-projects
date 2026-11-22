using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class GetUnpaidPlotInstallmentsRegistration
{
    public static IServiceCollection AddGetUnpaidPlotInstallmentsFeature(this IServiceCollection services) => services.AddTransient<PlotReceiptsGetUnpaidPlotInstallmentsService>();
}

#endregion
