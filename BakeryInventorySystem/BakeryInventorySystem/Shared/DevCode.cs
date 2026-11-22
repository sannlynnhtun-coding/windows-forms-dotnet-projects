#nullable enable
using System.Diagnostics.CodeAnalysis;

using System.Windows.Forms;
using System;
using System.Data;
using System.Data.Common;

namespace Shared;

public static class DevCode
{
    #region String validation

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        #region Check for null empty or whitespace text

        return string.IsNullOrWhiteSpace(value);

        #endregion
    }

    public static bool IsNullOrZeroLength([NotNullWhen(false)] this string? value)
    {
        #region Check for null or zero length text

        return string.IsNullOrEmpty(value);

        #endregion
    }

    #endregion

    #region Form presentation

    internal static void ClearInputFields(this Control container)
    {
        #region Clear

        foreach (Control control in container.Controls)
        {
            if (control is TextBoxBase)
                control.Text = string.Empty;
            else if (control.HasChildren)
                control.ClearInputFields();
        }

        #endregion
    }

    internal static void BindTable(this DataGridView grid, System.Data.DataTable table)
    {
        #region Configure grid

        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.DataSource = table;

        #endregion
    }

    internal static void HideColumns(this DataGridView grid, params int[] columns)
    {
        #region Hide

        foreach (int index in columns)
            if (index < grid.Columns.Count)
                grid.Columns[index].Visible = false;

        #endregion
    }

    #endregion

    #region Database commands

    internal static DbCommand CreateSqlCommand(
this DbConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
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
            @"@\w+",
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

    internal static DataTable ReadTable(
this DbConnection connection,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Prepare command

        using var command = connection.CreateSqlCommand(null, text, parameters);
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

    #endregion

}
