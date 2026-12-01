#nullable enable
using System.Diagnostics.CodeAnalysis;

using System;
using System.Data;
using System.Data.Common;
using System.Windows.Forms;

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

    #region Database commands

    internal static CommandDefinition Sql(
        this DbConnection connection,
        DbTransaction? transaction,
        string text,
        params (string Name, object? Value)[] parameters)
    {
        return TursoDatabase.TursoDb.CreateCommand(transaction, text, parameters);
    }

    internal static bool IsDuplicateRecord(this SqliteException exception) =>
        exception.SqliteExtendedErrorCode is 1555 or 2067
        || exception.Message.Contains("UNIQUE constraint failed:", StringComparison.OrdinalIgnoreCase);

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

    #region Form presentation

    internal static void ClearTextFields(this Control container)
    {
        #region Clear Text Fields

        foreach (Control control in container.Controls)
            if (control is TextBox or RichTextBox)
                control.Text = string.Empty;

        #endregion
    }

    internal static void WrapGrid(this DataGridView grid) => grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

    #endregion

}
