namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class VoidReasonForm : Form
{
    private readonly TextBox _reason = new()
    {
        Dock = DockStyle.Top,
        MaxLength = 200,
        PlaceholderText = "Why is this draft item being voided?"
    };

    public string Reason => _reason.Text;

    public VoidReasonForm()
    {
        #region Present one focused confirmation screen

        this.ApplyBistroTheme("Void draft item");

        MinimumSize = new Size(580, 260);

        Size = new Size(640, 300);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12)
        };
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 70
        };

        actions.Controls.Add(
            "Confirm void".BistroButton(
            (_, _) =>
        {
            DialogResult = DialogResult.OK;

            Close();
        },
            true));
        actions.Controls.Add(
            "Keep item".BistroButton(
            (_, _) =>
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }));

        content.Controls.Add(_reason);

        Controls.Add(content);
        Controls.Add(actions);

        content.BringToFront();

        #endregion
    }
}
