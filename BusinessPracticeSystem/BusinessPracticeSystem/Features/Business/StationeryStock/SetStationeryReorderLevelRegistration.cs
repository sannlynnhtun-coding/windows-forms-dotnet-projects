using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public static class SetStationeryReorderLevelRegistration
{
    public static IServiceCollection AddSetStationeryReorderLevelFeature(this IServiceCollection services)
    {
        #region Register the explicit action

        services.AddTransient<StationeryStockSetStationeryReorderLevelService>();

        return services;

        #endregion
    }
}
