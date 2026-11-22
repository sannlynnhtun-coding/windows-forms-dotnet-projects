using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public sealed class PracticeSetupResetPracticeWorkspaceService(PracticeDatabase database, PracticeFixtures fixtures)
{
    public Result<ResetPracticeWorkspaceResponse> ResetPracticeWorkspace(
        ResetPracticeWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ResetPracticeWorkspace action

        if (!request.Confirmed)
            return Result<ResetPracticeWorkspaceResponse>.BadRequestError("Reset cancelled. No data was changed.");

        string? backup = null;

        try
        {
            database.Paths.CheckContainedPath();

            cancellationToken.ThrowIfCancellationRequested();

            if (request.ConfirmationToken.IsNullOrEmpty()
                || request.ConfirmationToken != PracticeSetupPolicy.Token(
                database))
                return Result<ResetPracticeWorkspaceResponse>.InvalidDataError(
                    "Workspace changed or is not marked practice data. Refresh the reset preview.");

            backup = database.Paths.DirectoryPath + "-backup-" + Guid.NewGuid().ToString("N");

            Directory.Move(database.Paths.DirectoryPath, backup);

            var result = fixtures.Create(1, cancellationToken);

            if (result.IsError)
            {
                PracticeSetupPolicy.Restore(database, backup);

                return Result<ResetPracticeWorkspaceResponse>.FromError(result);
            }

            return Result<ResetPracticeWorkspaceResponse>.Success(
                new(result.Data.Path, backup),
                "Practice data reset. Original workspace retained as a backup.");
        }
        catch (OperationCanceledException)
        {
            if (backup is not null)
                PracticeSetupPolicy.Restore(database, backup);

            return Result<ResetPracticeWorkspaceResponse>.BadRequestError("Reset cancelled; original data retained.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (backup is not null && !Directory.Exists(database.Paths.DirectoryPath))
                PracticeSetupPolicy.Restore(database, backup);

            return Result<ResetPracticeWorkspaceResponse>.SystemError(
                "Reset could not finish. Original data remains in its workspace or the retained backup.");
        }

        #endregion
    }
}
