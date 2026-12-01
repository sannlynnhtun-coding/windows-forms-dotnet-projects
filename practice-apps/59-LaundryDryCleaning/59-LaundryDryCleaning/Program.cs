using LaundryDryCleaning.Features.Hospitality.LaundryDryCleaning;

namespace LaundryDryCleaning;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<LaundryDryCleaningForm>();
        Application.Run(form);
    }
}
