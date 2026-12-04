using RestaurantPos.Features.Catalog.Menu;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class MenuManagementForm : Form
{
    private readonly MenuShowMenuService _read;

    private readonly MenuSaveMenuService _save;

    private readonly DataGridView _grid = new();

    private readonly TextBox _name = new()
    {
        PlaceholderText = "Item name",
        MaxLength = 100,
        Width = 200
    };

    private readonly TextBox _category = new()
    {
        PlaceholderText = "Category",
        MaxLength = 100,
        Width = 150
    };

    private readonly NumericUpDown _price = new()
    {
        Minimum = .01m,
        Maximum = 1000000,
        DecimalPlaces = 2,
        ThousandsSeparator = true,
        Width = 120
    };

    private readonly CheckBox _available = new()
    {
        Text = "Available",
        Checked = true,
        AutoSize = true
    };

    private long _id;

    private List<MenuRow> _items = new();

    public MenuManagementForm(MenuShowMenuService read, MenuSaveMenuService save, PosSession session)
    {
        _read = read;

        _save = save;

        this.ApplyBistroTheme("Menu management");

        _grid.StyleBistroGrid();

        var editor = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 140,
            AutoScroll = true
        };

        editor.Controls.AddRange([_name, _category, _price, _available]);

        var saveButton = "Save menu item".BistroButton((_, _) => Save(), true);
        saveButton.Enabled = session.IsManager;

        editor.Controls.Add(saveButton);
        editor.Controls.Add(
            "New item".BistroButton(
            (_, _) =>
            {
                _id = 0;

                _name.Clear();

                _category.Clear();

                _price.Value = .01m;

                _available.Checked = true;
            }));

        Controls.Add(_grid);
        Controls.Add(editor);

        _grid.BringToFront();

        _grid.SelectionChanged += (_, _) => SelectItem();

        Load += (_, _) => RefreshMenu();
    }

    private void RefreshMenu()
    {
        var result = _read.ShowMenu();

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        _items = data.ToList();

        _grid.DataSource = _items
            .Select(
            item => new
            {
                item.Id,
                item.Name,
                item.Category,
                Price = item.PriceMinor / 100m,
                Available = item.Available == 1
            })
            .ToList();

        _grid.FormatColumn("Id", hide: true);

        _grid.FormatColumn("Price", "N2");
    }

    private void SelectItem()
    {
        if (_grid.CurrentRow is null)
            return;

        var item = _items.FirstOrDefault(item => item.Id == Convert.ToInt64(_grid.CurrentRow.Cells["Id"].Value));

        if (item is null)
            return;

        _id = item.Id;

        _name.Text = item.Name;

        _category.Text = item.Category;

        _price.Value = item.PriceMinor / 100m;

        _available.Checked = item.Available == 1;
    }

    private void Save()
    {
        var result = _save.SaveMenu(
            new(
            _id,
            _name.Text,
            _category.Text,
            checked((long)(_price.Value * 100)),
            _available.Checked));

        if (this.ShowFailure(result))
            return;

        RefreshMenu();
    }
}
