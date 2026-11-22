using Shared;
using System;
using System.IO;

namespace LibraryManagementSystem.Shared;

public sealed class BorrowerPhotos(string directory)
{
    public StagedBorrowerPhoto Stage(string source, string existing)
    {
        #region Validate input

        if (source.IsNullOrEmpty())
            return new(Path.GetFileName(existing ?? string.Empty), null);

        #endregion

        #region Apply operation changes

        Directory.CreateDirectory(directory);

        #endregion

        #region Prepare operation data

        string name = Guid.NewGuid().ToString("N") + Path.GetExtension(source);
        string target = Path.Combine(directory, name);

        #endregion

        #region Apply operation changes

        File.Copy(source, target);

        #endregion

        #region Return operation result

        return new(name, target);

        #endregion
    }
}

public sealed class StagedBorrowerPhoto(string fileName, string newFile) : IDisposable
{
    public string FileName => fileName;

    private bool committed;

    public void Commit() => committed = true;

    public void Dispose()
    {
        #region Dispose

        if (!committed && newFile != null)
            File.Delete(newFile);

        #endregion
    }
}
