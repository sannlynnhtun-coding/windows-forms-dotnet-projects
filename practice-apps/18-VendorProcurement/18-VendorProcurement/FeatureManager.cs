using VendorProcurement.Features.Business.VendorProcurement;
using VendorProcurement.Shared.Database;

namespace VendorProcurement;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<VendorProcurementDatabase>();

        #endregion

        #region VendorProcurement workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<VendorProcurementForm>();
        services.AddTransient<PurchaseOrderForm>();
        services.AddTransient<VendorProcurementShowVendorProcurementService>();
        services.AddTransient<VendorProcurementTask>();
        services.AddTransient<VendorProcurementExecuteVendorProcurementService>();

        #endregion

        return services;
    }
}
