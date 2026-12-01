using AssetDepreciationCalculator.Features.Enterprise.AssetDepreciationCalculator;
using AssetDepreciationCalculator.Shared.Database;

namespace AssetDepreciationCalculator;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<AssetDepreciationCalculatorDatabase>();

        #endregion

        #region AssetDepreciationCalculator workflow

        services.AddTransient<AssetDepreciationCalculatorForm>();
        services.AddTransient<AssetDepreciationCalculatorShowAssetDepreciationCalculatorService>();
        services.AddTransient<AssetDepreciationCalculatorTask>();
        services.AddTransient<AssetDepreciationCalculatorExecuteAssetDepreciationCalculatorService>();

        #endregion

        return services;
    }
}
