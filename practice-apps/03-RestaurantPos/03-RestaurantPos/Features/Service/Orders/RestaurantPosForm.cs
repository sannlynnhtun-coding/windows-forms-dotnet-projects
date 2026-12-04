using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class RestaurantPosForm : Form
{
    private readonly OrdersShowOrdersService _workspace;

    private readonly OrdersGetOrderService _read;

    private readonly OrdersAddItemService _add;

    private readonly OrdersSendOrderService _send;

    private readonly OrdersVoidItemService _void;

    private readonly OrdersCancelOrderService _cancel;

    private readonly PosSession _session;

    private readonly IServiceProvider _services;

    private readonly DataGridView _lines = new();

    private readonly FlowLayoutPanel _menu = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true
    };

    private readonly TextBox _search = new()
    {
        PlaceholderText = "Search menu…",
        Width = 200
    };

    private readonly ComboBox _category = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 150
    };

    private readonly NumericUpDown _quantity = new()
    {
        Minimum = 1,
        Maximum = 1000,
        Value = 1,
        Width = 80
    };

    private readonly TextBox _notes = new()
    {
        PlaceholderText = "Kitchen note (optional)",
        MaxLength = 200,
        Width = 240
    };

    private readonly Label _total = new()
    {
        Dock = DockStyle.Bottom,
        Height = 64,
        Font = new Font("Segoe UI", 18f, FontStyle.Bold)
    };

    private readonly Label _status = new()
    {
        Dock = DockStyle.Bottom,
        Height = 40
    };

    private List<MenuRow> _items = new();

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public long OrderId
    {
        get;
        set;
    }

    public RestaurantPosForm(
        OrdersShowOrdersService workspace,
        OrdersGetOrderService read,
        OrdersAddItemService add,
        OrdersSendOrderService send,
        OrdersVoidItemService voidService,
        OrdersCancelOrderService cancel,
        PosSession session,
        IServiceProvider services)
    {
        _workspace = workspace;

        _read = read;

        _add = add;

        _send = send;

        _void = voidService;

        _cancel = cancel;

        _session = session;

        _services = services;

        this.ApplyBistroTheme("Order desk");

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 65,
            AutoScroll = true
        };

        toolbar.Controls.AddRange(
            [_search,_category,new Label
        {
            Text="Qty",
            AutoSize=true
        },_quantity,_notes]);

        var right = new Panel
        {
            Dock = DockStyle.Right,
            Width = 430,
            BackColor = Color.White,
            Padding = new Padding(12)
        };
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 190,
            AutoScroll = true
        };

        actions.Controls.Add("Send new items".BistroButton((_, _) => Send(), true));
        actions.Controls.Add("Cash payment".BistroButton((_, _) => Bill(), true));

        var voidButton = "Void draft item".BistroButton((_, _) => Void());
        voidButton.Enabled = _session.IsManager;

        actions.Controls.Add(voidButton);
        actions.Controls.Add("Cancel empty order".BistroButton((_, _) => CancelOrder()));
        actions.Controls.Add("Refresh order".BistroButton((_, _) => LoadOrder()));

        _lines.StyleBistroGrid();

        right.Controls.Add(_lines);
        right.Controls.Add(_total);
        right.Controls.Add(_status);
        right.Controls.Add(actions);

        _lines.BringToFront();

        Controls.Add(_menu);
        Controls.Add(right);
        Controls.Add(toolbar);

        _menu.BringToFront();

        _search.TextChanged += (_, _) => RenderMenu();

        _category.SelectedIndexChanged += (_, _) => RenderMenu();

        Load += (_, _) =>
        {
            LoadMenu();

            LoadOrder();
        };
    }

    private void LoadMenu()
    {
        var result = _workspace.ShowOrders();

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        _items = data.Menu.ToList();

        _category.Items.Clear();

        _category.Items.Add("All");

        foreach (var category in _items.Select(item => item.Category).Distinct())
            _category.Items.Add(category);

        _category.SelectedIndex = 0;

        RenderMenu();
    }

    private void RenderMenu()
    {
        _menu.Controls.Clear();

        var category = _category.SelectedItem?.ToString() ?? "All";

        foreach (var item in _items.Where(
            item => item.Available == 1 && (category == "All" || item.Category == category)
            && item.Name.Contains(
            _search.Text,
            StringComparison.OrdinalIgnoreCase)))
        {
            var button = (item.Name + "\n" + item.PriceMinor.Money() + "  + Add").BistroButton((_, _) => Add(item.Id));
            button.Size = new Size(220, 150);
            button.AutoSize = false;
            button.Padding = new Padding(4);

            _menu.Controls.Add(button);
        }

        if (_menu.Controls.Count == 0)
            _menu.Controls.Add(
            new Label
            {
                Text = "No available items match your search.",
                AutoSize = true
            });
    }

    private void LoadOrder()
    {
        var result = _read.GetOrder(OrderId);

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        Text = "Bistro POS — Order #" + OrderId + " · " + data.Order.Status;

        _lines.DataSource = data
            .Lines
            .Select(
            line => new
            {
                line.Id,
                Item = line.Name,
                Qty = line.Quantity,
                line.Notes,
                State = line.Status,
                Price = line.PriceMinor / 100m,
                Total = line.PriceMinor * line.Quantity / 100m
            })
            .ToList();

        _lines.FormatColumn("Id", hide: true);

        foreach (var name in new[] { "Price", "Total" })
            _lines.FormatColumn(name, "N2");

        _total.Text = "Total  " + data.TotalMinor.Money();

        _status.Text = data.Lines.Count == 0 ? "Add menu items to begin." : "Draft items must be sent before payment.";
    }

    private void Add(long menuId)
    {
        var result = _add.AddItem(new(OrderId, menuId, (int)_quantity.Value, _notes.Text));

        if (this.ShowFailure(result))
            return;

        _notes.Clear();

        LoadOrder();
    }

    private void Send()
    {
        var result = _send.SendOrder(new(OrderId));

        if (this.ShowFailure(result))
            return;

        LoadOrder();

        _status.Text = result.Data?.Message;
    }

    private void Bill()
    {
        using var form = _services.GetRequiredService<BillingForm>();
        form.OrderId = OrderId;

        if (form.ShowDialog(this) == DialogResult.OK)
            Close();
    }

    private void Void()
    {
        if (_lines.CurrentRow is null)
            return;

        using var dialog = _services.GetRequiredService<VoidReasonForm>();

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        var result = _void.VoidItem(new(Convert.ToInt64(_lines.CurrentRow.Cells["Id"].Value), dialog.Reason));

        if (this.ShowFailure(result))
            return;

        LoadOrder();
    }

    private void CancelOrder()
    {
        if (MessageBox.Show(
            this,
            "Cancel this empty or fully voided order? History is retained.",
            "Cancel order",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        var result = _cancel.CancelOrder(new(OrderId));

        if (this.ShowFailure(result))
            return;

        Close();
    }
}
