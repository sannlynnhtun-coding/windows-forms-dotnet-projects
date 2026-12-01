using MobileImei.Features.Business.MobileImei;
using MobileImei.Shared.Database;

namespace MobileImei;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<MobileImeiDatabase>();

        #endregion

        #region MobileImei workflow

        services.AddTransient<MobileImeiForm>();
        services.AddTransient<MobileImeiShowMobileImeiService>();
        services.AddTransient<MobileImeiTask>();
        services.AddTransient<MobileImeiExecuteMobileImeiService>();

        #endregion

        return services;
    }
}
