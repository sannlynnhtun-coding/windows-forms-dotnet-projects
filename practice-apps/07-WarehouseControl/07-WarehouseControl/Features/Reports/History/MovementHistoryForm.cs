namespace WarehouseControl.Features.Reports.History;

public sealed class MovementHistoryForm : Form
{
    private readonly HistoryShowHistoryService _service;

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search reference, product, bin or ID"
    };

    private readonly ComboBox _kind = DocklineUi.Choices("All movements", "Receipt", "Transfer", "Issue", "Cycle count");

    private readonly Label _summary = DocklineUi.Text("", color: DocklineUi.Muted);

    private readonly DataGridView _grid = DocklineUi.Grid(
        "Transaction ledger",
        ("Movement", 21),
        ("Product", 19),
        ("Location balances", 23),
        ("Quantity", 10),
        ("Reference / reason", 16),
        ("Operator", 13));

    public MovementHistoryForm(HistoryShowHistoryService service)
    {
        #region Build searchable transaction history

        _service = service;

        DocklineUi.Theme(this, "Movement history", new(990, 650));

        var page = DocklineUi.Page("Movement history", "Review posted changes by product, reference or movement type.");
        var report = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(report, DocklineUi.Text("Transaction ledger", 22, true));

        DocklineUi.AddRow(report, _summary);

        DocklineUi.AddRow(
            report,
            DocklineUi.Columns(
            65,
            DocklineUi.Field("Find movement", _search),
            DocklineUi.Field("Movement type", _kind)),
            SizeType.Absolute,
            68);

        foreach (var column in new[] { 0, 2, 4, 5 })
            _grid.Columns[column].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

        _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;

        DocklineUi.RightAlign(_grid, 3);

        DocklineUi.AddRow(report, _grid, SizeType.Percent, 100);

        DocklineUi.AddRow(page, DocklineUi.Card(report), SizeType.Percent, 100);

        Controls.Add(page);

        _search.TextChanged += (_, _) => Reload();

        _kind.SelectedIndexChanged += (_, _) => Reload();

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload();
        };

        #endregion
    }

    private void Reload()
    {
        _grid.Rows.Clear();

        MovementKind? kind = _kind.SelectedIndex switch
        {
            1 => MovementKind.Receipt,
            2 => MovementKind.Transfer,
            3 => MovementKind.Issue,
            4 => MovementKind.Count,
            _ => null
        };

        try
        {
            var result = _service.ShowHistory(new(_search.Text, kind));

            if (result.Data is not { } history)
            {
                DocklineUi.Status(_summary, result.Error!.Reason, true);

                return;
            }

            foreach (var movement in history.Movements)
            {
                var balances = string.Join(
                    Environment.NewLine,
                    movement.Changes.Select(
                    change =>
                    $"{change.Bin} · {DocklineUi.Number(change.Before)} → {DocklineUi.Number(change.After)}"));
                var note = movement.Kind == MovementKind.Count ? movement.Reason : movement.Reference;
                var day = DocklineUi.Date(movement.Day);

                DocklineUi.Row(
                    _grid,
                    null,
                    $"{DocklineUi.Kind(movement.Kind)} · {movement.Number}{Environment.NewLine}{day}",
                    $"{movement.Product} · {movement.Sku}",
                    balances,
                    DocklineUi.Number(movement.Quantity),
                    note.Length == 0 ? "—" : note,
                    movement.Operator);
            }

            _grid.ClearSelection();

            var count = history.Movements.Count;

            DocklineUi.Status(_summary, count == 1 ? "1 posted movement" : $"{count} posted movements");
        }
        catch (SqliteException error)
        {
            DocklineUi.StorageError(_summary, "ShowHistory", error);
        }
    }
}
