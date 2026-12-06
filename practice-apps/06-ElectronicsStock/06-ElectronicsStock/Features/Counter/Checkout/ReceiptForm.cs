namespace ElectronicsStock.Features.Counter.Checkout;

internal sealed class ReceiptForm : Form
{
    internal ReceiptForm(CheckoutResponse sale)
    {
        TechHubUi.SetTheme(this, "Receipt", new(660, 470));

        MinimumSize = new Size(570, 380);

        var body = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(body, TechHubUi.Text("Sale complete", 22, true));

        TechHubUi.AddRow(body, TechHubUi.Text($"{sale.Receipt.Number} · {TechHubUi.Date(sale.Receipt.Day)}"));

        var grid = TechHubUi.Grid(
            ("Product", 29),
            ("Device identifier", 31),
            ("Qty", 12),
            ("Amount", 14),
            ("Warranty expiry", 18));

        foreach (var line in sale.Lines)
        {
            TechHubUi.GridRow(
                grid,
                null,
                line.Name,
                line.Identifier ?? "—",
                line.Quantity,
                TechHubUi.Money(line.PriceMinor * line.Quantity),
                line.WarrantyExpiry is { } expiry ? TechHubUi.Date(expiry) : "—");
        }

        TechHubUi.AddRow(body, grid, SizeType.Percent, 100);

        TechHubUi.AddRow(
            body,
            TechHubUi.Text(
            $"Paid  {TechHubUi.Money(sale.Receipt.TotalMinor)}    Cash  {TechHubUi.Money(sale.Receipt.CashMinor)}    " +
            $"Change  {TechHubUi.Money(sale.Receipt.ChangeMinor)}",
            12,
            true));

        var done = TechHubUi.Button("Done", primary: true);
        done.DialogResult = DialogResult.OK;

        AcceptButton = done;

        CancelButton = done;

        TechHubUi.AddRow(body, TechHubUi.Actions(done));

        Controls.Add(body);
    }
}
