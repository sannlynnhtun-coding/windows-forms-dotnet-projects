using RealEstateProperty.Features.Hospitality.RealEstateProperty;
using RealEstateProperty.Shared.Database;

namespace RealEstateProperty;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<RealEstatePropertyDatabase>();

        #endregion

        #region RealEstateProperty workflow

        services.AddTransient<RealEstatePropertyForm>();
        services.AddTransient<RealEstatePropertyShowRealEstatePropertyService>();
        services.AddTransient<RealEstatePropertyTask>();
        services.AddTransient<RealEstatePropertyExecuteRealEstatePropertyService>();

        #endregion

        return services;
    }
}
