using InvoiceGenerator.Features.Business.InvoiceGenerator;

namespace InvoiceGenerator;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<InvoiceGeneratorForm>();
        Application.Run(form);
    }
}
