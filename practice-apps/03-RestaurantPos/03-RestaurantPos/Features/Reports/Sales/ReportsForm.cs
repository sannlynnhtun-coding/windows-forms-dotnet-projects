using RestaurantPos.Features.Reports.Sales;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class ReportsForm : Form
{
    private readonly SalesShowDailySalesService _read;

    private readonly DateTimePicker _day = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd-MM-yyyy",
        Width = 180
    };

    private readonly DataGridView _grid = new();

    private readonly Label _summary = new()
    {
        Dock = DockStyle.Bottom,
        Height = 60
    };

    public ReportsForm(SalesShowDailySalesService read, TimeProvider clock)
    {
        _read = read;

        this.ApplyBistroTheme("Daily sales");

        _day.Value = clock.GetUtcNow().ToOffset(TimeSpan.FromMinutes(390)).Date;

        _grid.StyleBistroGrid();

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 70
        };

        actions.Controls.Add(_day);
        actions.Controls.Add("Load settled sales".BistroButton((_, _) => LoadReport(), true));

        Controls.Add(_grid);
        Controls.Add(_summary);
        Controls.Add(actions);

        _grid.BringToFront();

        Load += (_, _) => LoadReport();
    }

    private void LoadReport()
    {
        var result = _read.ShowDailySales(DateOnly.FromDateTime(_day.Value));

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        _grid.DataSource = data
            .Receipts
            .Select(
            receipt => new
            {
                Receipt = receipt.Id,
                Order = receipt.OrderId,
                Paid = DateTimeOffset.Parse(receipt.PaidAt).ToOffset(TimeSpan.FromMinutes(390)).ToString(
                "dd-MM-yyyy hh:mm tt"),
                Sale = receipt.TotalMinor / 100m,
                Cash = receipt.TenderedMinor / 100m,
                Change = receipt.ChangeMinor / 100m
            })
            .ToList();

        foreach (var name in new[] { "Sale", "Cash", "Change" })
            _grid.FormatColumn(name, "N2");

        _summary.Text = $"Asia/Rangoon · {data.Day:dd-MM-yyyy} · {data.Receipts.Count} settled receipt(s) · Sales {data.TotalMinor.Money()}";
    }
}
