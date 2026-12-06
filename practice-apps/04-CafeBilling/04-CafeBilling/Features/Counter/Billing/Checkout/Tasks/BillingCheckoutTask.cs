namespace CafeBilling.Features.Counter.Billing;

public sealed class BillingCheckoutTask
{
    public Result<CheckoutInput> Validate(CheckoutRequest request, CafeSession session)
    {
        #region Check session, cart and tender before touching storage

        if (!session.CanSell)
            return Result<CheckoutInput>.Failure("SIGN_IN_REQUIRED", "Sign in to record a sale.");

        if (request.RequestId == Guid.Empty || request.Cart is null || request.Cart.Count is < 1 or > 100
            || request.TenderedMinor is < 0 or > 1_000_000_000_000)
            return Result<CheckoutInput>.Failure("INVALID_SALE", "Enter cash and select between 1 and 100 variants.");

        var cart = request.Cart.OrderBy(line => line.VariantId).ToArray();

        if (cart.Any(
            line => line.VariantId <= 0 || line.Quantity is < 1 or > 1000
            || line.PriceMinor is < 1 or > 100_000_000)
            || cart.Select(line => line.VariantId).Distinct().Count() != cart.Length)
            return Result<CheckoutInput>.Failure(
                "INVALID_CART",
                "Use one line per size and quantities from 1 to 1,000.");

        var payload = JsonSerializer.SerializeToUtf8Bytes(
            new
            {
                request.TenderedMinor,
                Cart = cart
            });
        var hash = Convert.ToHexString(SHA256.HashData(payload));

        return Result<CheckoutInput>.Success(new(request.RequestId.ToString("N"), cart, request.TenderedMinor, hash));

        #endregion
    }

    public Result<CheckoutPlan> Check(
        IDbConnection connection,
        IDbTransaction transaction,
        CheckoutInput input,
        DateTimeOffset now)
    {
        #region Resolve replays before inspecting day or catalog changes

        var sale = connection.QuerySingleOrDefault<StoredSale>(
            "SELECT Id,PayloadHash,TotalMinor,TenderedMinor,PaidUtc FROM CafeSale WHERE Id=@Id",
            new
            {
                input.Id
            },
            transaction);

        if (sale is not null)
        {
            if (sale.PayloadHash != input.PayloadHash)
                return Result<CheckoutPlan>.Failure(
                    "REPLAY_CHANGED",
                    "This receipt request was already used with different details.");

            var lines = connection
                .Query<ReceiptLine>(
                "SELECT VariantId,Product,Size,PriceMinor,Quantity FROM CafeSaleLine WHERE SaleId=@Id ORDER BY VariantId",
                new
                {
                    input.Id
                },
                transaction)
                .ToList();
            var receipt = new CashReceipt(sale.Id, sale.TotalMinor, sale.TenderedMinor, sale.PaidUtc, lines);

            return Result<CheckoutPlan>.Success(new(receipt, true));
        }

        #endregion

        #region Revalidate the open day and displayed prices

        var day = CafeBusinessDay.From(now);

        if (connection.ExecuteScalar<long>("SELECT COUNT(*) FROM CafeDayClose WHERE Day=@Day", day, transaction) != 0)
            return Result<CheckoutPlan>.Failure("DAY_CLOSED", "Today is closed. New sales are locked.");

        var selectedIds = input.Cart.Select(line => line.VariantId).ToArray();
        var catalog = connection
            .Query<CafeVariant>(
            "SELECT * FROM CafeVariant WHERE Id IN @selectedIds",
            new
            {
                selectedIds
            },
            transaction)
            .ToDictionary(
                item => item.Id);
        var snapshots = new List<ReceiptLine>();

        foreach (var line in input.Cart)
        {
            if (!catalog.TryGetValue(line.VariantId, out var item) || item.Available != 1
                || item.PriceMinor != line.PriceMinor)
                return Result<CheckoutPlan>.Failure(
                    "CART_CHANGED",
                    "An item changed price or availability. Review the refreshed cart.");

            snapshots.Add(new(item.Id, item.Product, item.Size, item.PriceMinor, line.Quantity));
        }

        var total = snapshots.Sum(line => checked(line.PriceMinor * line.Quantity));

        if (input.TenderedMinor < total)
            return Result<CheckoutPlan>.Failure("INSUFFICIENT_CASH", "Cash received is below the sale total.");

        return Result<CheckoutPlan>.Success(
            new(
            new(
                input.Id,
                total,
                input.TenderedMinor,
                now.UtcDateTime.ToString("O", CultureInfo.InvariantCulture),
                snapshots),
            false));

        #endregion
    }

    public Result<CashReceipt> Save(
        IDbConnection connection,
        IDbTransaction transaction,
        CheckoutInput input,
        CheckoutPlan plan)
    {
        #region Save the sale and its immutable lines

        var receipt = plan.Receipt;

        if (plan.IsReplay)
            return Result<CashReceipt>.Success(receipt);

        connection.Execute(
            """
            INSERT INTO CafeSale(Id,PayloadHash,TotalMinor,TenderedMinor,PaidUtc)
            VALUES(@Id,@PayloadHash,@TotalMinor,@TenderedMinor,@PaidUtc)
            """,
            new
            {
                receipt.Id,
                input.PayloadHash,
                receipt.TotalMinor,
                receipt.TenderedMinor,
                receipt.PaidUtc
            },
            transaction);

        connection.Execute(
            """
            INSERT INTO CafeSaleLine(SaleId,VariantId,Product,Size,PriceMinor,Quantity)
            VALUES(@SaleId,@VariantId,@Product,@Size,@PriceMinor,@Quantity)
            """,
            receipt.Lines.Select(
                line => new
                {
                    SaleId = receipt.Id,
                    line.VariantId,
                    line.Product,
                    line.Size,
                    line.PriceMinor,
                    line.Quantity
                }),
            transaction);

        return Result<CashReceipt>.Success(receipt);

        #endregion
    }

    private sealed record StoredSale(string Id, string PayloadHash, long TotalMinor, long TenderedMinor, string PaidUtc);
}

public sealed record CheckoutInput(string Id, IReadOnlyList<CartSelection> Cart, long TenderedMinor, string PayloadHash);

public sealed record CheckoutPlan(CashReceipt Receipt, bool IsReplay);
