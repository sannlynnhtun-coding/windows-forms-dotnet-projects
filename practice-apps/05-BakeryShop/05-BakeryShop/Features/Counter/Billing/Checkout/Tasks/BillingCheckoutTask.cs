namespace BakeryShop.Features.Counter.Billing;

public sealed class BillingCheckoutTask
{
    internal Result<CheckoutInput> Validate(CheckoutRequest request, BakerySession session)
    {
        #region Check cart limits, tender and operator

        if (!session.CanOperate)
            return Result<CheckoutInput>.Failure("SIGN_IN_REQUIRED", "Sign in to take payment.");

        if (request.RequestId == Guid.Empty || request.Items is not { Count: >= 1 and <= 100 }
            || request.Items.Any(
                line => line.ProductId < 1 || line.Quantity is < 1 or > 1000
                || line.PriceMinor is < 1 or > BakeryLimits.MaximumPrice)
            || request.Items.Select(line => line.ProductId).Distinct().Count() != request.Items.Count)
            return Result<CheckoutInput>.Failure("INVALID_CART", "Review the products and quantities in the sale.");

        if (request.TenderedMinor is < 0 or > BakeryLimits.MaximumTender)
            return Result<CheckoutInput>.Failure("INVALID_CASH", "Enter cash within the supported range.");

        var id = request.RequestId.ToString("N");
        var items = request.Items.OrderBy(item => item.ProductId).ToArray();
        var hash = new
        {
            Items = items,
            request.TenderedMinor,
            session.Name
        }.Fingerprint();

        return Result<CheckoutInput>.Success(new(id, items, request.TenderedMinor, session.Name, hash));

        #endregion
    }

    internal BakeryReceipt? FindReceipt(IDbConnection connection, IDbTransaction transaction, string id)
    {
        #region Load the immutable receipt snapshot if already committed

        var sale = connection.QuerySingleOrDefault<SaleHeader>(
            "SELECT * FROM BakerySale WHERE Id=@id",
            new
            {
                id
            },
            transaction);

        if (sale is null)
            return null;

        var lines = connection
            .Query<SaleLine>(
            "SELECT ProductId,Item,PriceMinor,Quantity FROM BakerySaleLine WHERE SaleId=@id ORDER BY ProductId",
            new
            {
                id
            },
            transaction)
            .ToList();

        return new(sale, lines);

        #endregion
    }

    internal Result<CheckoutPlan> Prepare(
        IDbConnection connection,
        IDbTransaction transaction,
        CheckoutInput input,
        DateTimeOffset now)
    {
        #region Revalidate the open drawer and every product within the transaction

        var day = BakeryBusinessDay.From(now);

        if (connection.ExecuteScalar<long>("SELECT COUNT(*) FROM BakeryDayClose WHERE Day=@Day", day, transaction) != 0)
            return Result<CheckoutPlan>.Failure("DAY_CLOSED", "The drawer is closed for this business date.");

        var products = connection
            .Query<BakeryProduct>(
            "SELECT * FROM BakeryProduct WHERE Id IN @Ids",
            new
            {
                Ids = input.Items.Select(line => line.ProductId).ToArray()
            },
            transaction)
            .ToDictionary(
                item => item.Id);
        var lines = new List<PlannedLine>(input.Items.Length);

        foreach (var pick in input.Items)
        {
            if (!products.TryGetValue(pick.ProductId, out var item) || item.Active != 1
                || item.PriceMinor != pick.PriceMinor
                || item.Stock < pick.Quantity)
                return Result<CheckoutPlan>.Failure(
                    "CART_CHANGED",
                    "Prices or stock changed. Review the refreshed sale.");

            lines.Add(new(new(item.Id, item.Name, item.PriceMinor, pick.Quantity), item.Stock));
        }

        var total = lines.Sum(line => line.Line.PriceMinor * line.Line.Quantity);

        if (input.TenderedMinor < total)
            return Result<CheckoutPlan>.Failure("INSUFFICIENT_CASH", "The cash received is less than the sale total.");

        var header = new SaleHeader(
            input.Id,
            input.Hash,
            day.Day,
            total,
            input.TenderedMinor,
            input.Operator,
            BakeryBusinessDay.Timestamp(
            now));

        return Result<CheckoutPlan>.Success(new(header, lines));

        #endregion
    }

    internal Result<BakeryReceipt> Save(IDbConnection connection, IDbTransaction transaction, CheckoutPlan plan)
    {
        #region Write the receipt and deduct all stock in one transaction

        connection.Execute(
            "INSERT INTO BakerySale VALUES(@Id,@RequestHash,@Day,@TotalMinor,@TenderedMinor,@Operator,@PaidUtc)",
            plan.Sale,
            transaction);

        foreach (var row in plan.Lines)
        {
            var line = row.Line;
            var changed = connection.Execute(
                "UPDATE BakeryProduct SET Stock=Stock-@Quantity WHERE Id=@ProductId AND Stock=@StockBefore",
                new
                {
                    line.Quantity,
                    line.ProductId,
                    row.StockBefore
                },
                transaction);

            if (changed != 1)
                return Result<BakeryReceipt>.Failure("CART_CHANGED", "Stock changed. Review the refreshed sale.");

            connection.Execute(
                "INSERT INTO BakerySaleLine VALUES(@SaleId,@ProductId,@Item,@PriceMinor,@Quantity)",
                new
                {
                    SaleId = plan.Sale.Id,
                    line.ProductId,
                    line.Item,
                    line.PriceMinor,
                    line.Quantity
                },
                transaction);
        }

        return Result<BakeryReceipt>.Success(new(plan.Sale, plan.Lines.Select(row => row.Line).ToList()));

        #endregion
    }
}
