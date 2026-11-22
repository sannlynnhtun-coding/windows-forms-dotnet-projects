using System;
using System.Data;
using System.Data.Common;

namespace RealEstateManagementSystem.Shared;

internal static class Sql
{
    internal static DbCommand Command(
        DbConnection connection,
        DbTransaction transaction,
        string text,
        params (string Name, object Value)[] parameters)
    {
        #region Prepare command

        var command = connection.CreateCommand();

        #endregion

        #region Configure command

        command.Transaction = transaction;

        #endregion

        #region Prepare values

        var values = System.Linq.Enumerable.ToDictionary(parameters, p => p.Name, p => p.Value);

        #endregion

        #region Configure command

        command.CommandText = System.Text.RegularExpressions.Regex.Replace(
            text,
            @"(?<!@)@\w+",
            match =>
        {
            var parameter = command.CreateParameter();

            parameter.ParameterName = match.Value;
            parameter.Value = values[match.Value] ?? DBNull.Value;

            command.Parameters.Add(parameter);

            return "?";
        });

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
        #region Read

        return Read(connection, null, text, parameters);

        #endregion
    }

    internal static DataTable Read(
        System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction transaction,
        string text,
        params (string Name, object Value)[] parameters)
    {
        #region Prepare command

        using var command = Command(connection, transaction, text, parameters);
        using var reader = command.ExecuteReader();
        var table = new DataTable();

        #endregion

        #region Load

        table.Load(reader);

        #endregion

        #region Return operation result

        return table;

        #endregion
    }
}
