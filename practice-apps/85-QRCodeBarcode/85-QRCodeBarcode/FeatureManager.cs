using QRCodeBarcode.Features.Utilities.QRCodeBarcode;
using QRCodeBarcode.Shared.Database;

namespace QRCodeBarcode;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<QRCodeBarcodeDatabase>();

        #endregion

        #region QRCodeBarcode workflow

        services.AddTransient<LoginForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<SettingsForm>();
        services.AddTransient<QRCodeBarcodeForm>();
        services.AddTransient<HistoryReportForm>();
        services.AddTransient<QRCodeBarcodeShowQRCodeBarcodeService>();
        services.AddTransient<QRCodeBarcodeTask>();
        services.AddTransient<QRCodeBarcodeExecuteQRCodeBarcodeService>();

        #endregion

        return services;
    }
}
