namespace BakeryShop.Features.Owner.DayClose;

public sealed class DayCloseForm : Form
{
    private readonly DayCloseShowDayCloseService _show;

    private readonly DayCloseCloseDayService _close;

    private readonly TextBox _count = new();

    private readonly Label _expected = BakeryUi.Section("");

    private readonly Label _difference = BakeryUi.Section("");

    private readonly Label _status = BakeryUi.Feedback();

    private readonly Button _review;

    private DrawerPreview? _preview;

    public DayCloseForm(DayCloseShowDayCloseService show, DayCloseCloseDayService close)
    {
        #region Present the two drawer values, counted cash and confirmation

        _show = show;

        _close = close;

        var view = BakeryUi.Layout([77, -100]);
        var summary = BakeryUi.Layout([-100], -55, -45);
        summary.BackColor = BakeryUi.Harvest;
        summary.Padding = new Padding(12, 0, 0, 0);

        summary.Controls.Add(_expected, 0, 0);
        summary.Controls.Add(_difference, 1, 0);

        view.Controls.Add(summary, 0, 0);

        var panel = BakeryUi.Fields();

        panel.AddField("Counted cash", _count);

        _review = BakeryUi.Button("Review day close", (_, _) => Confirm(), true);

        panel.Controls.AddRange([_review, BakeryUi.Button("Refresh totals", (_, _) => RefreshDrawer()), _status]);

        view.Controls.Add(panel, 0, 1);

        _count.TextChanged += (_, _) => UpdateDifference();

        Load += (_, _) => RefreshDrawer();

        BakeryUi.Page(this, "Day close", view, new Size(735, 570));

        #endregion
    }

    private void RefreshDrawer()
    {
        #region Refresh the drawer while preserving an unsaved count

        var result = _show.ShowDayClose();

        if (this.ShowFailure(result))
        {
            _preview = null;

            _count.Enabled = false;

            UpdateDifference();

            return;
        }

        _preview = result.RequireData();

        _expected.Text = "Expected cash  " + _preview.ExpectedMinor.Money();

        _count.Enabled = _preview.Existing is null;

        if (_preview.Existing is { } saved)
        {
            _count.Text = (saved.CountedMinor / 100m).ToString("F2", CultureInfo.CurrentCulture);

            _status.Text = $"Closed {saved.Day} by {saved.Operator}. New sales are locked.";
        }
        else
        {
            _status.Text = $"Close {_preview.Day} after counting the drawer. New sales will be locked.";
        }

        UpdateDifference();

        #endregion
    }

    private void UpdateDifference()
    {
        var counted = _count.ReadMoney();

        _difference.Text = _preview is { } preview && counted is long amount
            ? "Difference  " + (amount - preview.ExpectedMinor).SignedMoney()
            : "Difference  —";

        _review.Enabled = _preview is { Existing: null } && counted.HasValue;
    }

    private void Confirm()
    {
        #region Confirm the same snapshot independently of subsequent cash changes

        if (_preview is not { Existing: null } preview || _count.ReadMoney() is not long counted)
            return;

        var answer = MessageBox.Show(
            this,
            $"Close {preview.Day}?\nCounted {counted.Money()} against {preview.ExpectedMinor.Money()}.\n"
            + $"Difference {(counted - preview.ExpectedMinor).SignedMoney()}. New sales will be locked.",
            "Confirm drawer close",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
            return;

        var result = _close.CloseDay(new(preview.Day, preview.ExpectedMinor, counted));

        RefreshDrawer();

        if (result.IsFailure && _preview?.Existing is null)
            _status.Text = result.Error.Reason;

        #endregion
    }
}
