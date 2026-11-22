using System.Windows.Forms;

namespace PayrollSystem.Shared.Presentation;

internal static class FormPresentation
{
    internal static void ClearTextFields(Control container)
    {
        #region Clear Text Fields

        foreach (Control control in container.Controls)
            if (control is TextBox or RichTextBox)
                control.Text = string.Empty;

        #endregion
    }

    internal static void WrapGrid(DataGridView grid) => grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
}
