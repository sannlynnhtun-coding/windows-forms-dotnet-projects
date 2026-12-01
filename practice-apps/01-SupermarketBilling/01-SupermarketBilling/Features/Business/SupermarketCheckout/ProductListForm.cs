using SupermarketBilling.Shared.Database;

namespace SupermarketBilling.Features.Business.SupermarketCheckout;

public sealed class ProductListForm : Form
{
    private readonly SupermarketDatabase _database;
    private readonly SupermarketCheckoutShowSupermarketCheckoutService _showService;
    private readonly DataGridView _grid = new();
    private readonly TextBox _searchBox = new();
    private readonly TextBox _nameBox = new();
    private readonly NumericUpDown _priceInput = new();
    private readonly NumericUpDown _stockInput = new();
    private readonly Button _addButton = new();
    private List<SupermarketProductDto> _products = new();

    public ProductListForm(
        SupermarketDatabase database,
        SupermarketCheckoutShowSupermarketCheckoutService showService)
    {
        _database = database;
        _showService = showService;

        Text = "FreshMart POS — Products & Inventory";
        Width = 880;
        Height = 540;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(12) };
        _searchBox.Dock = DockStyle.Fill;
        _searchBox.PlaceholderText = "Search by product name or SKU...";
        _searchBox.TextChanged += (_, _) => RenderGrid();
        topPanel.Controls.Add(_searchBox);

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(12) };
        _nameBox.PlaceholderText = "New product name...";
        _nameBox.Location = new Point(12, 16);
        _nameBox.Width = 260;

        _priceInput.Minimum = 1;
        _priceInput.Maximum = 1000000;
        _priceInput.Value = 200;
        _priceInput.Location = new Point(284, 16);
        _priceInput.Width = 110;

        _stockInput.Minimum = 1;
        _stockInput.Maximum = 10000;
        _stockInput.Value = 20;
        _stockInput.Location = new Point(406, 16);
        _stockInput.Width = 100;

        _addButton.Text = "Add Product";
        _addButton.Location = new Point(520, 14);
        _addButton.Size = new Size(140, 32);
        _addButton.FlatStyle = FlatStyle.Flat;
        _addButton.FlatAppearance.BorderSize = 0;
        _addButton.BackColor = Color.FromArgb(5, 150, 105);
        _addButton.ForeColor = Color.White;
        _addButton.Click += (_, _) => OnAdd();
        bottomPanel.Controls.AddRange(new Control[] { _nameBox, _priceInput, _stockInput, _addButton });

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.RowHeadersVisible = false;

        Controls.Add(_grid);
        Controls.Add(topPanel);
        Controls.Add(bottomPanel);

        Load += (_, _) => LoadProducts();
    }

    private void LoadProducts()
    {
        var result = _showService.ShowSupermarketCheckout(new ShowSupermarketCheckoutRequest());
        if (result.IsSuccess && result.Data is not null)
        {
            _products = result.Data.Products.ToList();
            RenderGrid();
        }
    }

    private void RenderGrid()
    {
        var q = _searchBox.Text.Trim();
        _grid.DataSource = _products
            .Where(p => q.Length == 0 || p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Sku.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void OnAdd()
    {
        var name = _nameBox.Text.Trim();
        if (name.IsNullOrEmpty())
            return;
        _database.AddRecord(name, (long)_priceInput.Value, (int)_stockInput.Value);
        _nameBox.Clear();
        LoadProducts();
    }
}
