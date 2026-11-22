namespace BusinessPracticeSystem.Features.Catalog.PartyMaintenance;

public sealed partial class PartyMaintenanceForm
{
    #region Party controls

    private DataGridView grid = new();

    private TextBox reference = new();

    private TextBox partyName = new();

    private Button save = new();

    private Button fresh = new();

    private Button refresh = new();

    private Label status = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange synthetic customer or supplier maintenance

        ClientSize = new Size(900, 540);

        Font = new Font("Segoe UI", 10);

        StartPosition = FormStartPosition.CenterParent;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 3
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoGenerateColumns = false;

        foreach (var field in new[] { "Type", "Reference", "Name" })
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                HeaderText = field,
                DataPropertyName = field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        var editor = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            Padding = new Padding(
            0,
            16,
            0,
            0)
        };

        reference.Width = 200;

        partyName.Width = 300;

        reference.PlaceholderText = "Practice reference";

        partyName.PlaceholderText = "Fictional party name";

        fresh.Text = "New record";

        save.Text = "Save record";

        refresh.Text = "Refresh";

        foreach (var button in new[] { fresh, save, refresh })
            button.AutoSize = true;

        editor.Controls.AddRange(new Control[] { reference, partyName, fresh, save, refresh });

        status.Dock = DockStyle.Fill;

        layout.Controls.Add(grid);
        layout.Controls.Add(editor);
        layout.Controls.Add(status);

        Controls.Add(layout);

        #endregion
    }
}
