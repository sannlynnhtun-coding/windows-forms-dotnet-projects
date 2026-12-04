using System.Diagnostics.CodeAnalysis;

namespace Shared;

public static class DevCode
{
    #region String extensions

    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    #endregion

    #region Approved Bistro presentation

    public static void ApplyBistroTheme(this Form form, string title)
    {
        form.Text = "Bistro POS - " + title;
        form.Size = new Size(1180, 760);
        form.MinimumSize = new Size(960, 640);
        form.StartPosition = FormStartPosition.CenterParent;
        form.BackColor = Color.FromArgb(245, 243, 236);
        form.ForeColor = Color.FromArgb(32, 53, 43);
        form.Font = new Font("Segoe UI", 10f);
        form.Padding = new Padding(20);

        var heading = new Label
        {
            Name = "BistroHeading",
            Text = "bistro.  /  " + title,
            Dock = DockStyle.Top,
            Height = 58,
            Font = new Font(
            "Segoe UI",
            22f,
            FontStyle.Bold)
        };

        form.Controls.Add(heading);

        form.Load += (_, _) => heading.SendToBack();
    }

    public static Button BistroButton(this string text, EventHandler action, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(140, 48),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Color.FromArgb(
            37,
            76,
            58) : Color.White,
            ForeColor = primary ? Color.White : Color.FromArgb(
            32,
            53,
            43),
            Margin = new Padding(
            6),
            Padding = new Padding(
            10)
        };

        button.FlatAppearance.BorderColor = Color.FromArgb(190, 202, 188);

        button.Click += action;

        return button;
    }

    public static void StyleBistroGrid(this DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.RowHeadersVisible = false;

        grid.RowTemplate.Height = 42;

        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
    }

    public static string Money(this long minor) => (minor / 100m).ToString("N2");

    public static bool ShowFailure<T>(this Form form, Result<T> result)
    {
        if (!result.IsFailure)
            return false;

        MessageBox.Show(form, result.Error.Reason, "Bistro POS", MessageBoxButtons.OK, MessageBoxIcon.Information);

        return true;
    }

    public static void FormatColumn(this DataGridView grid, string name, string? format = null, bool hide = false)
    {
        var column = grid.Columns[name];

        if (column is null)
            return;

        column.Visible = !hide;

        if (format is null)
            return;

        column.DefaultCellStyle.Format = format;
        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    #endregion
}
