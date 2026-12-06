using CafeBilling.Features.Owner.DayClose;

namespace CafeBilling.Features.Business.CafeBilling;

public sealed class DayCloseForm : Form
{
    private readonly DayCloseShowDayCloseService _show;

    private readonly DayCloseCloseDayService _close;

    private readonly TextBox _count = new()
    {
        Width = 260,
        AccessibleName = "Counted cash"
    };

    private readonly Label _expected = new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 14, FontStyle.Bold),
        Margin = new Padding(
        0,
        6,
        0,
        12)
    };

    private readonly Label _difference = new()
    {
        AutoSize = true,
        Margin = new Padding(0, 8, 0, 10)
    };

    private readonly Label _feedback = new()
    {
        AutoSize = true,
        MaximumSize = new Size(480, 0)
    };

    private readonly Button _confirm;

    private DrawerPreview? _preview;

    public DayCloseForm(DayCloseShowDayCloseService show, DayCloseCloseDayService close)
    {
        #region Present expected cash, counted cash and the live difference

        _show = show;

        _close = close;

        var panel = CafeLook.Flow();
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;

        _confirm = CafeLook.Button("Confirm day close", (_, _) => Confirm(), true);

        var actions = new FlowLayoutPanel
        {
            AutoSize = true
        };

        actions.Controls.AddRange([_confirm, CafeLook.Button("Refresh totals", (_, _) => RefreshDrawer())]);

        panel.Controls.AddRange(
            [
            _expected, new Label
            {
                Text = "Counted cash",
                AutoSize = true
            }, _count, _difference, actions, _feedback
        ]);

        _count.TextChanged += (_, _) => UpdateDifference();

        Load += (_, _) => RefreshDrawer();

        CafeLook.Apply(this, "Day close", panel, new Size(590, 490));

        #endregion
    }

    private void RefreshDrawer()
    {
        #region Keep the entered amount while refreshing the current drawer

        _preview = null;

        var result = _show.ShowDayClose();

        if (this.ShowCafeFailure(result))
        {
            _expected.Text = "Drawer totals unavailable";

            _confirm.Enabled = false;

            _count.Enabled = false;

            return;
        }

        _preview = result.RequireData();

        _expected.Text = $"{_preview.Day} · Expected cash {_preview.ExpectedMinor.CafeMoney()}";

        _count.Enabled = _preview.Existing is null;

        if (_preview.Existing is { } closed)
        {
            _count.Text = (closed.CountedMinor / 100m).ToString("F2", CultureInfo.CurrentCulture);

            _feedback.Text = $"Day closed by {closed.Operator}. New sales are locked.";
        }
        else
        {
            _feedback.Text = "Count the drawer before closing. Closing locks new sales for this date.";
        }

        UpdateDifference();

        #endregion
    }

    private void UpdateDifference()
    {
        #region Show a signed variance for a valid counted amount

        var counted = _count.ReadCafeAmount();
        var delta = _preview?.Existing?.DifferenceMinor
            ?? (counted is { } amount && _preview is { } preview ? amount - preview.ExpectedMinor : null);

        _difference.Text = delta is { } variance
            ? "Difference " + (variance > 0 ? "+" : "") + variance.CafeMoney()
            : "Difference —";

        _confirm.Enabled = _preview is { Existing: null } && counted.HasValue;

        #endregion
    }

    private void Confirm()
    {
        #region Confirm and persist the drawer reconciliation

        if (_preview is not { Existing: null } preview || _count.ReadCafeAmount() is not long counted)
            return;

        var answer = MessageBox.Show(
            this,
            $"Close {preview.Day} with counted cash {counted.CafeMoney()}? New sales will be locked for this date.",
            "Confirm drawer close",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
            return;

        var result = _close.CloseDay(new(preview.Day, preview.ExpectedMinor, counted));

        RefreshDrawer();

        if (result.IsFailure && _preview?.Existing is null)
            _feedback.Text = result.Error.Reason;

        #endregion
    }
}
