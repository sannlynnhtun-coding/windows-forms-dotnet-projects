using System;
using System.Data;
using System.Data.Common;

namespace HumanResourceManagementSystem.Shared;

internal static class Sql
{
    internal static DbCommand Command(
        DbConnection connection,
        DbTransaction transaction,
        string text,
        params (string Name, object Value)[] parameters)
    {
        #region Prepare operation data

        var command = connection.CreateCommand();

        #endregion

        #region Apply operation changes

        command.Transaction = transaction;
        command.CommandText = text;

        #endregion

        #region Process items

        foreach (var entry in parameters)
        {
            var parameter = command.CreateParameter();

            parameter.ParameterName = entry.Name;
            parameter.Value = entry.Value ?? DBNull.Value;

            command.Parameters.Add(parameter);
        }

        #endregion

        #region Return operation result

        return command;

        #endregion
    }

    internal static DataTable Read(
        DbConnection connection,
        string text,
        params (string Name, object Value)[] parameters)
    {
        #region Prepare operation data

        using var command = Command(connection, null, text, parameters);
        using var reader = command.ExecuteReader();
        var table = new DataTable();

        #endregion

        #region Apply operation changes

        table.Load(reader);

        #endregion

        #region Return operation result

        return table;

        #endregion
    }
}
