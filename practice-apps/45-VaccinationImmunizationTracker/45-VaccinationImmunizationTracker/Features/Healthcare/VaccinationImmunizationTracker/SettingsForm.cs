using VaccinationImmunizationTracker.Shared.Database;

namespace VaccinationImmunizationTracker.Features.Healthcare.VaccinationImmunizationTracker;

public sealed class SettingsForm : Form
{
    private readonly VaccinationImmunizationTrackerDatabase _database;
    private readonly TextBox _orgNameBox = new();
    private readonly NumericUpDown _taxRateInput = new();
    private readonly Button _saveButton = new();
    private readonly Label _statusLabel = new();

    public SettingsForm(VaccinationImmunizationTrackerDatabase database)
    {
        _database = database;

        Text = "45-VaccinationImmunizationTracker — Settings";
        Width = 460;
        Height = 280;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        _orgNameBox.PlaceholderText = "Organization / Store Name";
        _orgNameBox.Location = new Point(24, 28);
        _orgNameBox.Width = 390;

        _taxRateInput.DecimalPlaces = 2;
        _taxRateInput.Minimum = 0;
        _taxRateInput.Maximum = 50;
        _taxRateInput.Location = new Point(24, 72);
        _taxRateInput.Width = 390;

        _saveButton.Text = "Save Settings";
        _saveButton.Location = new Point(24, 118);
        _saveButton.Size = new Size(390, 36);
        _saveButton.FlatStyle = FlatStyle.Flat;
        _saveButton.FlatAppearance.BorderSize = 0;
        _saveButton.BackColor = Color.FromArgb(5, 150, 105);
        _saveButton.ForeColor = Color.White;
        _saveButton.Click += (_, _) => OnSave();

        _statusLabel.Location = new Point(24, 170);
        _statusLabel.Size = new Size(390, 36);
        _statusLabel.ForeColor = Color.FromArgb(4, 120, 87);

        Controls.AddRange(new Control[] { _orgNameBox, _taxRateInput, _saveButton, _statusLabel });
        Load += (_, _) => LoadSettings();
    }

    private void LoadSettings()
    {
        var settings = _database.GetSettings();
        _orgNameBox.Text = settings.TryGetValue("OrgName", out var org) ? org : "45-VaccinationImmunizationTracker";
        if (settings.TryGetValue("TaxRate", out var tax) && decimal.TryParse(tax, out var rate))
            _taxRateInput.Value = rate;
    }

    private void OnSave()
    {
        _database.SaveSetting("OrgName", _orgNameBox.Text.Trim());
        _database.SaveSetting("TaxRate", _taxRateInput.Value.ToString("0.00"));
        _statusLabel.Text = "Settings saved to Turso SQLite.";
    }
}
