using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

internal static class SupermarketSubmissionState
{
    #region Preserve the existing supermarket confirmation interface

    internal static Result<CompleteSupermarketSaleRequest?> Load(PracticeDatabase database) =>
        new PendingConfirmation<CompleteSupermarketSaleRequest>(database, "title-01").Load(
            request => request.ScopeId == database.Context.Scope(1) && Guid.TryParse(request.OperationId, out _));

    internal static Result<bool> Save(PracticeDatabase database, CompleteSupermarketSaleRequest request) =>
        new PendingConfirmation<CompleteSupermarketSaleRequest>(database, "title-01").Save(request);

    internal static void Clear(PracticeDatabase database) =>
        new PendingConfirmation<CompleteSupermarketSaleRequest>(database, "title-01").Clear();

    #endregion
}
