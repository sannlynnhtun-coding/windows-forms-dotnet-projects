using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;
using BusinessPracticeSystem.Shared.Stock;
using Microsoft.Extensions.DependencyInjection;
using Shared;

namespace BusinessPracticeSystem.Features.Business.BookstoreSales;

public sealed partial class BookstoreSalesForm : Form
{
    #region Presentation state and immutable pending confirmation

    private readonly IServiceProvider services;

    private readonly PracticeDatabase database;

    private readonly PendingConfirmation<BookstoreConfirmationState> confirmation;

    private readonly CancellationTokenSource lifetime = new();

    private CancellationTokenSource? submission;

    private BookstoreConfirmationState? pending;

    private bool blocked = true;

    private bool busy;

    private string? selectedId;

    private long selectedRevision;

    private IReadOnlyList<BookstoreBook> books = Array.Empty<BookstoreBook>();

    private readonly List<CartRow> cart = new();

    #endregion

    public BookstoreSalesForm(IServiceProvider services)
    {
        #region Bind all steps to the owning action services

        this.services = services;

        database = services.GetRequiredService<PracticeDatabase>();

        confirmation = new(database, "title-12");

        InitializeComponent();

        workspace.Text = "Workspace: " + database.Context.Workspace + " | Bookstore | USD | Synthetic cash/tender practice";

        saleDate.Value = database.Context.BusinessDate.ToDateTime(TimeOnly.MinValue);

        historyDate.Value = saleDate.Value;

        Shown += async (_, _) => await StartBookstore();

        searchButton.Click += async (_, _) => await RefreshBooks();

        newBook.Click += (_, _) => EditBook(null);

        bookGrid.SelectionChanged += (_, _) =>
        {
            if (!busy && pending is null && bookGrid.CurrentRow?.DataBoundItem is BookstoreBook book)
                EditBook(book);
        };

        saveBook.Click += async (_, _) => await CaptureRequest(
            new(
            Save: new(
            database.Context.Scope(12),
            Guid
            .NewGuid()
            .ToString(),
            selectedId,
            selectedRevision,
            sku.Text,
            title.Text,
            author.Text,
            isbn.Text,
            publisher.Text,
            price.Value,
            active.Checked)));

        receiveBook.Click += async (_, _) =>
        {
            if (selectedId is null)
            {
                status.Text = "Select a saved book before receiving copies.";

                return;
            }

            await CaptureRequest(
                new(
                Receive: new(
                database.Context.Scope(12),
                Guid.NewGuid().ToString(),
                selectedId,
                receiveQuantity.Value)));
        };

        addBook.Click += (_, _) => AddBook();

        removeBook.Click += (_, _) =>
        {
            if (cartGrid.CurrentRow?.DataBoundItem is CartRow row)
                cart.Remove(row);

            RefreshCart();
        };

        recordSale.Click += async (_, _) => await CaptureRequest(
            new(
            Sale: new(
            database.Context.Scope(12),
            Guid
            .NewGuid()
            .ToString(),
            cart
            .Select(
            row => new BookstoreSaleLine(
            row.Book.ProductId,
            row.Book.Revision,
            row.Quantity))
            .ToArray(),
            tax.Value,
            tender.Value,
            DateOnly.FromDateTime(
            saleDate.Value))));

        loadHistory.Click += async (_, _) => await RefreshHistory();

        receipts.SelectedIndexChanged += (_, _) =>
        {
            if (receipts.SelectedItem is ReceiptRow row)
                receiptText.Text = row.Receipt.ReceiptText("BOOKSTORE RECEIPT");
        };

        retry.Click += async (_, _) => await ConfirmPending();

        cancel.Click += (_, _) => submission?.Cancel();

        FormClosed += (_, _) =>
        {
            lifetime.Cancel();

            submission?.Cancel();
        };

        SetControls();

        #endregion
    }

    private async Task StartBookstore()
    {
        #region Recover retained intent without automatically posting it

        var retained = await Task.Run(() => confirmation.Load(value => value.Matches(database.Context.Scope(12))));

        if (IsDisposed)
            return;

        blocked = retained.IsError;

        pending = retained.IsSuccess ? retained.Data : null;

        await RefreshBooks();

        await RefreshHistory();

        if (blocked)
            status.Text = retained.Message;
        else if (pending is not null)
            status.Text = pending.Description + ". Retry confirmation before entering new changes.";

        SetControls();

        #endregion
    }

    private async Task RefreshBooks()
    {
        #region Read searchable metadata without blocking the UI thread

        var request = new ShowBookstoreSalesRequest(database.Context.Scope(12), search.Text);
        var token = lifetime.Token;
        var result = await Task.Run(
            () => services
            .GetRequiredService<BookstoreSalesShowBookstoreSalesService>()
            .ShowBookstoreSales(
            request,
            token));

        if (IsDisposed)
            return;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            books = result.Data.Books;

            bookGrid.DataSource = books.ToList();

            bookPicker.DataSource = books.Where(book => book.Active).ToList();
            bookPicker.DisplayMember = nameof(BookstoreBook.Title);
        }

        #endregion
    }

    private void EditBook(BookstoreBook? book)
    {
        #region Bind a selected saved revision or a new-book editor

        selectedId = book?.ProductId;

        selectedRevision = book?.Revision ?? 0;

        sku.Text = book?.Sku ?? "";

        title.Text = book?.Title ?? "";

        author.Text = book?.Author ?? "";

        isbn.Text = book?.Isbn ?? "";

        publisher.Text = book?.Publisher ?? "";

        price.Value = book?.Price ?? 0;

        active.Checked = book?.Active ?? true;

        balance.Text = book is null ? "New book - save before receiving copies" : $"Saved copies: {book.Copies:0} | {book.Sku}";

        #endregion
    }

    private void AddBook()
    {
        #region Capture the selected book price revision in the cart

        if (bookPicker.SelectedItem is not BookstoreBook book)
            return;

        var index = cart.FindIndex(row => row.Book.ProductId == book.ProductId && row.Book.Revision == book.Revision);

        if (index < 0)
            cart.Add(new(book, saleQuantity.Value));
        else
            cart[index] = cart[index] with
            {
                Quantity = cart[index].Quantity + saleQuantity.Value
            };

        RefreshCart();

        #endregion
    }

    private void RefreshCart()
    {
        #region Display captured cart inputs without changing stored stock

        cartGrid.DataSource = cart.ToList();

        cartSummary.Text = $"{cart.Count} book line(s). Prices are confirmed when payment is recorded.";

        #endregion
    }

    private async Task CaptureRequest(BookstoreConfirmationState request)
    {
        #region Freeze one user intent until its outcome is known

        if (busy || pending is not null || blocked)
            return;

        pending = request;

        await ConfirmPending();

        #endregion
    }

    private async Task ConfirmPending()
    {
        #region Persist the exact request before posting on a worker thread

        if (busy || blocked || pending is null)
            return;

        var captured = pending;

        submission = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);

        var token = submission.Token;

        busy = true;

        SetControls();

        status.Text = "Confirming: " + captured.Description;

        var result = await Task.Run(
            () =>
        {
            var retained = confirmation.Save(captured);

            return retained.IsSuccess ? Submit(captured, token) : Result<BookstoreActionOutcome>.FromError(retained);
        });

        if (IsDisposed)
            return;

        busy = false;

        submission.Dispose();

        submission = null;

        status.Text = result.Message;

        #endregion

        #region Bind results while retaining input on expected failures

        if (!result.IsSystemError)
        {
            pending = null;

            try
            {
                confirmation.Clear();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                blocked = true;

                status.Text += " Retained confirmation could not be cleared. Reopen this workspace to recover its saved outcome.";
            }
        }

        if (result.IsSuccess)
        {
            if (result.Data.Receipt is not null)
            {
                cart.Clear();

                RefreshCart();

                receiptText.Text = result.Data.Receipt.ReceiptText("BOOKSTORE RECEIPT");
            }

            if (captured.Sale is not null)
            {
                filterDate.Checked = true;

                historyDate.Value = captured.Sale.BusinessDate.ToDateTime(TimeOnly.MinValue);
            }

            await RefreshBooks();

            await RefreshHistory();

            if (result.Data.Receipt is not null)
            {
                receiptText.Text = result.Data.Receipt.ReceiptText("BOOKSTORE RECEIPT");

                workflowTabs.SelectedTab = historyPage;
            }

            if (captured.Save is not null || captured.Receive is not null)
                EditBook(books.FirstOrDefault(book => book.ProductId == result.Data.ProductId));

            status.Text = result.Message;
        }
        else if (result.IsInvalidData && captured.Sale is not null
            && MessageBox.Show(
            this,
            result.Message + " Refresh the cart to current book prices for a new attempt?",
            "Confirm changed prices",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes)
        {
            await RefreshBooks();

            for (var index = 0; index < cart.Count; index++)
            {
                var current = books.FirstOrDefault(book => book.ProductId == cart[index].Book.ProductId);

                if (current is not null)
                    cart[index] = cart[index] with
                    {
                        Book = current
                    };
            }

            RefreshCart();
        }

        SetControls();

        #endregion
    }

    private Result<BookstoreActionOutcome> Submit(BookstoreConfirmationState captured, CancellationToken token)
    {
        #region Dispatch explicitly to this workflow's typed actions

        if (captured.Save is not null)
        {
            var result = services.GetRequiredService<BookstoreSalesSaveBookstoreBookService>().SaveBookstoreBook(
                captured.Save,
                token);

            return result.IsSuccess ? Result<BookstoreActionOutcome>.Success(new(result.Data.ProductId), result.Message) : Result<BookstoreActionOutcome>.FromError(
                result);
        }

        if (captured.Receive is not null)
        {
            var result = services.GetRequiredService<BookstoreSalesReceiveBookstoreStockService>().ReceiveBookstoreStock(
                captured.Receive,
                token);

            return result.IsSuccess ? Result<BookstoreActionOutcome>.Success(new(result.Data.ProductId), result.Message) : Result<BookstoreActionOutcome>.FromError(
                result);
        }

        if (captured.Sale is not null)
        {
            var result = services.GetRequiredService<BookstoreSalesCompleteBookstoreSaleService>().CompleteBookstoreSale(
                captured.Sale,
                token);

            return result.IsSuccess ? Result<BookstoreActionOutcome>.Success(
                new("", result.Data.Receipt),
                result.Message) : Result<BookstoreActionOutcome>.FromError(
                result);
        }

        return Result<BookstoreActionOutcome>.InvalidDataError("No retained action is available.");

        #endregion
    }

    private async Task RefreshHistory()
    {
        #region Load persisted receipts for the selected business date

        var request = new GetBookstoreSalesRequest(
            database.Context.Scope(12),
            filterDate.Checked ? DateOnly.FromDateTime(
            historyDate.Value) : null);
        var token = lifetime.Token;
        var result = await Task.Run(
            () => services
            .GetRequiredService<BookstoreSalesGetBookstoreSalesService>()
            .GetBookstoreSales(
            request,
            token));

        if (IsDisposed)
            return;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            receipts.DataSource = result.Data.Receipts.Select(receipt => new ReceiptRow(receipt)).ToList();
            receipts.DisplayMember = nameof(ReceiptRow.Label);

            receiptText.Text = receipts.SelectedItem is ReceiptRow row ? row.Receipt.ReceiptText("BOOKSTORE RECEIPT") : "No saved sales for this filter.";
        }

        #endregion
    }

    private void SetControls()
    {
        #region Prevent edits from replacing an uncertain action

        booksPage.Enabled = !busy && pending is null && !blocked;

        salesPage.Enabled = !busy && pending is null && !blocked;

        historyPage.Enabled = !busy;

        retry.Enabled = !busy && pending is not null && !blocked;

        cancel.Enabled = busy;

        #endregion
    }

    private sealed record CartRow(BookstoreBook Book, decimal Quantity)
    {
        #region Cart presentation columns

        public string Sku => Book.Sku;

        public string Title => Book.Title;

        public string Author => Book.Author;

        public decimal UnitPrice => Book.Price;

        #endregion
    }

    private sealed record ReceiptRow(SaleReceipt Receipt)
    {
        #region Saved receipt selector

        public string Label => $"{Receipt.BusinessDate:yyyy-MM-dd} | USD {Receipt.Total:0.00} | {Receipt.SaleId[..8]}";

        #endregion
    }
}
