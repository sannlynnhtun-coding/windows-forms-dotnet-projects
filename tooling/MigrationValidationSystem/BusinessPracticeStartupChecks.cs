extern alias practice;
using practice::BusinessPracticeSystem.Shared.Database;
using practice::BusinessPracticeSystem.Shared.PracticeData;
using practice::BusinessPracticeSystem.Features.Practice.PracticeSetup;
using System.Security.Cryptography;
using System.Reflection;

internal static class BusinessPracticeStartupChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Check explicit startup arguments without launching a form

        var method = assembly.GetType("BusinessPracticeSystem.Program", true).GetMethod(
            "ParseArguments",
            BindingFlags.Public | BindingFlags.Static);

        BusinessPracticeFixture.Require(method is not null, "Startup parser is implemented");

        foreach (var input in new[] { new[] { "--title", "99", "--workspace", "demo" }, new[] { "--title", "1", "--title", "2" }, new[] { "--workspace", "../outside" }, new[] { "--unknown" } })
        {
            var result = method.Invoke(null, new object[] { input });

            BusinessPracticeFixture.Require(
                (bool)result.GetType().GetProperty("IsError").GetValue(result),
                "Invalid startup input is rejected");
        }

        var empty = method.Invoke(null, new object[] { Array.Empty<string>() });

        BusinessPracticeFixture.Require(
            (bool)empty.GetType().GetProperty("IsSuccess").GetValue(empty),
            "No-argument startup selects home without reset");

        #endregion

        #region Check setup actions preserve existing and cancelled data

        using var fixture = new BusinessPracticeFixture(assembly);
        var database = new PracticeDatabase((PracticeContext)fixture.Context);
        var fixtures = new PracticeFixtures(database, new PracticeSchema(database));
        var create = new PracticeSetupCreatePracticeWorkspaceService(fixtures);

        BusinessPracticeFixture.Require(
            create.CreatePracticeWorkspace(new()).IsSuccess,
            "Setup action creates a new marked fixture");

        var before = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(database.Paths.DatabasePath)));

        BusinessPracticeFixture.Require(
            create.CreatePracticeWorkspace(new()).IsDuplicateRecord,
            "Setup action refuses an existing workspace");

        var preview = new PracticeSetupShowPracticeSetupService(database).ShowPracticeSetup(new());

        BusinessPracticeFixture.Require(
            preview.IsSuccess && preview.Data.Exists
            && preview.Data.ConfirmationToken.Length > 0,
            "Setup preview identifies the exact marked dataset");

        var reset = new PracticeSetupResetPracticeWorkspaceService(database, fixtures);

        BusinessPracticeFixture.Require(
            reset
            .ResetPracticeWorkspace(new(preview.Data.ConfirmationToken, false))
            .IsBadRequest,
            "Cancelled reset is an expected result");

        var after = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(database.Paths.DatabasePath)));

        BusinessPracticeFixture.Require(before == after, "Cancelled reset leaves exact database bytes unchanged");

        #endregion

        #region Check confirmed reset retains backup and unmarked reset is refused

        var confirmed = reset.ResetPracticeWorkspace(new(preview.Data.ConfirmationToken, true));

        BusinessPracticeFixture.Require(
            confirmed.IsSuccess && !string.IsNullOrWhiteSpace(confirmed.Data.BackupPath)
            && File.Exists(confirmed.Data.BackupPath),
            "Confirmed reset retains backup file");

        var unmarkedRoot = Path.Combine(Path.GetTempPath(), "bps-unmarked-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(unmarkedRoot);
        try
        {
            var unmarkedContext = new PracticeContext(unmarkedRoot, "default", new DateOnly(2026, 11, 23), "practice");
            var unmarkedDb = new PracticeDatabase(unmarkedContext);
            var unmarkedFixtures = new PracticeFixtures(unmarkedDb, new PracticeSchema(unmarkedDb));
            var unmarkedReset = new PracticeSetupResetPracticeWorkspaceService(unmarkedDb, unmarkedFixtures);
            var unmarkedResult = unmarkedReset.ResetPracticeWorkspace(new("invalid-token", true));

            BusinessPracticeFixture.Require(
                !unmarkedResult.IsSuccess,
                "Unmarked workspace reset is refused");
        }
        finally
        {
            if (Directory.Exists(unmarkedRoot))
                Directory.Delete(unmarkedRoot, true);
        }

        #endregion
    }
}
