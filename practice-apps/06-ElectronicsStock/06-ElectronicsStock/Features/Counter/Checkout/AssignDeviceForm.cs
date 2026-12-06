namespace ElectronicsStock.Features.Counter.Checkout;

internal sealed class AssignDeviceForm : Form
{
    private readonly ComboBox _device;

    internal AssignDeviceForm(StockProduct product, IReadOnlyList<string> identifiers)
    {
        TechHubUi.SetTheme(this, "Assign device", new(450, 235));

        FormBorderStyle = FormBorderStyle.FixedDialog;

        MinimizeBox = MaximizeBox = false;

        _device = TechHubUi.Choices(identifiers);

        var body = TechHubUi.Stack(card: true);

        TechHubUi.AddRow(body, TechHubUi.Text("Assign device", 21, true));

        TechHubUi.AddRow(body, TechHubUi.Text($"{product.Name} · {product.Tracking}", color: TechHubUi.Muted));

        TechHubUi.AddField(body, "Available device", _device);

        var assign = TechHubUi.Button("Add device to sale", primary: true);
        var cancel = TechHubUi.Button("Cancel");

        assign.DialogResult = DialogResult.OK;

        cancel.DialogResult = DialogResult.Cancel;

        AcceptButton = assign;

        CancelButton = cancel;

        TechHubUi.AddRow(body, TechHubUi.Actions(cancel, assign));

        Controls.Add(body);
    }

    internal string? Identifier => _device.SelectedItem as string;
}
