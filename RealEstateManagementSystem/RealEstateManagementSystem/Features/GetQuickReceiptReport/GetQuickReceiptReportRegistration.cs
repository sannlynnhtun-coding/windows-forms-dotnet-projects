using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.GetQuickReceiptReport;

#region Related declarations

public static class GetQuickReceiptReportRegistration
{
    public static IServiceCollection AddGetQuickReceiptReportFeature(this IServiceCollection services) => services.AddTransient<GetQuickReceiptReportService>();
}

#endregion
