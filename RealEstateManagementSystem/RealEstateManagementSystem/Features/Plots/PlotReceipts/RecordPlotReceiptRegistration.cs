using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Plots.PlotReceipts;

#region Related declarations

public static class RecordPlotReceiptRegistration
{
    public static IServiceCollection AddRecordPlotReceiptFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.RECEIPT>()
        .AddTransient<PlotReceiptsRecordPlotReceiptService>();
}

#endregion
