using StudentGradingReport.Features.Education.StudentGradingReport;

namespace StudentGradingReport;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<StudentGradingReportForm>();
        Application.Run(form);
    }
}
