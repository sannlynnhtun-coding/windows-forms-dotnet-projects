using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Catalog;
using BusinessPracticeSystem.Shared.Stock;
using BusinessPracticeSystem.Shared.PracticeData;
using Shared;

namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public sealed class CollectionHomeShowCollectionHomeService
{
    public Result<ShowCollectionHomeResponse> ShowCollectionHome(
        ShowCollectionHomeRequest request,
        CancellationToken cancellationToken = default)
    {
        #region Complete the ShowCollectionHome action

        if (cancellationToken.IsCancellationRequested)
            return Result<ShowCollectionHomeResponse>.BadRequestError("Title lookup cancelled.");

        return Result<ShowCollectionHomeResponse>.Success(
            new(
            PracticeTitles
            .All
            .Select(
            title => new BusinessTitleChoice(
            title.Id,
            title.Title))
            .ToArray()));

        #endregion
    }
}
