namespace CafeBilling.Features.Business.CafeBilling;

public sealed class SettingsForm : Form
{
    private readonly CafeSettingsService _settings;

    private readonly TextBox _storeName = new()
    {
        Width = 330,
        AccessibleName = "Store name"
    };

    private readonly Label _status = new()
    {
        AutoSize = true
    };

    public SettingsForm(CafeSettingsService settings)
    {
        #region Present the café's store-name preference

        _settings = settings;

        var panel = CafeLook.Flow();
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;

        panel.Controls.AddRange(
            [
            new Label
            {
                Text = "Store name",
                AutoSize = true
            }, _storeName,
            new Label
            {
                Text = "Sales tax 0.00%",
                AutoSize = true
            },
            CafeLook.Button("Save settings", (_, _) => Save(), true), _status
        ]);

        Load += (_, _) => _storeName.Text = _settings.ReadStoreName().RequireData();

        CafeLook.Apply(this, "Settings", panel, new Size(510, 360));

        #endregion
    }

    private void Save()
    {
        #region Save a validated setting through the feature service

        var result = _settings.SaveStoreName(_storeName.Text.Trim());

        if (!this.ShowCafeFailure(result))
            _status.Text = "Store name saved.";

        #endregion
    }
}
