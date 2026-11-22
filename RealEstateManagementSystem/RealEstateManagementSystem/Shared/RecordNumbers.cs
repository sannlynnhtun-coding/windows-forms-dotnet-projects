using System;
using System.Data.Common;

namespace RealEstateManagementSystem.Shared;

internal static class RecordNumbers
{
    // Table and column arguments are internal schema constants, never user input.
    internal static int Next(DbConnection connection, DbTransaction transaction, string table, string column)
    {
        #region Prepare operation data

        using var command = Sql.Command(connection, transaction, "SELECT MAX([" + column + "]) FROM [" + table + "]");
        var value = command.ExecuteScalar();

        #endregion

        #region Return operation result

        return value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(value) + 1);

        #endregion
    }
}
