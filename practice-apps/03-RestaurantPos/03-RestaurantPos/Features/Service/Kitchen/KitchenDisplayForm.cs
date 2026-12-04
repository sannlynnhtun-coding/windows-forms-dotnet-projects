using RestaurantPos.Features.Service.Kitchen;

namespace RestaurantPos.Features.Business.RestaurantPos;

public sealed class KitchenDisplayForm : Form
{
    private readonly KitchenShowKitchenService _read;

    private readonly KitchenAdvanceKitchenService _advance;

    private readonly DataGridView _grid = new();

    private readonly Label _status = new()
    {
        Dock = DockStyle.Bottom,
        Height = 45
    };

    private List<KitchenTicket> _tickets = new();

    public KitchenDisplayForm(KitchenShowKitchenService read, KitchenAdvanceKitchenService advance)
    {
        _read = read;

        _advance = advance;

        this.ApplyBistroTheme("Kitchen queue");

        _grid.StyleBistroGrid();

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 70
        };

        actions.Controls.Add("Advance selected ticket".BistroButton((_, _) => Advance(), true));
        actions.Controls.Add("Refresh kitchen".BistroButton((_, _) => LoadQueue()));

        Controls.Add(_grid);
        Controls.Add(_status);
        Controls.Add(actions);

        _grid.BringToFront();

        Load += (_, _) => LoadQueue();
    }

    private void LoadQueue()
    {
        var result = _read.ShowKitchen();

        if (this.ShowFailure(result) || result.Data is not { } tickets)
            return;

        _tickets = tickets.ToList();

        _grid.DataSource = _tickets;

        _grid.FormatColumn("Id", hide: true);

        _status.Text = tickets.Count == 0 ? "All caught up. No kitchen tickets waiting." : "Sent → Preparing → Ready → Served. Paid orders remain until served.";
    }

    private void Advance()
    {
        if (_grid.CurrentRow is null)
            return;

        var ticket = _tickets.First(item => item.Id == Convert.ToInt64(_grid.CurrentRow.Cells["Id"].Value));
        var result = _advance.AdvanceKitchen(new(ticket.Id, ticket.Status));

        if (this.ShowFailure(result))
            return;

        LoadQueue();
    }
}
