using ScholarshipFinancialAid.Features.Education.ScholarshipFinancialAid;

namespace ScholarshipFinancialAid;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<ScholarshipFinancialAidForm>();
        Application.Run(form);
    }
}
