namespace BusinessPracticeSystem.Features.Business.HardwareBilling;

public sealed partial class HardwareBillingForm
{
    #region Checkout controls

    private ComboBox products = new();

    private NumericUpDown quantity = new();

    private Button add = new();

    private Button remove = new();

    private Button catalog = new();

    private Button setup = new();

    private Button refresh = new();

    private DataGridView cartGrid = new();

    private ComboBox receiptHistory = new();

    private TextBox receiptText = new();

    private NumericUpDown tender = new();

    private NumericUpDown tax = new();

    private DateTimePicker businessDate = new();

    private Button pay = new();

    private Button cancel = new();

    private Label workspace = new();

    private Label status = new();

    private Label cartSummary = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange the checkout and saved-receipt workflow

        Text = "10 - Hardware Store Billing App";

        ClientSize = new Size(1180, 760);

        MinimumSize = new Size(1040, 640);

        Font = new Font("Segoe UI", 10);

        StartPosition = FormStartPosition.CenterScreen;

        AutoScaleMode = AutoScaleMode.Font;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 5
        };

        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));

        layout.Controls.Add(
            new Label
        {
            Text = "Hardware billing - measured and whole units",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            AutoSize = true
        });

        workspace.AutoSize = true;

        layout.Controls.Add(workspace);

        var entry = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true
        };

        entry.Controls.Add(
            new Label
        {
            Text = "Product",
            AutoSize = true,
            Margin = new Padding(0, 7, 10, 0)
        });

        products.Name = "productPicker";
        products.DropDownStyle = ComboBoxStyle.DropDownList;
        products.Width = 260;

        quantity.Name = "itemQuantity";
        quantity.Minimum = 0.001m;
        quantity.Maximum = 1000000;
        quantity.DecimalPlaces = 3;
        quantity.Value = 1;
        quantity.Width = 90;

        add.Text = "Add item";

        catalog.Text = "Catalog";

        setup.Text = "Sample setup";

        refresh.Text = "Refresh";

        foreach (var button in new[] { add, catalog, setup, refresh })
            button.AutoSize = true;

        entry.Controls.AddRange(
            new Control[] { products, new Label
        {
            Text = "Quantity",
            AutoSize = true,
            Margin = new Padding(
            8,
            7,
            8,
            0)
        }, quantity, add, catalog, setup, refresh });

        layout.Controls.Add(entry);

        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };

        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

        var cartBox = new GroupBox
        {
            Text = "Current sale",
            Dock = DockStyle.Fill,
            Padding = new Padding(10)
        };

        cartGrid.Name = "cartLines";
        cartGrid.Dock = DockStyle.Fill;
        cartGrid.ReadOnly = true;
        cartGrid.AllowUserToAddRows = false;
        cartGrid.AllowUserToDeleteRows = false;
        cartGrid.MultiSelect = false;
        cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cartGrid.AutoGenerateColumns = false;

        foreach (var field in new[] { "Sku", "Name", "Quantity", "Unit", "UnitPrice" })
            cartGrid.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                DataPropertyName = field,
                HeaderText = field == "UnitPrice" ? "Unit price" : field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        var cartFooter = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            Padding = new Padding(0, 8, 0, 0)
        };

        remove.Text = "Remove selected";
        remove.AutoSize = true;

        cartSummary.Text = "Add items to begin";
        cartSummary.AutoSize = true;

        cartFooter.Controls.AddRange(new Control[] { remove, cartSummary });

        cartBox.Controls.Add(cartGrid);
        cartBox.Controls.Add(cartFooter);

        body.Controls.Add(cartBox, 0, 0);

        var receiptBox = new GroupBox
        {
            Text = "Saved receipts — retained after restart",
            Dock = DockStyle.Fill,
            Padding = new Padding(
            10)
        };

        receiptHistory.Name = "savedReceipts";
        receiptHistory.Dock = DockStyle.Top;
        receiptHistory.DropDownStyle = ComboBoxStyle.DropDownList;

        receiptText.Name = "receiptDetails";
        receiptText.Multiline = true;
        receiptText.ReadOnly = true;
        receiptText.Dock = DockStyle.Fill;
        receiptText.ScrollBars = ScrollBars.Both;
        receiptText.WordWrap = false;
        receiptText.Font = new Font("Consolas", 10);
        receiptText.BackColor = Color.White;

        var receiptLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        receiptLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        receiptLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        receiptLayout.Controls.Add(receiptHistory);
        receiptLayout.Controls.Add(receiptText);

        receiptBox.Controls.Add(receiptLayout);

        body.Controls.Add(receiptBox, 1, 0);

        layout.Controls.Add(body);

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 128));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var payment = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 12, 0, 0),
            WrapContents = true,
            AutoScroll = false
        };

        businessDate.Name = "businessDate";
        businessDate.Format = DateTimePickerFormat.Short;
        businessDate.Width = 125;

        tax.Name = "taxPercent";
        tax.Maximum = 100;
        tax.DecimalPlaces = 2;
        tax.Width = 70;

        tender.Name = "cashTender";
        tender.Maximum = 1000000000000;
        tender.DecimalPlaces = 2;
        tender.Value = 10;
        tender.Width = 125;

        pay.Name = "recordPayment";
        pay.Text = "Record payment";
        pay.AutoSize = true;
        pay.BackColor = Color.FromArgb(224, 239, 231);

        cancel.Text = "Cancel pending work";
        cancel.AutoSize = true;
        cancel.Enabled = false;

        payment.Controls.AddRange(
            new Control[]
        {
            new Label
            {
                Text = "Business date",
                AutoSize = true,
                Margin = new Padding(0, 6, 8, 0)
            }, businessDate,
            new Label
            {
                Text = "Tax %",
                AutoSize = true,
                Margin = new Padding(8, 6, 8, 0)
            }, tax,
            new Label
            {
                Text = "Cash tender",
                AutoSize = true,
                Margin = new Padding(8, 6, 8, 0)
            }, tender, pay, cancel
        });

        status.Name = "checkoutStatus";
        status.Dock = DockStyle.Fill;
        status.AutoEllipsis = true;

        footer.Controls.Add(payment);
        footer.Controls.Add(status);

        layout.Controls.Add(footer);

        Controls.Add(layout);

        #endregion
    }
}
