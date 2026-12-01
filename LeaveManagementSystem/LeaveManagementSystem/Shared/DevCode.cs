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

    internal static CommandDefinition Sql(
        this DbConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        return TursoDatabase.TursoDb.CreateCommand(transaction, text, parameters);
    }

    internal static string LegacyPasswordHash(this string password) =>
        Convert
            .ToHexString(System.Security.Cryptography.SHA1.HashData(System.Text.Encoding.UTF8.GetBytes(password)))
            .ToLowerInvariant();

    internal static DataTable ReadTable(
this DbConnection connection,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        #region Read through the common Turso library

        return TursoDatabase.TursoDb.ReadTable(connection, null, text, parameters);

        #endregion
    }

    #endregion

    #region Sequence numbers

    internal static string ReadYearlySequence(
this DbConnection connection,
        DbTransaction? transaction,
        string name,
        TimeProvider clock)
    {
        #region Prepare command

        var command = connection.Sql(
            transaction,
            "SELECT STRT || `END` FROM tblautonumber WHERE DESCRIPTION=@name",
            ("@name", name));
        string? value = connection.ExecuteScalar<string>(command);

        #endregion

        #region Return operation result

        return value.IsNullOrZeroLength() ? string.Empty : clock.GetLocalNow().Year.ToString() + value;

        #endregion
    }

    internal static void AdvanceSequence(this DbConnection connection, DbTransaction? transaction, string name)
    {
        #region Prepare command

        var command = connection.Sql(
            transaction,
            "UPDATE tblautonumber SET `END`=`END`+`INCREMENT` WHERE DESCRIPTION=@name",
            ("@name", name));

        #endregion

        #region Execute non query

        connection.Execute(command);

        #endregion
    }

    #endregion

}
