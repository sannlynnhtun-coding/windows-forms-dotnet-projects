using BusinessPracticeSystem.Shared;
using BusinessPracticeSystem.Shared.Database;
using BusinessPracticeSystem.Shared.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessPracticeSystem.Features.Business.StationeryStock;

public sealed partial class StationeryStockForm : Form
{
    #region Presentation and durable confirmation state

    private readonly IServiceProvider services;

    private readonly PracticeDatabase database;

    private readonly PendingConfirmation<StationeryConfirmationState> confirmation;

    private readonly CancellationTokenSource lifetime = new();

    private CancellationTokenSource? work;

    private StationeryConfirmationState? pending;

    private StationeryProduct? selected;

    private bool busy;

    private bool blocked = true;

    private bool lowOnly;

    #endregion

    public StationeryStockForm(IServiceProvider services)
    {
        #region Bind the complete inventory workflow to its explicit actions

        this.services = services;

        database = services.GetRequiredService<PracticeDatabase>();

        confirmation = new(database, "title-14");

        InitializeComponent();

        context.Text = "Workspace: " + database.Context.Workspace + " | Stationery inventory | Synthetic practice data";

        Shown += async (_, _) => await StartInventory();

        refresh.Click += async (_, _) => await ReadStock(false);

        lowStock.Click += async (_, _) => await ReadStock(true);

        catalog.Click += async (_, _) =>
        {
            if (busy || pending is not null || blocked)
                return;

            services.GetRequiredService<PracticeNavigation>().ShowCatalog(
                database.Context.Workspace,
                database.Context.Scope(
                14),
                this);

            await ReadStock(lowOnly);
        };

        products.SelectionChanged += (_, _) =>
        {
            if (pending is null && !busy)
                BindSelection();
        };

        saveLevel.Click += async (_, _) =>
        {
            if (selected is not null)
                await CaptureRequest(
                    new(
                    Level: new(
                    database.Context.Scope(14),
                    Guid.NewGuid().ToString(),
                    selected.ProductId,
                    selected.Revision,
                    level.Value)));
        };

        receive.Click += async (_, _) =>
        {
            if (selected is not null)
                await CaptureRequest(
                    new(
                    Receive: new(
                    database.Context.Scope(14),
                    Guid.NewGuid().ToString(),
                    selected.ProductId,
                    quantity.Value,
                    reference.Text)));
        };

        issue.Click += async (_, _) =>
        {
            if (selected is not null)
                await CaptureRequest(
                    new(
                    Issue: new(
                    database.Context.Scope(14),
                    Guid.NewGuid().ToString(),
                    selected.ProductId,
                    quantity.Value,
                    reference.Text)));
        };

        retry.Click += async (_, _) => await ConfirmPending();

        cancel.Click += (_, _) => work?.Cancel();

        FormClosed += (_, _) =>
        {
            lifetime.Cancel();

            work?.Cancel();
        };

        SetControls();

        #endregion
    }

    private async Task StartInventory()
    {
        #region Load retained intent without automatically changing inventory

        var retained = await Task.Run(() => confirmation.Load(value => value.Matches(database.Context.Scope(14))));

        if (IsDisposed)
            return;

        pending = retained.IsSuccess ? retained.Data : null;

        blocked = retained.IsError;

        await ReadStock(false);

        if (blocked)
            status.Text = retained.Message;
        else if (pending is not null)
            status.Text = pending.Description + ". Retry its original confirmation before entering new changes.";

        SetControls();

        #endregion
    }

    private async Task ReadStock(bool onlyLow)
    {
        #region Capture search input and run a cancellable read away from the UI

        if (busy)
            return;

        var searchText = search.Text;

        lowOnly = onlyLow;

        work = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);

        var token = work.Token;

        busy = true;

        SetControls();

        var result = await Task.Run(
            () =>
        {
            if (!onlyLow)
                return services.GetRequiredService<StationeryStockShowStationeryStockService>().ShowStationeryStock(
                    new(
                    database.Context.Scope(
                    14),
                    searchText),
                    token);

            var low = services.GetRequiredService<StationeryStockGetStationeryLowStockService>().GetStationeryLowStock(
                new(
                database.Context.Scope(
                14)),
                token);

            return low.IsSuccess ? Result<ShowStationeryStockResponse>.Success(new(low.Data.Products), low.Message) : Result<ShowStationeryStockResponse>.FromError(
                low);
        });

        if (IsDisposed)
            return;

        busy = false;

        work.Dispose();

        work = null;

        status.Text = result.Message;

        if (result.IsSuccess)
        {
            products.DataSource = result.Data.Products.ToList();

            viewLabel.Text = onlyLow ? $"Low stock: {result.Data.Products.Count} active product(s), available < reorder level. Search applies to All / search." : $"All / search: {result.Data.Products.Count} product(s). A blank reorder level is not configured.";

            if (pending is null)
                BindSelection();
        }

        SetControls();

        #endregion
    }

    private void BindSelection()
    {
        #region Bind the selected catalog revision without writing it

        selected = products.CurrentRow?.DataBoundItem as StationeryProduct;

        selectedLabel.Text = selected is null ? "Choose a product row; use Catalog to add stationery products." : $"{selected.Sku} - {selected.Name} | On hand {selected.OnHand:0.###} {selected.Unit} | Available {selected.Available:0.###}";

        level.Value = selected?.ReorderLevel ?? 0;

        #endregion
    }

    private async Task CaptureRequest(StationeryConfirmationState request)
    {
        #region Freeze one requested mutation until its outcome is known

        if (busy || blocked || pending is not null)
            return;

        pending = request;

        await ConfirmPending();

        #endregion
    }

    private async Task ConfirmPending()
    {
        #region Retain the exact request before attempting the transaction

        if (busy || blocked || pending is null)
            return;

        var captured = pending;

        work = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);

        var token = work.Token;

        busy = true;

        SetControls();

        status.Text = "Confirming: " + captured.Description;

        var result = await Task.Run(
            () =>
        {
            var saved = confirmation.Save(captured);

            return saved.IsSuccess ? Submit(captured, token) : Result<StationeryConfirmationResult>.FromError(saved);
        });

        if (IsDisposed)
            return;

        busy = false;

        work.Dispose();

        work = null;

        status.Text = result.Message;

        #endregion

        #region Present the result and retain entered values on expected errors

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

                status.Text += " Reopen this workspace to recover the retained confirmation before entering new changes.";
            }
        }

        if (result.IsSuccess)
        {
            outcome.Text = result.Data.Details;

            await ReadStock(lowOnly);

            status.Text = result.Message;
        }

        SetControls();

        #endregion
    }

    private Result<StationeryConfirmationResult> Submit(StationeryConfirmationState captured, CancellationToken token)
    {
        #region Dispatch explicitly to the owning stock actions

        if (captured.Level is not null)
        {
            var result = services
                .GetRequiredService<StationeryStockSetStationeryReorderLevelService>()
                .SetStationeryReorderLevel(
                captured.Level,
                token);

            return result.IsSuccess ? Result<StationeryConfirmationResult>.Success(
                new(
                result.Data.ProductId,
                $"Saved reorder level: {result.Data.ReorderLevel:0.###}"),
                result.Message) : Result<StationeryConfirmationResult>.FromError(
                result);
        }

        if (captured.Receive is not null)
        {
            var result = services
                .GetRequiredService<StationeryStockReceiveStationeryStockService>()
                .ReceiveStationeryStock(
                captured.Receive,
                token);

            return result.IsSuccess ? Result<StationeryConfirmationResult>.Success(
                new(
                result.Data.Movement.ProductId,
                $"Received {result.Data.Movement.Quantity:0.###}; on hand {result.Data.Movement.Balance:0.###}. Reference: {result.Data.Movement.Reference}. Confirmation: {result.Data.Movement.OperationId}"),
                result.Message) : Result<StationeryConfirmationResult>.FromError(
                result);
        }

        if (captured.Issue is not null)
        {
            var result = services.GetRequiredService<StationeryStockIssueStationeryStockService>().IssueStationeryStock(
                captured.Issue,
                token);

            return result.IsSuccess ? Result<StationeryConfirmationResult>.Success(
                new(
                result.Data.Movement.ProductId,
                $"Issued {result.Data.Movement.Quantity:0.###}; on hand {result.Data.Movement.Balance:0.###}. Reference: {result.Data.Movement.Reference}. Confirmation: {result.Data.Movement.OperationId}"),
                result.Message) : Result<StationeryConfirmationResult>.FromError(
                result);
        }

        return Result<StationeryConfirmationResult>.InvalidDataError("No retained inventory action is available.");

        #endregion
    }

    private void SetControls()
    {
        #region Keep reads available while preserving an uncertain mutation

        editor.Enabled = !busy && pending is null && !blocked && selected is not null;

        products.Enabled = !busy && pending is null && !blocked;

        catalog.Enabled = !busy && pending is null && !blocked;

        search.Enabled = !busy;

        refresh.Enabled = !busy;

        lowStock.Enabled = !busy;

        retry.Enabled = !busy && pending is not null && !blocked;

        cancel.Enabled = busy;

        #endregion
    }
}
