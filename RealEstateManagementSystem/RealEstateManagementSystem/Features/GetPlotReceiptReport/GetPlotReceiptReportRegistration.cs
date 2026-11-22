using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotReceiptReport;

#region Related declarations

public static class GetPlotReceiptReportRegistration
{
    public static IServiceCollection AddGetPlotReceiptReportFeature(this IServiceCollection services) => services.AddTransient<GetPlotReceiptReportService>();
}

#endregion
