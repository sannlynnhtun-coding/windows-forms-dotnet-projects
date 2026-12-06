namespace BakeryShop.Features.Inventory.Stock;

public sealed class StockForm : Form
{
    private readonly StockShowStockService _show;

    private readonly StockRecordWasteService _waste;

    private readonly StockRecordIngredientService _ingredient;

    private readonly DataGridView _goodsList = BakeryUi.Grid("Finished goods on hand");

    private readonly DataGridView _ingredientList = BakeryUi.Grid("Ingredients on hand");

    private readonly ComboBox _goods = BakeryUi.Choice();

    private readonly ComboBox _materials = BakeryUi.Choice();

    private readonly ComboBox _movement = BakeryUi.Choice();

    private readonly NumericUpDown _wasteQty = BakeryUi.Quantity();

    private readonly NumericUpDown _materialQty = BakeryUi.Quantity();

    private readonly TextBox _reason = new()
    {
        MaxLength = 80
    };

    private readonly Label _wasteStatus = BakeryUi.Feedback();

    private readonly Label _materialStatus = BakeryUi.Feedback();

    private RecordWasteRequest? _pendingWaste;

    private RecordIngredientRequest? _pendingIngredient;

    public StockForm(StockShowStockService show, StockRecordWasteService waste, StockRecordIngredientService ingredient)
    {
        #region Pair stock balances with waste and ingredient movement forms

        _show = show;

        _waste = waste;

        _ingredient = ingredient;

        var view = BakeryUi.Layout([-41, -59], -50, -50);

        view.Controls.Add(BakeryUi.Card("Finished goods on hand", _goodsList), 0, 0);
        view.Controls.Add(BakeryUi.Card("Ingredients on hand", _ingredientList), 1, 0);

        var wasteFields = BakeryUi.Fields();

        wasteFields.AddField("Finished product", _goods);

        wasteFields.AddField("Units wasted", _wasteQty);

        wasteFields.AddField("Waste reason", _reason);

        wasteFields.Controls.AddRange([BakeryUi.Button("Record waste", (_, _) => RecordWaste(), true), _wasteStatus]);

        view.Controls.Add(BakeryUi.Card("Record waste", wasteFields), 0, 1);

        var materialFields = BakeryUi.Fields();

        materialFields.AddField("Ingredient", _materials);

        _movement.DataSource = new[] { IngredientMovement.Used, IngredientMovement.Received };

        materialFields.AddField("Movement", _movement);

        var quantityLabel = materialFields.AddField("Ingredient quantity", _materialQty);

        materialFields.Controls.AddRange(
            [
            BakeryUi.Button("Record ingredient movement", (_, _) => RecordIngredient(), true), _materialStatus
        ]);

        _materials.SelectedIndexChanged += (_, _) =>
            quantityLabel.Text = _materials.SelectedItem is BakeryIngredient item
                ? $"Ingredient quantity ({item.Unit})"
                : "Ingredient quantity";

        view.Controls.Add(BakeryUi.Card("Record ingredient stock", materialFields), 1, 1);

        Load += (_, _) => RefreshStock();

        BakeryUi.Page(this, "Stock & waste", view, new Size(1170, 920));

        #endregion
    }

    private void RefreshStock()
    {
        #region Keep current selections while displaying refreshed balances

        var result = _show.ShowStock();

        if (this.ShowFailure(result))
            return;

        var view = result.RequireData();
        var goodId = (_goods.SelectedItem as BakeryProduct)?.Id;
        var ingredientId = (_materials.SelectedItem as BakeryIngredient)?.Id;

        _goods.DataSource = view.Products.ToList();

        _materials.DataSource = view.Ingredients.ToList();

        if (view.Products.FirstOrDefault(item => item.Id == goodId) is { } good)
            _goods.SelectedItem = good;

        if (view.Ingredients.FirstOrDefault(item => item.Id == ingredientId) is { } material)
            _materials.SelectedItem = material;

        _goodsList.DataSource = view
            .Products
            .Select(
            item => new GoodsRow(item.Name, item.ShelfLife, $"{item.Stock:N0}"))
            .ToList();

        _ingredientList.DataSource = view
            .Ingredients
            .Select(
            item => new IngredientRow(
            item.Name,
            $"{item.Stock:N0} {item.Unit}"))
            .ToList();

        #endregion
    }

    private void RecordWaste()
    {
        #region Validate and record the selected waste movement

        if (_goods.SelectedItem is not BakeryProduct item)
        {
            _wasteStatus.Text = "Choose a finished product first.";

            return;
        }

        _pendingWaste ??= new(Guid.NewGuid(), item.Id, (long)_wasteQty.Value, _reason.Text);

        Result<StockMovement> result;

        try
        {
            result = _waste.RecordWaste(_pendingWaste);
        }
        catch (Exception ex) when (ex.IsStorageError())
        {
            Trace.TraceWarning("Waste outcome uncertain for {0}: {1}", _pendingWaste.RequestId, ex.GetType().Name);

            _goods.Enabled = _wasteQty.Enabled = _reason.Enabled = false;

            _wasteStatus.Text = "The result is uncertain. Press Record waste again to retry the same entry.";

            return;
        }

        _pendingWaste = null;

        _goods.Enabled = _wasteQty.Enabled = _reason.Enabled = true;

        if (this.ShowFailure(result))
            return;

        RefreshStock();

        _wasteStatus.Text = $"Waste recorded. {result.RequireData().BalanceAfter:N0} on hand.";

        _reason.Clear();

        _wasteQty.Value = 1;

        #endregion
    }

    private void RecordIngredient()
    {
        #region Record ingredient intake or usage in the listed base unit

        if (_materials.SelectedItem is not BakeryIngredient item
            || _movement.SelectedItem is not IngredientMovement kind)
            return;

        _pendingIngredient ??= new(Guid.NewGuid(), item.Id, (long)_materialQty.Value, kind);

        Result<StockMovement> result;

        try
        {
            result = _ingredient.RecordIngredient(_pendingIngredient);
        }
        catch (Exception ex) when (ex.IsStorageError())
        {
            Trace.TraceWarning(
                "Ingredient outcome uncertain for {0}: {1}",
                _pendingIngredient.RequestId,
                ex
                .GetType()
                .Name);

            _materials.Enabled = _movement.Enabled = _materialQty.Enabled = false;

            _materialStatus.Text = "The result is uncertain. Press Record ingredient movement again to retry.";

            return;
        }

        _pendingIngredient = null;

        _materials.Enabled = _movement.Enabled = _materialQty.Enabled = true;

        if (this.ShowFailure(result))
            return;

        RefreshStock();

        var saved = result.RequireData();

        _materialStatus.Text = $"{saved.BalanceAfter:N0} {saved.Unit} on hand.";

        _materialQty.Value = 1;

        #endregion
    }

    private sealed record GoodsRow(string Product, string ShelfLife, string OnHand);

    private sealed record IngredientRow(string Ingredient, string OnHand);
}
