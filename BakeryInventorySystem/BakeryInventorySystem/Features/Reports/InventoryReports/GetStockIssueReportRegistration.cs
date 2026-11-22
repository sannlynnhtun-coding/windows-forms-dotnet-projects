using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.Reports.InventoryReports;

#region Related declarations

public static class GetStockIssueReportRegistration
{
    public static IServiceCollection AddGetStockIssueReportFeature(this IServiceCollection services) => services.AddTransient<InventoryReportsGetStockIssueReportService>();
}

#endregion
