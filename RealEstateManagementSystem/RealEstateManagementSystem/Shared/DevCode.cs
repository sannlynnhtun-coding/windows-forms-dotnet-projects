#nullable enable
using System.Diagnostics.CodeAnalysis;

using System.Windows.Forms;
using System;
using System.Data;
using System.Data.Common;



using System.IO;
using System.Data.OleDb;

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

    internal static void LoadRows(this DataGridView grid, System.Data.DataTable table)
    {
        #region Configure grid

        grid.AllowUserToAddRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        grid.Rows.Clear();

        #endregion

        #region Process items

        foreach (System.Data.DataRow row in table.Rows)
        {
            var values = row.ItemArray;
            var cells = new object[values.Length];

            values.CopyTo(cells, 0);

            grid.Rows.Add(cells);
        }

        #endregion
    }

    internal static void LoadChoices(this ComboBox control, System.Data.DataTable table, string column)
    {
        #region Prepare selected

        string selected = control.Text;

        #endregion

        #region Clear

        control.Items.Clear();

        #endregion

        #region Process items

        foreach (System.Data.DataRow row in table.Rows)
        {
            var item = System.Convert.ToString(row[column]);

            if (item is null)
                throw new ArgumentNullException(nameof(item));

            control.Items.Add(item);
        }

        #endregion

        #region Configure control

        control.Text = selected;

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

    internal static DataTable ReadTable(
this DbConnection connection,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Read

        return connection.ReadTable(null, text, parameters);

        #endregion
    }

    internal static DataTable ReadTable(
this System.Data.Common.DbConnection connection,
        System.Data.Common.DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Prepare command

        using var command = connection.CreateSqlCommand(transaction, text, parameters);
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

    #region Database commands

    // Table and column arguments are internal schema constants, never user input.
    internal static int NextRecordNumber(
        this DbConnection connection,
        DbTransaction? transaction,
        string table,
        string column)
    {
        #region Prepare command

        using var command = connection.CreateSqlCommand(
            transaction,
            "SELECT MAX([" + column + "]) FROM [" + table + "]");
        var value = command.ExecuteScalar();

        #endregion

        #region Return operation result

        return value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(value) + 1);

        #endregion
    }

    #endregion

    #region Company paths and names

    public static string ToCompanyConnectionString(this string path) => new OleDbConnectionStringBuilder
    {
        Provider = "Microsoft.Jet.OLEDB.4.0",
        DataSource = path
    }.ConnectionString + ";OLE DB Services=-2";

    public static bool IsValidCompanyName([NotNullWhen(true)] this string? name) => !name.IsNullOrEmpty()
        && name == name.Trim()
        && name != "."
        && name != ".."
        && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    #endregion

}
