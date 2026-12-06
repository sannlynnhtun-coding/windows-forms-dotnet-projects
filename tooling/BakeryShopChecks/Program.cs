internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        #region Use a disposable database and a fixed Rangoon business date

        var directory = Directory.CreateTempSubdirectory("GoldenCrustChecks-");

        try
        {
            var database = new BakeryShopDatabase(Path.Combine(directory.FullName, "bakery.db"));
            var clock = new TestClock
            {
                Now = new(2026, 12, 6, 5, 0, 0, TimeSpan.Zero)
            };
            using var provider = new ServiceCollection()
                .AddFeatures()
                .AddSingleton(database)
                .AddSingleton<TimeProvider>(
                clock)
                .BuildServiceProvider();
            var session = provider.GetRequiredService<BakerySession>();
            var signIn = provider.GetRequiredService<LoginSignInService>();
            var overview = provider.GetRequiredService<HomeShowOverviewService>();

            CheckFailure(signIn.SignIn(new("owner", "incorrect")), "INVALID_CREDENTIALS");

            CheckFailure(overview.ShowOverview(), "SIGN_IN_REQUIRED");

            var owner = signIn.SignIn(new(" OWNER ", "owner123")).RequireData();

            Check(session.IsOwner && session.Name == owner.Name, "Valid sign-in must open the Owner session.");

            Console.WriteLine("PASS Login rejects invalid credentials and Home requires a signed-in session.");

            if (args is ["--ui"])
            {
                ApplicationConfiguration.Initialize();

                Application.Run(provider.GetRequiredService<DashboardForm>());

                return;
            }

            CheckDay(provider, database, clock);

            CheckLegacy(Path.Combine(directory.FullName, "legacy.db"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }

        #endregion
    }

    private static void CheckDay(ServiceProvider provider, BakeryShopDatabase database, TestClock clock)
    {
        #region Record production, exact cash, waste and ingredient usage

        var signIn = provider.GetRequiredService<LoginSignInService>();
        var home = provider.GetRequiredService<HomeShowOverviewService>();
        var production = provider.GetRequiredService<ProductionRecordProductionService>();
        var checkout = provider.GetRequiredService<BillingCheckoutService>();
        var stock = provider.GetRequiredService<StockShowStockService>();
        var menu = provider.GetRequiredService<BillingShowCounterService>();
        var waste = provider.GetRequiredService<StockRecordWasteService>();
        var ingredient = provider.GetRequiredService<StockRecordIngredientService>();
        var catalog = provider.GetRequiredService<ProductsSaveProductService>();
        var reports = provider.GetRequiredService<DailyShowDailyReportService>();
        var drawer = provider.GetRequiredService<DayCloseShowDayCloseService>();
        var close = provider.GetRequiredService<DayCloseCloseDayService>();

        Check(menu.ShowCounter().RequireData().Products.Count == 6, "The demo catalog must seed exactly once.");

        Check(drawer.ShowDayClose().RequireData().ExpectedMinor == 0, "Opening cash must be zero.");

        var bake = new RecordProductionRequest(Guid.NewGuid(), 1, 6);
        var baked = production.RecordProduction(bake).RequireData();

        Check(baked.BalanceAfter == 14, "A bake of six must add to the eight opening loaves.");

        Check(
            production.RecordProduction(bake).RequireData() == baked,
            "An exact production retry must return the original movement.");

        Check(
            production.RecordProduction(bake with { Quantity = 8 }).Error?.Code == "REPLAY_CHANGED",
            "A divergent production retry must fail.");

        CartPick[] picks = [new(1, 550, 2), new(2, 325, 1)];
        var order = new CheckoutRequest(Guid.NewGuid(), picks, 2000);

        CheckFailure(checkout.Checkout(order with { TenderedMinor = 1400 }), "INSUFFICIENT_CASH");

        CheckFailure(checkout.Checkout(order with { Items = [new(1, 540, 2)] }), "CART_CHANGED");

        CheckFailure(checkout.Checkout(order with { Items = [new(1, 550, 20)] }), "CART_CHANGED");

        Check(reports.ShowDailyReport().RequireData().ReceiptCount == 0, "Failed checkouts must create no receipts.");

        var receipt = checkout.Checkout(order).RequireData();

        Check(
            receipt.Sale.TotalMinor == 1425 && receipt.ChangeMinor == 575 && receipt.Lines.Count == 2,
            "Cash must produce one 14.25 receipt and 5.75 change.");

        Check(
            checkout.Checkout(order with { Items = picks.Reverse().ToArray() }).RequireData().Sale.Id == receipt.Sale.Id,
            "Reordering an exact retry must keep the original receipt.");

        CheckFailure(checkout.Checkout(order with { TenderedMinor = 2100 }), "REPLAY_CHANGED");

        var afterSale = stock.ShowStock().RequireData();

        Check(
            afterSale.Products.Single(row => row.Id == 1).Stock == 12
            && afterSale.Products.Single(row => row.Id == 2).Stock == 11,
            "Checkout must deduct the sold goods.");

        CheckFailure(waste.RecordWaste(new(Guid.NewGuid(), 1, 13, "Damaged")), "INSUFFICIENT_STOCK");

        Check(
            waste.RecordWaste(new(Guid.NewGuid(), 1, 1, " Damaged ")).RequireData().BalanceAfter == 11,
            "Waste must reduce the remaining loaves to eleven.");

        var flour = new RecordIngredientRequest(Guid.NewGuid(), 1, 1250, IngredientMovement.Used);
        var used = ingredient.RecordIngredient(flour).RequireData();

        Check(used.BalanceAfter == 6750 && used.Unit == "g", "Flour must fall to 6,750 grams.");

        Check(
            ingredient.RecordIngredient(flour).RequireData() == used,
            "Retry must keep the original ingredient movement.");

        CheckFailure(
            ingredient.RecordIngredient(flour with { RequestId = Guid.NewGuid(), Quantity = 6751 }),
            "INSUFFICIENT_STOCK");

        Check(
            ingredient
            .RecordIngredient(new(Guid.NewGuid(), 3, 500, IngredientMovement.Received))
            .RequireData()
            .BalanceAfter == 4700,
            "Milk intake must be measured in millilitres.");

        Console.WriteLine("PASS Bakery billing, production, stock movements and exact retries.");

        #endregion

        #region Verify rollback, catalog and drawer rules

        CheckRollback(database, checkout, stock);

        var created = catalog.SaveProduct(new(null, "Rye loaf", "Bread", 500, "Best within 2 days", true)).RequireData();

        Check(created.Stock == 0, "A new product must start at zero.");

        CheckFailure(
            catalog.SaveProduct(new(null, "rye loaf", "Bread", 500, "Best within 2 days", true)),
            "DUPLICATE_PRODUCT");

        catalog.SaveProduct(new(1, "Sourdough loaf", "Bread", 600, "Best within 3 days", false)).RequireData();

        CheckFailure(checkout.Checkout(new(Guid.NewGuid(), [new(1, 600, 1)], 600)), "CART_CHANGED");

        Check(
            checkout.Checkout(order).RequireData().Lines[0].PriceMinor == 550,
            "A receipt must retain the saved price.");

        var preview = drawer.ShowDayClose().RequireData();

        Check(preview.ExpectedMinor == 1425, "Only settled sales contribute cash to the drawer.");

        var request = new CloseDayRequest(preview.Day, preview.ExpectedMinor, 1400);

        CheckFailure(close.CloseDay(request with { ExpectedMinor = 1000 }), "SALES_CHANGED");

        signIn.SignIn(new("baker", "bakery123")).RequireData();

        CheckFailure(close.CloseDay(request), "OWNER_REQUIRED");

        CheckFailure(drawer.ShowDayClose(), "OWNER_REQUIRED");

        CheckFailure(catalog.SaveProduct(new(null, "Baker product", "Bread", 500, "Today", true)), "OWNER_REQUIRED");

        signIn.SignIn(new("owner", "owner123")).RequireData();

        var closing = close.CloseDay(request).RequireData();

        Check(
            closing.DifferenceMinor == -25 && drawer.ShowDayClose().RequireData().Existing == closing,
            "Close must persist the -0.25 difference.");

        Check(close.CloseDay(request).RequireData() == closing, "An exact close retry must return the saved record.");

        CheckFailure(close.CloseDay(request with { CountedMinor = 1425 }), "ALREADY_CLOSED");

        CheckFailure(checkout.Checkout(new(Guid.NewGuid(), [new(2, 325, 1)], 325)), "DAY_CLOSED");

        Check(
            checkout.Checkout(order).RequireData().Sale.Id == receipt.Sale.Id,
            "A committed receipt must remain retryable after close.");

        Check(menu.ShowCounter().RequireData().IsClosed, "The counter must show the day as closed.");

        signIn.SignIn(new("baker", "bakery123")).RequireData();

        production.RecordProduction(new(Guid.NewGuid(), 1, 1)).RequireData();

        ingredient.RecordIngredient(new(Guid.NewGuid(), 1, 250, IngredientMovement.Received)).RequireData();

        var report = reports.ShowDailyReport().RequireData();

        Check(
            report.SalesMinor == 1425 && report.ReceiptCount == 1 && report.BakedUnits == 7 && report.WasteUnits == 1
            && report.Activity.Any(row => row.Kind == "Drawer closed"),
            "The ledger must show the full day, including post-close stock movements.");

        var overview = home.ShowOverview().RequireData();

        Check(
            (overview.Day, overview.SalesMinor, overview.ReceiptCount, overview.BakedUnits, overview.WasteUnits)
                == (report.Day, report.SalesMinor, report.ReceiptCount, report.BakedUnits, report.WasteUnits)
            && report.Activity.Count > 5
            && overview.RecentActivity.SequenceEqual(
                report.Activity.Take(5).Select(row => new OverviewActivityRow(row.Kind, row.Detail)))
            && overview.LowStock.SequenceEqual(
                report.LowStock.Select(row => new OverviewStockRow(row.Item, row.OnHand))),
            "Home must preserve the daily totals, recent activity and stock alerts.");

        Console.WriteLine("PASS Home shows the same totals and stock alerts as Reports with five recent entries.");

        Console.WriteLine("PASS Atomic rollback, product snapshots, role restrictions and drawer close.");

        #endregion

        #region Verify local midnight and stock contention

        clock.Now = new(2026, 12, 6, 17, 30, 0, TimeSpan.Zero);

        var next = reports.ShowDailyReport().RequireData();

        Check(
            next.Day == "2026-12-07" && next.ReceiptCount == 0 && !menu.ShowCounter().RequireData().IsClosed,
            "Midnight in Rangoon must open the next day and exclude prior receipts.");

        var raceFirst = new CheckoutRequest(Guid.NewGuid(), [new(2, 325, 8)], 2600);
        var raceSecond = raceFirst with { RequestId = Guid.NewGuid() };
        var status = new[] { raceFirst, raceSecond }.Select(sale => Task.Run(() => TryRace(checkout, sale))).ToArray();

        Task.WaitAll(status);

        Check(
            status.Count(attempt => attempt.Result) == 1
            && stock
            .ShowStock()
            .RequireData()
            .Products
            .Single(
            item => item.Id == 2)
            .Stock == 3
            && reports.ShowDailyReport().RequireData().ReceiptCount == 1,
            "Only one simultaneous purchase can deduct eight of eleven croissants.");

        Console.WriteLine("PASS Rangoon date rollover and concurrent stock protection.");

        #endregion
    }

    private static bool TryRace(BillingCheckoutService checkout, CheckoutRequest sale)
    {
        try
        {
            var result = checkout.Checkout(sale);

            if (result.IsFailure)
                CheckFailure(result, "CART_CHANGED");

            return result.IsSuccess;
        }
        catch (Turso.Data.Sqlite.SqliteException ex)
        when (ex.SqliteErrorCode is 5 or 6
            || ex.Message.Contains("locked", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("WRITE_WRITE_CONFLICT", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
    }

    private static void CheckRollback(
        BakeryShopDatabase database,
        BillingCheckoutService checkout,
        StockShowStockService stock)
    {
        #region Inject a late receipt-line failure and verify both writes roll back

        using (var embedded = TursoDb.CreateEmbeddedConnection(
            TursoDb.BuildConnectionString(
            database.DatabasePath,
            null,
            null,
            "Local fixture",
            pooling: false)))
        {
            embedded.Open();

            EmbeddedCommands.Execute(
                embedded,
                null,
                """
                CREATE TRIGGER BakeryFailLine BEFORE INSERT ON BakerySaleLine
                BEGIN SELECT RAISE(ABORT,'Injected bakery sale failure'); END
                """);
        }

        var failed = new CheckoutRequest(Guid.NewGuid(), [new(2, 325, 1)], 325);
        var aborted = false;

        try
        {
            checkout.Checkout(failed);
        }
        catch (Turso.Data.Sqlite.SqliteException)
        {
            aborted = true;
        }

        Check(aborted, "The injected write failure must be observed.");

        using (var connection = database.Open())
        {
            connection.Execute("DROP TRIGGER BakeryFailLine");

            Check(
                connection.ExecuteScalar<long>(
                "SELECT COUNT(*) FROM BakerySale WHERE Id=@id",
                new
                {
                    id = failed.RequestId.ToString("N")
                }) == 0,
                "The failed receipt must roll back.");
        }

        Check(
            stock.ShowStock().RequireData().Products.Single(item => item.Id == 2).Stock == 11,
            "The stock deduction must roll back with the failed receipt.");

        #endregion
    }

    private static void CheckLegacy(string path)
    {
        #region Open an upgraded workspace without importing sample stock

        using (var existing = TursoDb.OpenConnection(
            TursoDb.BuildConnectionString(
            path,
            null,
            null,
            "Local fixture",
            pooling: false)))
        {
            existing.Execute(
                """
                CREATE TABLE PracticeItem(ItemId TEXT PRIMARY KEY, Name TEXT, UnitPriceMinor INTEGER, Quantity INTEGER);
                INSERT INTO PracticeItem VALUES('legacy','Legacy item',99,3);
                CREATE TABLE PracticeOperation(OperationId TEXT PRIMARY KEY, ItemId TEXT, Quantity INTEGER, TotalMinor INTEGER, CreatedAtUtc TEXT);
                INSERT INTO PracticeOperation VALUES('old','legacy',1,99,'2026-12-06T05:00:00Z');
                CREATE TABLE AppSettings(Key TEXT PRIMARY KEY, Value TEXT);
                INSERT INTO AppSettings VALUES ('OrgName','Existing bakery'),('TaxRate','7.50');
                """);
        }

        var adapter = new BakeryShopDatabase(path);
        var read = new BakeryShowSettingsService(adapter);
        var save = new BakerySaveSettingsService(adapter);

        using (var upgraded = adapter.Open())
        {
            Check(
                upgraded.ExecuteScalar<long>("SELECT Quantity FROM PracticeItem WHERE ItemId='legacy'") == 3
                && upgraded.ExecuteScalar<long>("SELECT COUNT(*) FROM PracticeOperation") == 1,
                "Existing sample records and operations must survive.");

            var products = upgraded.ExecuteScalar<long>("SELECT COUNT(*) FROM BakeryProduct");
            var ingredients = upgraded.ExecuteScalar<long>("SELECT SUM(Stock) FROM BakeryIngredient");
            var sales = upgraded.ExecuteScalar<long>("SELECT COUNT(*) FROM BakerySale");

            Check(
                products == 0 && ingredients == 0 && sales == 0,
                $"An upgraded database must start with no invented stock or sales. Products {products}, ingredients {ingredients}, sales {sales}.");
        }

        Check(read.ShowSettings().RequireData() == "Existing bakery", "The existing store name must load.");

        save.SaveSettings("Updated bakery").RequireData();

        using var reopened = adapter.Open();

        Check(
            read.ShowSettings().RequireData() == "Updated bakery"
            && reopened.ExecuteScalar<string>("SELECT Value FROM AppSettings WHERE Key='TaxRate'") == "7.50",
            "A store-name update must preserve the saved legacy tax value.");

        Console.WriteLine("PASS Legacy data and settings preservation.");

        #endregion
    }

    private static void CheckFailure<T>(Result<T> result, string code)
    {
        Check(
            result.IsFailure && result.Error.Code == code,
            $"Expected {code}, observed {result.Error?.Code ?? "success"}.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now {
            get;
            set;
        }

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
