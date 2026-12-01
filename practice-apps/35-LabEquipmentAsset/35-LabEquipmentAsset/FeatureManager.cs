using LabEquipmentAsset.Features.Education.LabEquipmentAsset;
using LabEquipmentAsset.Shared.Database;

namespace LabEquipmentAsset;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Database infrastructure

        services.AddSingleton<LabEquipmentAssetDatabase>();

        #endregion

        #region LabEquipmentAsset workflow

        services.AddTransient<LabEquipmentAssetForm>();
        services.AddTransient<LabEquipmentAssetShowLabEquipmentAssetService>();
        services.AddTransient<LabEquipmentAssetTask>();
        services.AddTransient<LabEquipmentAssetExecuteLabEquipmentAssetService>();

        #endregion

        return services;
    }
}
