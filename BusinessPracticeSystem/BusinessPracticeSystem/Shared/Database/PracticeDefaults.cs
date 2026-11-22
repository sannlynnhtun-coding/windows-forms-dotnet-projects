using BusinessPracticeSystem.Shared.PracticeData;

namespace BusinessPracticeSystem.Shared.Database;

public static class PracticeDefaults
{
    public static PracticeContext Context(string workspace = "demo")
    {
        #region Resolve explicit practice-only configuration

        var configured = Environment.GetEnvironmentVariable("WINDOWS_FORMS_PRACTICE_ROOT");
        var root = configured ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsFormsPractice",
            PracticeContext.Host);

        if (configured is not null && (!Path.IsPathFullyQualified(root) || !Directory.Exists(root)))
            throw new ArgumentException(
                "WINDOWS_FORMS_PRACTICE_ROOT must name an existing absolute practice directory.");

        return new(root, workspace, new DateOnly(2026, 11, 23), PracticeFixtures.BranchIdentity(workspace));

        #endregion
    }
}
