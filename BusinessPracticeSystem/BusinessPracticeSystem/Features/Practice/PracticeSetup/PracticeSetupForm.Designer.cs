namespace BusinessPracticeSystem.Features.Practice.PracticeSetup;

public sealed partial class PracticeSetupForm
{
    #region Setup controls

    private Label path = new();

    private Label message = new();

    private Button create = new();

    private Button reset = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange the workspace confirmation screen

        Text = "Practice workspace setup";

        ClientSize = new Size(640, 300);

        StartPosition = FormStartPosition.CenterParent;

        Font = new Font("Segoe UI", 10);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            RowCount = 4,
            ColumnCount = 1
        };

        path.Dock = DockStyle.Fill;
        path.AutoSize = true;

        message.Dock = DockStyle.Fill;
        message.AutoSize = true;

        create.Text = "Create sample data";
        create.AutoSize = true;

        reset.Text = "Preview and reset";
        reset.AutoSize = true;
        reset.Enabled = false;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true
        };

        buttons.Controls.AddRange(new Control[] { create, reset });

        layout.Controls.Add(
            new Label
        {
            Text = "Only marked synthetic practice data can be reset.",
            AutoSize = true
        });
        layout.Controls.Add(path);
        layout.Controls.Add(buttons);
        layout.Controls.Add(message);

        Controls.Add(layout);

        #endregion
    }
}
