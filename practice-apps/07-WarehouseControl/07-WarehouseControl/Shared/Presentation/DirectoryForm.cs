namespace WarehouseControl.Shared.Presentation;

public abstract class DirectoryForm : Form
{
    private readonly string _item;

    private readonly bool _products;

    private readonly Button _edit = DocklineUi.Button("Edit");

    private readonly Label _status = DocklineUi.Text("");

    private readonly DataGridView _grid;

    protected DirectoryForm(string title, string item, string description, bool products)
    {
        #region Build the maintenance screen and actions

        _item = item;

        _products = products;

        DocklineUi.Theme(this, title, new(990, 650));

        var columns = products
            ? new (string, float)[] { ("SKU", 19), ("Product", 29), ("Low-stock threshold", 22), ("On hand", 14), ("Status", 16) }
            : new (string, float)[] { ("Location", 20), ("Description", 45), ("On hand", 16), ("Status", 19) };

        _grid = DocklineUi.Grid(title, columns);

        DocklineUi.RightAlign(_grid, products ? [2, 3] : [2]);

        var page = DocklineUi.Page(title, description);
        var panel = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(panel, DocklineUi.Text(products ? "Product catalog" : "Location directory", 22, true));

        var add = DocklineUi.Button($"Add {item}", primary: true);

        _edit.Text = $"Edit {item}";

        add.Click += (_, _) => EditRecord(null);

        _edit.Click += (_, _) => EditSelected();

        _grid.SelectionChanged += (_, _) => _edit.Enabled = _grid.CurrentRow?.Tag is DirectoryRow;
        _grid.CellDoubleClick += (_, eventArgs) =>
        {
            if (eventArgs.RowIndex >= 0)
                EditSelected();
        };

        DocklineUi.AddRow(panel, DocklineUi.Actions(add, _edit));

        DocklineUi.AddRow(panel, _grid, SizeType.Percent, 100);

        DocklineUi.AddRow(panel, _status);

        DocklineUi.AddRow(page, DocklineUi.Card(panel), SizeType.Percent, 100);

        Controls.Add(page);

        VisibleChanged += (_, _) =>
        {
            if (Visible)
                Reload();
        };

        #endregion
    }

    protected sealed record DirectoryRow(string Code, string Name, long Threshold, long OnHand, bool Active);

    protected abstract Result<IReadOnlyList<DirectoryRow>> ReadDirectory();

    protected abstract Result<string> SaveRecord(bool isNew, string code, string name, string threshold, bool active);

    private void Reload()
    {
        _grid.Rows.Clear();

        _edit.Enabled = false;

        try
        {
            var result = ReadDirectory();

            if (result.Data is not { } rows)
            {
                DocklineUi.Status(_status, result.Error!.Reason, true);

                return;
            }

            foreach (var item in rows)
            {
                var onHand = DocklineUi.Number(item.OnHand);
                var active = item.Active ? "Active" : "Inactive";

                if (_products)
                    DocklineUi.Row(_grid, item, item.Code, item.Name, DocklineUi.Number(item.Threshold), onHand, active);
                else
                    DocklineUi.Row(_grid, item, item.Code, item.Name, onHand, active);
            }

            DocklineUi.Status(_status, "");
        }
        catch (SqliteException error)
        {
            DocklineUi.StorageError(_status, "Read warehouse directory", error);
        }
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Tag is DirectoryRow row)
            EditRecord(row);
    }

    private void EditRecord(DirectoryRow? record)
    {
        #region Keep validation feedback in the active editor

        var title = $"{(record is null ? "Add" : "Edit")} {_item}";
        using var form = new Form();

        DocklineUi.Theme(form, title, new(510, 385));

        var body = DocklineUi.Stack(card: true);

        DocklineUi.AddRow(body, DocklineUi.Text(title, 26, true));

        var code = new TextBox
        {
            Text = record?.Code ?? "",
            ReadOnly = record is not null,
            MaxLength = 18
        };
        var name = new TextBox
        {
            Text = record?.Name ?? "",
            MaxLength = 60
        };
        var threshold = new TextBox
        {
            Text = (record?.Threshold ?? 0).ToString(CultureInfo.InvariantCulture)
        };
        var active = new CheckBox
        {
            Text = "Active for new movements",
            Checked = record?.Active ?? true,
            AutoSize = true
        };
        var status = DocklineUi.Text("");

        DocklineUi.AddRow(body, DocklineUi.Field(_products ? "SKU" : "Location code", code));

        DocklineUi.AddRow(body, DocklineUi.Field(_products ? "Product name" : "Location description", name));

        if (_products)
            DocklineUi.AddRow(body, DocklineUi.Field("Low-stock threshold", threshold));

        DocklineUi.AddRow(body, active);

        DocklineUi.AddRow(body, status);

        var cancel = DocklineUi.Button("Cancel");
        var save = DocklineUi.Button($"Save {_item}", primary: true);

        cancel.DialogResult = DialogResult.Cancel;

        form.CancelButton = cancel;
        form.AcceptButton = save;

        string? savedCode = null;

        save.Click += (_, _) =>
        {
            try
            {
                var result = SaveRecord(record is null, code.Text, name.Text, threshold.Text, active.Checked);

                if (result.Data is not { } saved)
                {
                    DocklineUi.Status(status, result.Error!.Reason, true);

                    return;
                }

                savedCode = saved;

                form.DialogResult = DialogResult.OK;
            }
            catch (SqliteException error)
            {
                Trace.TraceError("Save warehouse directory record failed. Turso error {0}", error.SqliteErrorCode);

                DocklineUi.Status(status, "The record could not be saved. Try again.", true);
            }
        };

        DocklineUi.AddRow(body, DocklineUi.Actions(cancel, save));

        form.Controls.Add(body);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            Reload();

            DocklineUi.Status(_status, $"Saved {savedCode}.");
        }

        #endregion
    }
}
