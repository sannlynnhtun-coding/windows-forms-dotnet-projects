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

    #region Sequence numbers

    internal static string ReadYearlySequence(
this DbConnection connection,
        DbTransaction? transaction,
        string name,
        TimeProvider clock,
        bool locked = false)
    {
        #region Prepare command

        using var command = connection.CreateSqlCommand(
            transaction,
            "SELECT CONCAT(STRT,`END`) FROM tblautonumber WHERE DESCRIPTION=@name" + (locked ? " FOR UPDATE" : ""),
            ("@name", name));
        string? value = Convert.ToString(command.ExecuteScalar());

        #endregion

        #region Return operation result

        return value.IsNullOrZeroLength() ? string.Empty : clock.GetLocalNow().Year.ToString() + value;

        #endregion
    }

    internal static void AdvanceSequence(this DbConnection connection, DbTransaction? transaction, string name)
    {
        #region Prepare command

        using var command = connection.CreateSqlCommand(
            transaction,
            "UPDATE tblautonumber SET `END`=`END`+`INCREMENT` WHERE DESCRIPTION=@name",
            ("@name", name));

        #endregion

        #region Execute non query

        command.ExecuteNonQuery();

        #endregion
    }

    #endregion

}
