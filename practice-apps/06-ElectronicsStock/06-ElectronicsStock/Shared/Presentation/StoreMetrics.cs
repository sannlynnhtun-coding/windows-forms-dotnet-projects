namespace ElectronicsStock.Shared.Presentation;

internal sealed class StoreMetrics : TableLayoutPanel
{
    private readonly Label[] _values = new Label[3];

    internal StoreMetrics()
    {
        Dock = DockStyle.Fill;

        ColumnCount = 3;

        RowCount = 1;

        var labels = new[] { "Net cash sales", "Cash receipts", "Units available" };

        for (var i = 0; i < labels.Length; i++)
        {
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));

            var body = TechHubUi.Stack(card: true);

            TechHubUi.AddRow(body, TechHubUi.Text(labels[i], color: TechHubUi.Muted));

            _values[i] = TechHubUi.Text("—", 19, true);

            TechHubUi.AddRow(body, _values[i]);

            Controls.Add(TechHubUi.Card(body), i, 0);
        }
    }

    internal void Set(StoreSnapshot? snapshot)
    {
        _values[0].Text = snapshot is null ? "—" : TechHubUi.Money(snapshot.Totals.TotalMinor);

        _values[1].Text = snapshot is null ? "—" : snapshot.Totals.Receipts.ToString();

        _values[2].Text = snapshot is null ? "—" : snapshot.Stock.Sum(product => product.Available).ToString();
    }
}
