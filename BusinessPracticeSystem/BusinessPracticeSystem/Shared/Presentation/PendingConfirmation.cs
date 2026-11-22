using BusinessPracticeSystem.Shared.Database;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BusinessPracticeSystem.Shared.Presentation;

public sealed class PendingConfirmation<T> where T : class
{
    #region Independent presentation state ownership

    private readonly PracticeDatabase database;

    private readonly string name;

    public PendingConfirmation(PracticeDatabase database, string titleTag)
    {
        if (!Regex.IsMatch(titleTag, "^title-[0-9]{2}$"))
            throw new ArgumentException("Use an explicit title tag for confirmation state.");

        this.database = database;

        name = titleTag + "-pending.json";
    }

    private string PathName => Path.Combine(database.Paths.DirectoryPath, name);

    #endregion

    public Result<T?> Load(Func<T, bool> validate)
    {
        #region Read retained UI state without submitting it

        try
        {
            database.Paths.CheckContainedPath();

            if (!File.Exists(PathName))
                return Result<T?>.Success(null);

            if ((File.GetAttributes(PathName) & FileAttributes.ReparsePoint) != 0)
                return Result<T?>.InvalidDataError("Pending confirmation cannot be a linked file.");

            var input = JsonSerializer.Deserialize<T>(File.ReadAllText(PathName));

            if (input is null || !validate(input))
                return Result<T?>.InvalidDataError(
                    "Pending confirmation is invalid. Inspect saved records before resetting the practice workspace.");

            return Result<T?>.Success(input);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return Result<T?>.SystemError(
                "Pending confirmation cannot be read. Inspect the retained practice data before starting another payment.");
        }

        #endregion
    }

    public Result<bool> Save(T input)
    {
        #region Publish the captured request before attempting a write

        try
        {
            database.Paths.CheckContainedPath();

            var temporary = PathName + "." + Guid.NewGuid().ToString("N") + ".tmp";

            File.WriteAllText(temporary, JsonSerializer.Serialize(input));

            File.Move(temporary, PathName, true);

            return Result<bool>.Success(true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Result<bool>.SystemError(
                "Payment was not started because its pending confirmation could not be retained.");
        }

        #endregion
    }

    public void Clear()
    {
        #region Clear only the owned state file after a known outcome

        database.Paths.CheckContainedPath();

        File.Delete(PathName);

        #endregion
    }
}
