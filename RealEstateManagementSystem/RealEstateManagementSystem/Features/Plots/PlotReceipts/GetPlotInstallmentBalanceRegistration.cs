using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class GetPlotInstallmentBalanceRegistration
{
    public static IServiceCollection AddGetPlotInstallmentBalanceFeature(this IServiceCollection services) => services.AddTransient<PlotReceiptsGetPlotInstallmentBalanceService>();
}

#endregion
