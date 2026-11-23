namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed partial class BookstoreSalesForm
{
    #region Controls for metadata, receiving, checkout and history

    private TabControl workflowTabs = new();

    private TabPage booksPage = new("Books and receiving");

    private TabPage salesPage = new("New sale");

    private TabPage historyPage = new("Saved sales");

    private Label workspace = new();

    private Label status = new();

    private Label balance = new();

    private Label cartSummary = new();

    private TextBox search = new();

    private Button searchButton = new();

    private DataGridView bookGrid = new();

    private TextBox sku = new();

    private TextBox title = new();

    private TextBox author = new();

    private TextBox isbn = new();

    private TextBox publisher = new();

    private NumericUpDown price = new();

    private CheckBox active = new();

    private Button newBook = new();

    private Button saveBook = new();

    private NumericUpDown receiveQuantity = new();

    private Button receiveBook = new();

    private ComboBox bookPicker = new();

    private NumericUpDown saleQuantity = new();

    private Button addBook = new();

    private Button removeBook = new();

    private DataGridView cartGrid = new();

    private NumericUpDown tax = new();

    private NumericUpDown tender = new();

    private DateTimePicker saleDate = new();

    private Button recordSale = new();

    private CheckBox filterDate = new();

    private DateTimePicker historyDate = new();

    private Button loadHistory = new();

    private ComboBox receipts = new();

    private TextBox receiptText = new();

    private Button retry = new();

    private Button cancel = new();

    #endregion

    private void InitializeComponent()
    {
        #region Arrange the complete bookstore workflow

        Text = "12 - Bookstore Management System";

        ClientSize = new Size(1220, 850);

        MinimumSize = new Size(1020, 740);

        Font = new Font("Segoe UI", 10);

        StartPosition = FormStartPosition.CenterScreen;

        AutoScaleMode = AutoScaleMode.Font;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 3
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));

        workspace.Dock = DockStyle.Fill;
        workspace.UseMnemonic = false;

        root.Controls.Add(workspace);

        workflowTabs.Dock = DockStyle.Fill;

        workflowTabs.TabPages.AddRange(new[] { booksPage, salesPage, historyPage });

        root.Controls.Add(workflowTabs);

        #endregion

        #region Book metadata and receiving controls

        var bookLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12)
        };

        bookLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
        bookLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));

        var bookList = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        bookList.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        bookList.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var searchBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        search.Name = "bookSearch";
        search.AccessibleName = "Search books";
        search.PlaceholderText = "SKU, title, author or ISBN";
        search.Width = 300;

        searchButton.Text = "Search / refresh";
        searchButton.AutoSize = true;

        searchBar.Controls.AddRange(new Control[] { search, searchButton });

        bookList.Controls.Add(searchBar);

        bookGrid.Name = "bookCatalog";
        bookGrid.Dock = DockStyle.Fill;
        bookGrid.ReadOnly = true;
        bookGrid.AllowUserToAddRows = false;
        bookGrid.AllowUserToDeleteRows = false;
        bookGrid.MultiSelect = false;
        bookGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bookGrid.AutoGenerateColumns = false;

        foreach (var field in new[] { "Sku", "Title", "Author", "Price", "Copies" })
            bookGrid.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                DataPropertyName = field,
                HeaderText = field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        bookList.Controls.Add(bookGrid);

        bookLayout.Controls.Add(bookList, 0, 0);

        var editor = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 0, 0, 0),
            AutoScroll = true,
            ColumnCount = 2,
            RowCount = 11
        };

        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        sku.Name = "bookSku";

        title.Name = "bookTitle";

        author.Name = "bookAuthor";

        isbn.Name = "bookIsbn";

        publisher.Name = "bookPublisher";

        price.Name = "bookPrice";
        price.DecimalPlaces = 4;
        price.Maximum = 1000000000000000m;

        active.Text = "Available for sale";
        active.Checked = true;

        var fields = new (string Label, Control Input)[]
        {
            ("SKU", sku), ("Book title", title), ("Author", author), ("ISBN (optional)", isbn),
            ("Publisher (optional)", publisher), ("Price / copy", price), ("Status", active)
        };

        for (var row = 0; row < fields.Length; row++)
        {
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

            fields[row].Input.Dock = DockStyle.Top;
            fields[row].Input.AccessibleName = fields[row].Label;

            editor.Controls.Add(
                new Label
            {
                Text = fields[row].Label,
                AutoSize = true,
                Margin = new Padding(0, 6, 4, 0)
            },
                0,
                row);
            editor.Controls.Add(fields[row].Input, 1, row);
        }

        var editButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        newBook.Text = "New book";

        saveBook.Text = "Save book";

        newBook.AutoSize = true;

        saveBook.AutoSize = true;

        editButtons.Controls.AddRange(new Control[] { newBook, saveBook });

        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        editor.Controls.Add(editButtons, 0, 7);

        editor.SetColumnSpan(editButtons, 2);

        balance.AutoSize = true;

        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        editor.Controls.Add(balance, 0, 8);

        editor.SetColumnSpan(balance, 2);

        receiveQuantity.Name = "copiesToReceive";
        receiveQuantity.AccessibleName = "Copies to receive";
        receiveQuantity.Minimum = 1;
        receiveQuantity.Maximum = 1000000000;
        receiveQuantity.Value = 1;
        receiveQuantity.Width = 100;

        receiveBook.Text = "Receive copies";
        receiveBook.AutoSize = true;

        var receiving = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        receiving.Controls.AddRange(new Control[] { receiveQuantity, receiveBook });

        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        editor.Controls.Add(receiving, 0, 9);

        editor.SetColumnSpan(receiving, 2);

        bookLayout.Controls.Add(editor, 1, 0);

        booksPage.Controls.Add(bookLayout);

        #endregion

        #region Cart and synthetic payment controls

        var saleLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 4
        };

        saleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        saleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        saleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        saleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));

        var entry = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true
        };

        bookPicker.Name = "saleBook";
        bookPicker.AccessibleName = "Book to sell";
        bookPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        bookPicker.Width = 320;

        saleQuantity.Name = "copiesToSell";
        saleQuantity.AccessibleName = "Copies to sell";
        saleQuantity.Minimum = 1;
        saleQuantity.Maximum = 1000000000;
        saleQuantity.Value = 1;
        saleQuantity.Width = 100;

        addBook.Text = "Add book";

        removeBook.Text = "Remove selected";

        addBook.AutoSize = true;

        removeBook.AutoSize = true;

        entry.Controls.AddRange(new Control[] { bookPicker, saleQuantity, addBook, removeBook });

        saleLayout.Controls.Add(entry);

        cartGrid.Name = "bookCart";
        cartGrid.Dock = DockStyle.Fill;
        cartGrid.ReadOnly = true;
        cartGrid.AllowUserToAddRows = false;
        cartGrid.AllowUserToDeleteRows = false;
        cartGrid.AutoGenerateColumns = false;
        cartGrid.MultiSelect = false;
        cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        foreach (var field in new[] { "Sku", "Title", "Author", "Quantity", "UnitPrice" })
            cartGrid.Columns.Add(
                new DataGridViewTextBoxColumn
            {
                DataPropertyName = field,
                HeaderText = field == "UnitPrice" ? "Price / copy" : field,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

        saleLayout.Controls.Add(cartGrid);

        cartSummary.Dock = DockStyle.Fill;
        cartSummary.Text = "Add saved books to begin.";

        saleLayout.Controls.Add(cartSummary);

        var payment = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true
        };

        saleDate.Name = "bookSaleDate";
        saleDate.Format = DateTimePickerFormat.Short;
        saleDate.Width = 180;

        tax.Name = "bookSaleTax";
        tax.AccessibleName = "Tax percent";
        tax.DecimalPlaces = 2;
        tax.Maximum = 100;
        tax.Width = 80;

        tender.Name = "bookCashTender";
        tender.AccessibleName = "Cash tender";
        tender.DecimalPlaces = 2;
        tender.Maximum = 1000000000000;
        tender.Value = 10;
        tender.Width = 140;

        recordSale.Text = "Record book sale";
        recordSale.AutoSize = true;

        payment.Controls.AddRange(
            new Control[]
        {
            new Label
            {
                Text = "Business date",
                AutoSize = true
            }, saleDate,
            new Label
            {
                Text = "Tax %",
                AutoSize = true
            }, tax,
            new Label
            {
                Text = "Cash tender",
                AutoSize = true
            }, tender, recordSale
        });

        saleLayout.Controls.Add(payment);

        salesPage.Controls.Add(saleLayout);

        #endregion

        #region Immutable receipt history with an explicit date filter

        var historyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 3
        };

        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var filter = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        filterDate.Text = "Only this business date";
        filterDate.AutoSize = true;
        filterDate.Checked = true;

        historyDate.Name = "bookHistoryDate";
        historyDate.Format = DateTimePickerFormat.Short;
        historyDate.Width = 180;

        loadHistory.Text = "Load saved sales";
        loadHistory.AutoSize = true;

        filter.Controls.AddRange(new Control[] { filterDate, historyDate, loadHistory });

        historyLayout.Controls.Add(filter);

        receipts.Name = "bookSavedReceipts";
        receipts.Dock = DockStyle.Fill;
        receipts.DropDownStyle = ComboBoxStyle.DropDownList;

        historyLayout.Controls.Add(receipts);

        receiptText.Name = "bookReceiptDetails";
        receiptText.Dock = DockStyle.Fill;
        receiptText.ReadOnly = true;
        receiptText.Multiline = true;
        receiptText.ScrollBars = ScrollBars.Both;
        receiptText.WordWrap = false;
        receiptText.Font = new Font("Consolas", 11);

        historyLayout.Controls.Add(receiptText);

        historyPage.Controls.Add(historyLayout);

        #endregion

        #region Confirmation retry, cancellation and result messages

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };

        footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var pendingActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        retry.Text = "Retry confirmation";
        retry.AutoSize = true;
        retry.Enabled = false;

        cancel.Text = "Cancel pending work";
        cancel.AutoSize = true;
        cancel.Enabled = false;

        pendingActions.Controls.AddRange(new Control[] { retry, cancel });

        status.Name = "bookstoreStatus";
        status.Dock = DockStyle.Fill;
        status.AutoEllipsis = true;

        footer.Controls.Add(pendingActions);
        footer.Controls.Add(status);

        root.Controls.Add(footer);

        Controls.Add(root);

        #endregion
    }
}
