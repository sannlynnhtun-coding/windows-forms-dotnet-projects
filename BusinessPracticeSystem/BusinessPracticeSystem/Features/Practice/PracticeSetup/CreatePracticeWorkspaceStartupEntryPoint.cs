using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public static class CreatePracticeWorkspaceStartupEntryPoint
{
    public static int CreatePracticeWorkspace(IServiceProvider services, int version)
    {
        #region Invoke the owning setup action and report its result

        var result = services.GetRequiredService<PracticeSetupCreatePracticeWorkspaceService>().CreatePracticeWorkspace(
            new(
            version));

        Console.WriteLine(result.Message);

        if (result.IsSuccess)
            Console.WriteLine(result.Data.Path);

        return result.IsSuccess ? 0 : 1;

        #endregion
    }
}
