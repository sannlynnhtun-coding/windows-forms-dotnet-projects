using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class GetNextPlotReceiptNumberRegistration
{
    public static IServiceCollection AddGetNextPlotReceiptNumberFeature(this IServiceCollection services) => services.AddTransient<PlotReceiptsGetNextPlotReceiptNumberService>();
}

#endregion
