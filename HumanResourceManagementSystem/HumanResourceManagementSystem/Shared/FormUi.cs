using System.Windows.Forms;

namespace HumanResourceManagementSystem.Shared;

internal static class FormUi
{
    internal static void Clear(Control container)
    {
        #region Clear

        foreach (Control control in container.Controls)
        {
            if (control is TextBoxBase)
                control.Text = string.Empty;
            else if (control.HasChildren)
                Clear(control);
        }

        #endregion
    }

    internal static void Bind(DataGridView grid, System.Data.DataTable table)
    {
        #region Apply operation changes

        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.DataSource = table;

        #endregion
    }

    internal static void Hide(DataGridView grid, params int[] columns)
    {
        #region Hide

        foreach (int index in columns)
            if (index < grid.Columns.Count)
                grid.Columns[index].Visible = false;

        #endregion
    }
}
