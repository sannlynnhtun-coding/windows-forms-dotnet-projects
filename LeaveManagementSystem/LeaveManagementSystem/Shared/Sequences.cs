using Shared;
using System;
using System.Data.Common;

namespace LeaveManagementSystem.Shared;

internal static class Sequences
{
    internal static string Read(
        DbConnection connection,
        DbTransaction transaction,
        string name,
        TimeProvider clock,
        bool locked = false)
    {
        #region Prepare command

        using var command = Sql.Command(
            connection,
            transaction,
            "SELECT CONCAT(STRT,`END`) FROM tblautonumber WHERE DESCRIPTION=@name" + (locked ? " FOR UPDATE" : ""),
            ("@name", name));
        string value = Convert.ToString(command.ExecuteScalar());

        #endregion

        #region Return operation result

        return value.IsNullOrZeroLength() ? string.Empty : clock.GetLocalNow().Year.ToString() + value;

        #endregion
    }

    internal static void Advance(DbConnection connection, DbTransaction transaction, string name)
    {
        #region Prepare command

        using var command = Sql.Command(
            connection,
            transaction,
            "UPDATE tblautonumber SET `END`=`END`+`INCREMENT` WHERE DESCRIPTION=@name",
            ("@name", name));

        #endregion

        #region Execute non query

        command.ExecuteNonQuery();

        #endregion
    }
}
