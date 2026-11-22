using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.RecordPlotReceipt;

#region Related declarations

public static class RecordPlotReceiptRegistration
{
    public static IServiceCollection AddRecordPlotReceiptFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.RECEIPT>()
        .AddTransient<RecordPlotReceiptService>();
}

#endregion
