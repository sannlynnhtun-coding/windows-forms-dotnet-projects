using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class GetPlotReceiptReportRegistration
{
    public static IServiceCollection AddGetPlotReceiptReportFeature(this IServiceCollection services) => services.AddTransient<PlotReceiptsGetPlotReceiptReportService>();
}

#endregion
