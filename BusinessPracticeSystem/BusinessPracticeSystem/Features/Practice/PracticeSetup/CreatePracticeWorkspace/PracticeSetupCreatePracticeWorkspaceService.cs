using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public sealed class PracticeSetupCreatePracticeWorkspaceService(PracticeFixtures fixtures)
{
    public Result<CreatePracticeWorkspaceResponse> CreatePracticeWorkspace(
        CreatePracticeWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the CreatePracticeWorkspace action

        var result = fixtures.Create(request.FixtureVersion, cancellationToken);

        return result.IsSuccess
            ? Result<CreatePracticeWorkspaceResponse>.Success(
                new(result.Data.Path, result.Data.FixtureVersion),
                result.Message)
            : Result<CreatePracticeWorkspaceResponse>.FromError(result);

        #endregion
    }
}
