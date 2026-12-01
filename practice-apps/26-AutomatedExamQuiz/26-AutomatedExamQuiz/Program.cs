using AutomatedExamQuiz.Features.Education.AutomatedExamQuiz;

namespace AutomatedExamQuiz;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<AutomatedExamQuizForm>();
        Application.Run(form);
    }
}
