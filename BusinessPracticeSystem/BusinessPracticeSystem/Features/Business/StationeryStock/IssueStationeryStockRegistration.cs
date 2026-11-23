using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class IssueStationeryStockRegistration
{
    public static IServiceCollection AddIssueStationeryStockFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<StationeryStockIssueStationeryStockService>();

        return services;

        #endregion
    }
}
