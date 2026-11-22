using BusinessPracticeSystem.Shared.Database;
using System.Security.Cryptography;
using System.Text.Json;

namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

internal static class PracticeSetupPolicy
{
    internal static string Token(PracticeDatabase database)
    {
        #region Hash the exact marked data selected by the reset preview

        database.Paths.CheckContainedPath();

        var marker = JsonSerializer.Deserialize<PracticeMarker>(File.ReadAllText(database.Paths.MarkerPath));

        if (marker is null || marker.Host != PracticeContext.Host || marker.Workspace != database.Context.Workspace)
            throw new IOException("Unmarked practice workspace.");

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        hash.AppendData(File.ReadAllBytes(database.Paths.MarkerPath));

        hash.AppendData(File.ReadAllBytes(database.Paths.DatabasePath));

        var wal = database.Paths.DatabasePath + "-wal";

        if (File.Exists(wal))
            hash.AppendData(File.ReadAllBytes(wal));

        return Convert.ToHexString(hash.GetHashAndReset());

        #endregion
    }

    internal static void Restore(PracticeDatabase database, string backup)
    {
        #region Restore without deleting the failed replacement

        database.Paths.CheckContainedPath();

        if (Directory.Exists(database.Paths.DirectoryPath))
            Directory.Move(
                database.Paths.DirectoryPath,
                database.Paths.DirectoryPath + "-failed-" + Guid
                .NewGuid()
                .ToString(
                "N"));

        Directory.Move(backup, database.Paths.DirectoryPath);

        #endregion
    }
}
