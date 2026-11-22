using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public sealed class PracticeSetupShowPracticeSetupService(PracticeDatabase database)
{
    public Result<ShowPracticeSetupResponse> ShowPracticeSetup(
        ShowPracticeSetupRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowPracticeSetup action

        if (cancellationToken.IsCancellationRequested)
            return Result<ShowPracticeSetupResponse>.BadRequestError("Setup preview cancelled.");

        try
        {
            database.Paths.CheckContainedPath();

            var exists = Directory.Exists(database.Paths.DirectoryPath);
            var token = exists ? PracticeSetupPolicy.Token(database) : "";

            return Result<ShowPracticeSetupResponse>.Success(
                new(
                database.Context.Workspace,
                database.Paths.DirectoryPath,
                exists,
                token));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Result<ShowPracticeSetupResponse>.SystemError(
                "Workspace cannot be inspected. Check its name and permissions.");
        }

        #endregion
    }
}
