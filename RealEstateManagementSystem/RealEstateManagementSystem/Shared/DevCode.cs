#nullable enable
using System.Diagnostics.CodeAnalysis;

using System.Windows.Forms;
using System;
using System.Data;
using System.Data.Common;



using System.IO;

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

        using var reader = connection.ExecuteReader(connection.Sql(transaction, text, parameters));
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
        string query,
        params (string Name, object? Value)[] parameters)
    {
        var raw = connection.ReadTable(query, parameters);
        var report = new DataTable();

        foreach (DataColumn column in raw.Columns)
        {
            var type = column.ColumnName.ToUpperInvariant() switch
            {
                "ATDATE" or "CALLDATE" or "CALLTIME" or "CHEQUEDATE" or "CREDITDATE"
                    or "EXPIRYDATE" or "FINANCIALYEAREND" or "FINANCIALYEARFROM" or "FIRSTDAY"
                    or "FROMDATE" or "INSTALLMENTDATE" or "INVENTORYDATE" or "INVOICEDATE"
                    or "LDATE" or "MFGDATE" or "PLOTSELLDATE" or "PURCHASEDATE" or "RECEIPTDATE"
                    or "SALEDATE" or "TODATE" or "VENDORINVOICEDATE" or "VISITDATE" or "VISITTIME" => typeof(DateTime),
                _ when column.DataType == typeof(long) => typeof(int),
                _ => column.DataType
            };

            report.Columns.Add(column.ColumnName, type);
        }

        foreach (DataRow row in raw.Rows)
        {
            var output = report.NewRow();

            foreach (DataColumn column in report.Columns)
            {
                var value = row[column.ColumnName];

                output[column] = value is DBNull || column.DataType.IsInstanceOfType(value)
                    ? value
                    : Convert.ChangeType(value, column.DataType, System.Globalization.CultureInfo.InvariantCulture);
            }

            report.Rows.Add(output);
        }

        return report;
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

        var command = connection.Sql(
            transaction,
            "SELECT MAX([" + column + "]) FROM [" + table + "]");
        var value = connection.ExecuteScalar(command);

        #endregion

        #region Return operation result

        return value is null || value == DBNull.Value ? 1 : checked(Convert.ToInt32(value) + 1);

        #endregion
    }

    #endregion

    #region Company paths and names

    public static string ToCompanyConnectionString(this string path) => new SqliteConnectionStringBuilder
    {
        DataSource = path,
        Mode = SqliteOpenMode.ReadWrite,
        Pooling = false
    }.ConnectionString;

    internal static void BackupCompanyTo(this DbConnection connection, string path)
    {
        #region Create a consistent backup before publishing it

        var temporary = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".db");
        var escaped = temporary.Replace("'", "''");

        try
        {
            connection.Execute($"VACUUM INTO '{escaped}'", commandTimeout: 120);

            File.Move(temporary, path);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }

        #endregion
    }

    public static bool IsValidCompanyName([NotNullWhen(true)] this string? name) => !name.IsNullOrEmpty()
        && name == name.Trim()
        && name != "."
        && name != ".."
        && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;

    #endregion

}
