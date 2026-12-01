using EyeClinicOptical.Features.Healthcare.EyeClinicOptical;

namespace EyeClinicOptical;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<EyeClinicOpticalForm>();
        Application.Run(form);
    }
}
