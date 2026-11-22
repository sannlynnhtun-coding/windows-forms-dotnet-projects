namespace BusinessPracticeSystem.Features.Home.CollectionHome;

public sealed partial class CollectionHomeForm
{
    #region Home controls

    private ListBox titles = new();

    private TextBox workspace = new();

    private Button open = new();

    private Button setup = new();

    private Label status = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange the business practice home

        Text = "Business Practice System";

        ClientSize = new Size(1040, 640);

        MinimumSize = new Size(860, 520);

        Font = new Font("Segoe UI", 10);

        StartPosition = FormStartPosition.CenterScreen;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 5
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        layout.Controls.Add(
            new Label
        {
            Text = "Business, POS & Inventory",
            UseMnemonic = false,
            Font = new Font(
            "Segoe UI",
            19,
            FontStyle.Bold),
            AutoSize = true
        });

        var context = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        context.Controls.Add(
            new Label
        {
            Text = "Practice workspace",
            AutoSize = true,
            Margin = new Padding(0, 8, 12, 0)
        });

        workspace.Width = 240;

        context.Controls.Add(workspace);

        layout.Controls.Add(context);

        titles.Dock = DockStyle.Fill;
        titles.HorizontalScrollbar = true;

        layout.Controls.Add(titles);

        open.Text = "Open selected title";
        open.AutoSize = true;

        setup.Text = "Create / reset sample data";
        setup.AutoSize = true;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 8, 0, 0)
        };

        buttons.Controls.AddRange(new Control[] { open, setup });

        layout.Controls.Add(buttons);

        status.Dock = DockStyle.Fill;

        layout.Controls.Add(status);

        Controls.Add(layout);

        #endregion
    }
}
