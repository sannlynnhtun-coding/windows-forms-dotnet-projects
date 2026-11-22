using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using System.Text.Json;

namespace BusinessPracticeSystem.Features.Business.SupermarketCheckout;

internal static class SupermarketSubmissionState
{
    internal static Result<CompleteSupermarketSaleRequest?> Load(PracticeDatabase database)
    {
        #region Recover only this workspace's pending UI confirmation

        try
        {
            database.Paths.CheckContainedPath();

            var path = Path.Combine(database.Paths.DirectoryPath, "title-01-pending.json");

            if (!File.Exists(path))
                return Result<CompleteSupermarketSaleRequest?>.Success(null);

            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                return Result<CompleteSupermarketSaleRequest?>.InvalidDataError(
                    "Pending confirmation cannot be a linked file.");

            var request = JsonSerializer.Deserialize<CompleteSupermarketSaleRequest>(File.ReadAllText(path));

            if (request is null || request.ScopeId != database.Context.Scope(1)
                || !Guid.TryParse(
                request.OperationId,
                out _))
                return Result<CompleteSupermarketSaleRequest?>.InvalidDataError(
                    "Pending confirmation is invalid. Inspect the retained workspace before starting another payment.");

            return Result<CompleteSupermarketSaleRequest?>.Success(request);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return Result<CompleteSupermarketSaleRequest?>.SystemError(
                "Pending confirmation cannot be read. Review saved receipts before resetting this practice data.");
        }

        #endregion
    }

    internal static Result<bool> Save(PracticeDatabase database, CompleteSupermarketSaleRequest request)
    {
        #region Retain the exact request before attempting payment

        try
        {
            database.Paths.CheckContainedPath();

            var path = Path.Combine(database.Paths.DirectoryPath, "title-01-pending.json");
            var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

            File.WriteAllText(temporary, JsonSerializer.Serialize(request));

            File.Move(temporary, path, true);

            return Result<bool>.Success(true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Result<bool>.SystemError(
                "Payment was not started because its pending confirmation could not be retained.");
        }

        #endregion
    }

    internal static void Clear(PracticeDatabase database)
    {
        #region Clear only an owned submission-state file

        database.Paths.CheckContainedPath();

        File.Delete(Path.Combine(database.Paths.DirectoryPath, "title-01-pending.json"));

        #endregion
    }
}
