using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotReceipts;

#region Related declarations

public static class GetPlotReceiptsRegistration
{
    public static IServiceCollection AddGetPlotReceiptsFeature(this IServiceCollection services) => services
        .AddTransient<RealEstateManagementSystem.RECEIPTDETAIL>()
        .AddTransient<GetPlotReceiptsService>();
}

#endregion
