using Microsoft.Extensions.DependencyInjection;


namespace BakeryInventorySystem.Features.GetStockIssueReport;

#region Related declarations

public static class GetStockIssueReportRegistration
{
    public static IServiceCollection AddGetStockIssueReportFeature(this IServiceCollection services) => services.AddTransient<GetStockIssueReportService>();
}

#endregion
