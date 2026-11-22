using Microsoft.Extensions.DependencyInjection;


namespace RealEstateManagementSystem.Features.Accounts.QuickReceipts;

#region Related declarations

public static class GetQuickReceiptReportRegistration
{
    public static IServiceCollection AddGetQuickReceiptReportFeature(this IServiceCollection services) => services.AddTransient<QuickReceiptsGetQuickReceiptReportService>();
}

#endregion
