using RestaurantPos.Features.Service.Orders;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class TableLayoutForm : Form
{
    private readonly OrdersShowOrdersService _read;

    private readonly OrdersOpenOrderService _open;

    private readonly IServiceProvider _services;

    private readonly FlowLayoutPanel _floor = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true
    };

    public TableLayoutForm(OrdersShowOrdersService read, OrdersOpenOrderService open, IServiceProvider services)
    {
        _read = read;

        _open = open;

        _services = services;

        this.ApplyBistroTheme("Tables & orders");

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 70
        };

        actions.Controls.Add("+ Counter order".BistroButton((_, _) => Open(null), true));
        actions.Controls.Add("Refresh floor".BistroButton((_, _) => LoadFloor()));

        Controls.Add(_floor);
        Controls.Add(actions);

        _floor.BringToFront();

        Load += (_, _) => LoadFloor();
    }

    private void LoadFloor()
    {
        var result = _read.ShowOrders();

        if (this.ShowFailure(result) || result.Data is not { } data)
            return;

        _floor.Controls.Clear();

        foreach (var table in data.Tables)
        {
            var active = data.OpenOrders.FirstOrDefault(order => order.TableId == table.Id);
            var text = table.Name + "\n\n" + (active is null ? "Available" : "Open · #" + active.Id);
            var button = text.BistroButton((_, _) => Open(table.Id), active is not null);
            button.Size = new Size(245, 150);
            button.AutoSize = false;

            _floor.Controls.Add(button);
        }

        foreach (var order in data.OpenOrders.Where(order => order.TableId is null))
            _floor.Controls.Add(("Resume counter #" + order.Id).BistroButton((_, _) => ShowOrder(order.Id)));
    }

    private void Open(long? tableId)
    {
        var result = _open.OpenOrder(new(tableId));

        if (this.ShowFailure(result) || result.Data is not { } order)
            return;

        ShowOrder(order.Id);
    }

    private void ShowOrder(long orderId)
    {
        using var form = _services.GetRequiredService<RestaurantPosForm>();
        form.OrderId = orderId;

        form.ShowDialog(this);

        LoadFloor();
    }
}
