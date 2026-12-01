using LabEquipmentAsset.Features.Education.LabEquipmentAsset;

namespace LabEquipmentAsset;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LabEquipmentAssetForm>();
        Application.Run(form);
    }
}
