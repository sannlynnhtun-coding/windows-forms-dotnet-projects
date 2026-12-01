using PersonalExpenseBudget.Features.Enterprise.PersonalExpenseBudget;

namespace PersonalExpenseBudget;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var services = new ServiceCollection();
        services.AddFeatures();

        using var provider = services.BuildServiceProvider();
        var form = provider.GetRequiredService<PersonalExpenseBudgetForm>();
        Application.Run(form);
    }
}
