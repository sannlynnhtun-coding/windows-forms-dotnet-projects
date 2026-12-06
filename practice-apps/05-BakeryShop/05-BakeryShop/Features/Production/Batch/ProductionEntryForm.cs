using BakeryShop.Features.Production.Batch;

namespace BakeryShop.Features.Business.BakeryShop;

public sealed class ProductionEntryForm : Form
{
    private readonly ProductionShowProductionService _show;

    private readonly ProductionRecordProductionService _record;

    private readonly ComboBox _product = BakeryUi.Choice();

    private readonly NumericUpDown _units = BakeryUi.Quantity();

    private readonly Label _feedback = BakeryUi.Feedback();

    private readonly DataGridView _history = BakeryUi.Grid("Today's production");

    private RecordProductionRequest? _pending;

    public ProductionEntryForm(ProductionShowProductionService show, ProductionRecordProductionService record)
    {
        #region Arrange the bake form beside today's production history

        _show = show;

        _record = record;

        var view = BakeryUi.Layout([-100], -44, -56);
        var form = BakeryUi.Fields();

        form.AddField("Finished product", _product);

        form.AddField("Units baked", _units);

        form.Controls.AddRange([BakeryUi.Button("Record production", (_, _) => Record(), true), _feedback]);

        view.Controls.Add(BakeryUi.Card("Record a bake", form), 0, 0);
        view.Controls.Add(BakeryUi.Card("Today's production", _history), 1, 0);

        Load += (_, _) => RefreshProduction();

        BakeryUi.Page(this, "Production", view, new Size(1100, 615));

        #endregion
    }

    private void RefreshProduction(long? selected = null)
    {
        #region Refresh the product balance and today's ledger

        var result = _show.ShowProduction();

        if (this.ShowFailure(result))
            return;

        var view = result.RequireData();

        _product.DataSource = view.Products.ToList();

        if (selected.HasValue && view.Products.FirstOrDefault(item => item.Id == selected) is { } item)
            _product.SelectedItem = item;

        _history.DataSource = view.Batches.Select(batch => new BatchRow(batch.Item, batch.Delta, batch.Operator)).ToList();

        #endregion
    }

    private void Record()
    {
        #region Write one bake, retaining the exact request if storage is interrupted

        if (_product.SelectedItem is not BakeryProduct item)
        {
            _feedback.Text = "Choose a finished product first.";

            return;
        }

        _pending ??= new(Guid.NewGuid(), item.Id, (long)_units.Value);

        Result<StockMovement> result;

        try
        {
            result = _record.RecordProduction(_pending);
        }
        catch (Exception ex) when (ex.IsStorageError())
        {
            Trace.TraceWarning("Production outcome uncertain for {0}: {1}", _pending.RequestId, ex.GetType().Name);

            _product.Enabled = false;

            _units.Enabled = false;

            _feedback.Text = "The result is uncertain. Press Record production again to retry the same bake.";

            return;
        }

        _pending = null;

        _product.Enabled = true;

        _units.Enabled = true;

        if (this.ShowFailure(result))
            return;

        var movement = result.RequireData();

        RefreshProduction(item.Id);

        _feedback.Text = $"Recorded {movement.Delta:N0}. {movement.BalanceAfter:N0} on hand.";

        _units.Value = 1;

        #endregion
    }

    private sealed record BatchRow(string Product, long Units, string Baker);
}
