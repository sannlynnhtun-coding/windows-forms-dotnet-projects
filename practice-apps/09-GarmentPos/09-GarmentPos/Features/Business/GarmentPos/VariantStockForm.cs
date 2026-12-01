using GarmentPos.Shared.Database;

namespace GarmentPos.Features.Business.GarmentPos;

public sealed class VariantStockForm : Form
{
    private readonly GarmentPosDatabase _database;
    private readonly GarmentPosShowGarmentPosService _showService;
    private readonly DataGridView _grid = new();
    private readonly TextBox _nameBox = new();
    private readonly NumericUpDown _priceInput = new();
    private readonly NumericUpDown _qtyInput = new();
    private readonly Button _addButton = new();

    public VariantStockForm(GarmentPosDatabase database, GarmentPosShowGarmentPosService showService)
    {
        _database = database;
        _showService = showService;

        Text = "StyleRack Apparel — Size & Color Variant Stock";
        Width = 860;
        Height = 520;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5f);

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(12) };
        _nameBox.PlaceholderText = "Style + Size/Color (e.g., Denim Jacket M/Blue)...";
        _nameBox.Location = new Point(12, 16);
        _nameBox.Width = 280;

        _priceInput.Minimum = 1;
        _priceInput.Maximum = 1000000;
        _priceInput.Value = 2500;
        _priceInput.Location = new Point(304, 16);
        _priceInput.Width = 110;

        _qtyInput.Minimum = 1;
        _qtyInput.Maximum = 10000;
        _qtyInput.Value = 15;
        _qtyInput.Location = new Point(426, 16);
        _qtyInput.Width = 100;

        _addButton.Text = "Add Variant";
        _addButton.Location = new Point(540, 14);
        _addButton.Size = new Size(160, 32);
        _addButton.FlatStyle = FlatStyle.Flat;
        _addButton.FlatAppearance.BorderSize = 0;
        _addButton.BackColor = Color.FromArgb(5, 150, 105);
        _addButton.ForeColor = Color.White;
        _addButton.Click += (_, _) => OnAdd();
        bottomPanel.Controls.AddRange(new Control[] { _nameBox, _priceInput, _qtyInput, _addButton });

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.RowHeadersVisible = false;

        Controls.Add(_grid);
        Controls.Add(bottomPanel);
        Load += (_, _) => LoadVariants();
    }

    private void LoadVariants()
    {
        var result = _showService.ShowGarmentPos(new ShowGarmentPosRequest());
        if (result.IsSuccess && result.Data is not null)
            _grid.DataSource = result.Data.Items.ToList();
    }

    private void OnAdd()
    {
        var name = _nameBox.Text.Trim();
        if (name.IsNullOrEmpty())
            return;
        _database.AddRecord(name, (long)_priceInput.Value, (int)_qtyInput.Value);
        _nameBox.Clear();
        LoadVariants();
    }
}
