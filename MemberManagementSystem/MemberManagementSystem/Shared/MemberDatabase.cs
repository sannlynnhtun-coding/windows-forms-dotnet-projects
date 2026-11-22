using System.Data.SQLite;
using System.IO;

namespace MemberManagementSystem.Shared;

public sealed class MemberDatabase(string filePath)
{
    public SQLiteConnection OpenConnection()
    {
        #region Apply operation changes

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath)));

        #endregion

        #region Prepare operation data

        var connection = new SQLiteConnection(
            new SQLiteConnectionStringBuilder
            {
                DataSource = filePath,
                Version = 3
            }.ConnectionString);

        #endregion

        #region Execute operation and handle failures

        try
        {
            connection.Open();

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }

        #endregion
    }
}
