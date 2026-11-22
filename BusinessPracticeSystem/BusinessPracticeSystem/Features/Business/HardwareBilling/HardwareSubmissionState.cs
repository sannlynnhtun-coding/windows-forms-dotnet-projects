using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;

namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

internal static class HardwareSubmissionState
{
    #region Preserve the existing hardware confirmation interface

    internal static Result<CompleteHardwareSaleRequest?> Load(PracticeDatabase database) =>
        new PendingConfirmation<CompleteHardwareSaleRequest>(database, "title-10").Load(
            request => request.ScopeId == database.Context.Scope(10) && Guid.TryParse(request.OperationId, out _));

    internal static Result<bool> Save(PracticeDatabase database, CompleteHardwareSaleRequest request) =>
        new PendingConfirmation<CompleteHardwareSaleRequest>(database, "title-10").Save(request);

    internal static void Clear(PracticeDatabase database) =>
        new PendingConfirmation<CompleteHardwareSaleRequest>(database, "title-10").Clear();

    #endregion
}
