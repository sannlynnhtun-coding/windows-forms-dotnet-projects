using BloodBankDonor.Features.Healthcare.BloodBankDonor;

namespace BloodBankDonor;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<BloodBankDonorForm>();
        Application.Run(form);
    }
}
