using CafeBilling.Shared.Database;

namespace CafeBilling.Features.Business.CafeBilling;

public sealed class DayCloseForm : Form
{
    private readonly CafeBillingDatabase _database;
    private readonly Label _expectedLabel = new();
    private readonly NumericUpDown _actualInput = new();
    private readonly Button _reconcileButton = new();
    private readonly Label _diffLabel = new();
    private long _expectedMinor;

    public DayCloseForm(CafeBillingDatabase database)
    {
        _database = database;

        Text = "RoastHouse Cafe — End-of-Day Cash Reconciliation";
        Width = 460;
        Height = 300;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        _expectedLabel.Location = new Point(24, 24);
        _expectedLabel.Size = new Size(390, 32);
        _expectedLabel.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        _actualInput.Minimum = 0;
        _actualInput.Maximum = 10000000;
        _actualInput.Location = new Point(24, 72);
        _actualInput.Width = 390;

        _reconcileButton.Text = "Calculate Cash Difference";
        _reconcileButton.Location = new Point(24, 116);
        _reconcileButton.Size = new Size(390, 36);
        _reconcileButton.FlatStyle = FlatStyle.Flat;
        _reconcileButton.FlatAppearance.BorderSize = 0;
        _reconcileButton.BackColor = Color.FromArgb(79, 70, 229);
        _reconcileButton.ForeColor = Color.White;
        _reconcileButton.Click += (_, _) => OnReconcile();

        _diffLabel.Location = new Point(24, 172);
        _diffLabel.Size = new Size(390, 48);
        _diffLabel.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

        Controls.AddRange(new Control[] { _expectedLabel, _actualInput, _reconcileButton, _diffLabel });
        Load += (_, _) => LoadExpected();
    }

    private void LoadExpected()
    {
        _expectedMinor = _database.GetDailySummary().TotalRevenueMinor;
        _expectedLabel.Text = $"Expected Drawer Total: {_expectedMinor} minor";
        _actualInput.Value = _expectedMinor;
    }

    private void OnReconcile()
    {
        var diff = (long)_actualInput.Value - _expectedMinor;
        _diffLabel.ForeColor = diff == 0 ? Color.FromArgb(4, 120, 87) : Color.FromArgb(190, 18, 60);
        _diffLabel.Text = diff == 0 ? "Balanced: 0 difference." : $"Difference: {diff} minor";
    }
}
