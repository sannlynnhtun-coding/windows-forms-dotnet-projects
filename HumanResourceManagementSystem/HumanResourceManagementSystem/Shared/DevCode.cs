#nullable enable
using System.Diagnostics.CodeAnalysis;

using System.Windows.Forms;
using System;
using System.Data;
using System.Data.Common;

using HumanResourceManagementSystem.Shared;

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

    internal static CommandDefinition Sql(
        this DbConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        var values = new DynamicParameters();

        foreach (var parameter in parameters)
            values.Add(parameter.Name, parameter.Value);

        return new CommandDefinition(text, values, transaction);
    }

    internal static bool IsDuplicateRecord(this SqliteException exception) =>
        exception.SqliteExtendedErrorCode is 1555 or 2067
        || exception.Message.Contains("UNIQUE constraint failed:", StringComparison.OrdinalIgnoreCase);

    internal static DataTable ReadTable(
this DbConnection connection,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Prepare command

        using var reader = connection.ExecuteReader(connection.Sql(null, text, parameters));
        var table = new DataTable();

        #endregion

        #region Load

        table.Load(reader);

        #endregion

        #region Return operation result

        return table;

        #endregion
    }

    internal static DataTable ReadReportTable(
        this DbConnection connection,
        DataTable table,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        using var reader = connection.ExecuteReader(connection.Sql(null, text, parameters));

        while (reader.Read())
        {
            var row = table.NewRow();

            foreach (DataColumn column in table.Columns)
            {
                var value = reader[column.ColumnName];

                row[column] = value is DBNull
                    ? value
                    : Convert.ChangeType(value, column.DataType, System.Globalization.CultureInfo.InvariantCulture);
            }

            table.Rows.Add(row);
        }

        return table;
    }

    #endregion

    #region Date calculations

    internal static int AgeOn(this DateTime birth, DateTime today)
    {
        #region Prepare age

        int age = today.Year - birth.Year;

        #endregion

        #region Process conditional steps

        if (birth.Date > today.Date.AddYears(-age))
            age--;

        #endregion

        #region Return operation result

        return age;

        #endregion
    }

    #endregion

}
