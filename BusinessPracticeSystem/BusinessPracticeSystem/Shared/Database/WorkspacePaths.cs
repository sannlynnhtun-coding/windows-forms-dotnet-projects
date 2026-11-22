using System.Text.RegularExpressions;

namespace BusinessPracticeSystem.Shared.Database;

public sealed class WorkspacePaths
{
    #region Workspace paths

    public string Root
    {
        get;
    }

    public string DirectoryPath
    {
        get;
    }

    public string DatabasePath => Path.Combine(DirectoryPath, "practice.db");

    public string MarkerPath => Path.Combine(DirectoryPath, "practice.json");

    #endregion

    public WorkspacePaths(string root, string workspace)
    {
        #region Validate and resolve a contained workspace

        if (!Path.IsPathFullyQualified(root))
            throw new ArgumentException("Practice root must be an absolute directory.");

        if (!Regex.IsMatch(workspace, "^[A-Za-z0-9][A-Za-z0-9_-]{0,63}$"))
            throw new ArgumentException("Use 1–64 letters, digits, hyphens or underscores for the workspace.");

        Root = Path.GetFullPath(root);

        DirectoryPath = Path.GetFullPath(Path.Combine(Root, workspace));

        if (!DirectoryPath.StartsWith(
            Root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Workspace must stay inside the practice root.");

        CheckContainedPath();

        #endregion
    }

    public void CheckContainedPath()
    {
        #region Reject linked workspace paths before file operations

        foreach (var path in new[] { Root, DirectoryPath, DatabasePath, MarkerPath })
        {
            if ((Directory.Exists(path) || File.Exists(path))
                && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Practice paths cannot be symbolic links or junctions.");
        }

        #endregion
    }
}
