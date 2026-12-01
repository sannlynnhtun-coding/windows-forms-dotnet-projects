using CarRentalFleet.Features.Hospitality.CarRentalFleet;
using CarRentalFleet.Shared.Database;

namespace CarRentalFleet;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<CarRentalFleetDatabase>();

        #endregion

        #region CarRentalFleet workflow

        services.AddTransient<CarRentalFleetForm>();
        services.AddTransient<CarRentalFleetShowCarRentalFleetService>();
        services.AddTransient<CarRentalFleetTask>();
        services.AddTransient<CarRentalFleetExecuteCarRentalFleetService>();

        #endregion

        return services;
    }
}
