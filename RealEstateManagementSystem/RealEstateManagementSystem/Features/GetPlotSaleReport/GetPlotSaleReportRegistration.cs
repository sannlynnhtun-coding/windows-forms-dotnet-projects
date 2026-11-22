using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetPlotSaleReport;

#region Related declarations

public static class GetPlotSaleReportRegistration
{
    public static IServiceCollection AddGetPlotSaleReportFeature(this IServiceCollection services) => services.AddTransient<GetPlotSaleReportService>();
}

#endregion
