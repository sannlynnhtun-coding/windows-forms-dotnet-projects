using System.Windows.Forms;

namespace RealEstateManagementSystem.Shared;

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

    internal static void Rows(DataGridView grid, System.Data.DataTable table)
    {
        #region Apply operation changes

        grid.AllowUserToAddRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        grid.Rows.Clear();

        #endregion

        #region Process items

        foreach (System.Data.DataRow row in table.Rows)
            grid.Rows.Add(row.ItemArray);

        #endregion
    }

    internal static void Choices(ComboBox control, System.Data.DataTable table, string column)
    {
        #region Prepare operation data

        string selected = control.Text;

        #endregion

        #region Apply operation changes

        control.Items.Clear();

        #endregion

        #region Process items

        foreach (System.Data.DataRow row in table.Rows)
            control.Items.Add(System.Convert.ToString(row[column]));

        #endregion

        #region Apply operation changes

        control.Text = selected;

        #endregion
    }
}
