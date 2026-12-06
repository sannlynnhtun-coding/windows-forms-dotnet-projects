namespace BakeryShop.Features.Business.BakeryShop;

public sealed class SettingsForm : Form
{
    private readonly TextBox _name = new()
    {
        MaxLength = 100
    };

    private readonly Label _status = BakeryUi.Feedback();

    public SettingsForm(BakeryShowSettingsService show, BakerySaveSettingsService save)
    {
        #region Retain the store-name preference in the themed window

        var panel = BakeryUi.Fields();

        panel.AddField("Store name", _name);

        panel.Controls.Add(
            new Label
            {
                Text = "Sales tax 0.00%",
                AutoSize = true
            });
        panel.Controls.Add(
            BakeryUi.Button(
            "Save settings",
            (_, _) =>
        {
            var result = save.SaveSettings(_name.Text);

            if (!this.ShowFailure(result))
                _status.Text = "Store name saved.";
        },
            true));
        panel.Controls.Add(_status);

        Load += (_, _) => _name.Text = show.ShowSettings().RequireData();

        BakeryUi.Page(this, "Settings", panel, new Size(530, 420));

        #endregion
    }
}
