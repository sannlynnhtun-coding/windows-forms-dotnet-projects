using InpatientWardBed.Features.Healthcare.InpatientWardBed;

namespace InpatientWardBed;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<InpatientWardBedForm>();
        Application.Run(form);
    }
}
