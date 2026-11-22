using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class UpdatePlotReceiptRegistration
{
    public static IServiceCollection AddUpdatePlotReceiptFeature(this IServiceCollection services) => services.AddTransient<PlotReceiptsUpdatePlotReceiptService>();
}

#endregion
