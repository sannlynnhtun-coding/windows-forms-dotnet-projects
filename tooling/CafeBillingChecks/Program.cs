internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        #region Isolate the fixture from the real user database

        var folder = Directory.CreateTempSubdirectory("RoastHouseChecks-");

        try
        {
            var database = new CafeBillingDatabase(Path.Combine(folder.FullName, "checks.db"));
            var clock = new CafeClock
            {
                Now = new DateTimeOffset(2026, 12, 6, 5, 0, 0, TimeSpan.Zero)
            };
            var services = new ServiceCollection();

            services.AddFeatures();

            services.AddSingleton(database);

            services.AddSingleton<TimeProvider>(clock);

            using var provider = services.BuildServiceProvider();

            if (args is ["--ui"])
            {
                ApplicationConfiguration.Initialize();

                provider.GetRequiredService<CafeSession>().SignIn("Owner", "Demo owner");

                Application.Run(provider.GetRequiredService<DashboardForm>());
            }
            else
            {
                Run(provider, database, clock);
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }

        #endregion
    }

    private static void Run(ServiceProvider provider, CafeBillingDatabase database, CafeClock clock)
    {
        #region Prepare legacy rows and open an independent café fixture

        using (var connection = database.OpenCafe())
        {
            connection.Execute(
                """
                CREATE TABLE PracticeItem(ItemId TEXT PRIMARY KEY, Name TEXT, UnitPriceMinor INTEGER, Quantity INTEGER);
                INSERT INTO PracticeItem VALUES('legacy','Legacy item',99,3);
                CREATE TABLE PracticeOperation(OperationId TEXT PRIMARY KEY, ItemId TEXT, Quantity INTEGER, TotalMinor INTEGER, CreatedAtUtc TEXT);
                INSERT INTO PracticeOperation VALUES('old','legacy',1,99,'2026-12-06T05:00:00Z');
                CREATE TABLE AppSettings(Key TEXT PRIMARY KEY,Value TEXT);
                INSERT INTO AppSettings VALUES('OrgName','Existing café'),('TaxRate','12.50');
                """);
        }

        var session = provider.GetRequiredService<CafeSession>();

        session.SignIn("Barista", "Demo barista");

        var checkout = provider.GetRequiredService<BillingCheckoutService>();
        var report = provider.GetRequiredService<SalesShowDailySalesService>();
        var catalog = provider.GetRequiredService<ProductsSaveVariantService>();
        var preview = provider.GetRequiredService<DayCloseShowDayCloseService>();
        var close = provider.GetRequiredService<DayCloseCloseDayService>();
        var billingMenu = provider.GetRequiredService<BillingShowBillingService>();
        var menu = billingMenu.ShowBilling().RequireData().Variants;

        Check(menu.Count == 14, "The sample catalog must seed once.");

        #endregion

        #region Verify validation, cash and stable cart identity

        CartSelection[] cart = [new(2, 2, 450), new(13, 1, 250)];
        var request = new CheckoutRequest(Guid.NewGuid(), cart, 1500);

        Check(
            checkout.Checkout(request with { TenderedMinor = 1000 }).Error?.Code == "INSUFFICIENT_CASH",
            "Cash shortfall must fail.");

        Check(
            checkout.Checkout(request with { Cart = [new(2, 0, 450)] }).Error?.Code == "INVALID_CART",
            "Invalid quantities must fail.");

        Check(
            checkout.Checkout(request with { Cart = [new(2, 2, 400)] }).Error?.Code == "CART_CHANGED",
            "Stale price must fail.");

        Check(report.ShowDailySales().RequireData().Receipts.Count == 0, "Failed checkout must leave zero sales.");

        var sale = checkout.Checkout(request).RequireData();

        Check(
            sale.TotalMinor == 1150 && sale.ChangeMinor == 350 && sale.Lines.Count == 2,
            "Sized-cart arithmetic must be exact.");

        Check(
            checkout.Checkout(request with { Cart = cart.Reverse().ToArray() }).RequireData().Id == sale.Id,
            "Exact retry must return the original receipt.");

        Check(
            checkout.Checkout(request with { TenderedMinor = 1600 }).Error?.Code == "REPLAY_CHANGED",
            "Divergent retry must be rejected.");

        #endregion

        #region Prove rollback on a failing sale-line write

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
                CREATE TRIGGER CafeFailLine BEFORE INSERT ON CafeSaleLine
                BEGIN SELECT RAISE(ABORT,'Injected line failure'); END
                """);
        }

        var failedId = Guid.NewGuid();
        var blocked = false;

        try
        {
            checkout.Checkout(new(failedId, [new(13, 1, 250)], 250));
        }
        catch (Turso.Data.Sqlite.SqliteException)
        {
            blocked = true;
        }

        Check(blocked, "The injected write error must surface.");

        using (var connection = database.OpenCafe())
        {
            connection.Execute("DROP TRIGGER CafeFailLine");

            var exists = connection.ExecuteScalar<long>(
                "SELECT COUNT(*) FROM CafeSale WHERE Id=@id",
                new
            {
                id = failedId.ToString(
                "N")
            });

            Check(exists == 0, "The sale header must roll back when a line write fails.");
        }

        #endregion

        #region Verify roles, reporting boundaries and close integrity

        Check(catalog.SaveVariant(new(2, 500, false)).Error?.Code == "OWNER_REQUIRED", "Baristas cannot edit catalog.");

        Check(
            close.CloseDay(new("2026-12-06", 1150, 1100)).Error?.Code == "OWNER_REQUIRED",
            "Baristas cannot close the drawer.");

        session.SignIn("Owner", "Demo owner");

        catalog.SaveVariant(new(2, 500, false)).RequireData();

        Check(
            checkout.Checkout(new(Guid.NewGuid(), [new(2, 1, 500)], 600)).Error?.Code == "CART_CHANGED",
            "Paused size must not sell.");

        Check(
            checkout.Checkout(request).RequireData().Lines[0].PriceMinor == 450,
            "Price snapshots must survive catalog edits.");

        clock.Now = new(2026, 12, 5, 17, 29, 59, TimeSpan.Zero);

        checkout.Checkout(new(Guid.NewGuid(), [new(13, 1, 250)], 250)).RequireData();

        clock.Now = new(2026, 12, 5, 17, 30, 0, TimeSpan.Zero);

        var day = report.ShowDailySales().RequireData();

        Check(
            day.TotalMinor == 1150 && day.Receipts.Count == 1 && day.Popular[0].Product == "Latte"
            && day.Popular[0].Units == 2,
            "Only the current Rangoon day must contribute to rankings and cash.");

        Check(preview.ShowDayClose().RequireData().ExpectedMinor == 1150, "Expected cash equals settled sales.");

        Check(
            close.CloseDay(new(day.Day, 900, 1100)).Error?.Code == "SALES_CHANGED",
            "A stale close preview must fail.");

        var drawer = close.CloseDay(new(day.Day, 1150, 1100)).RequireData();

        Check(drawer.DifferenceMinor == -50, "Close stores counted minus expected.");

        Check(preview.ShowDayClose().RequireData().Existing == drawer, "Reopening day close shows the saved count.");

        Check(billingMenu.ShowBilling().RequireData().IsClosed, "The counter shows the day as closed.");

        Check(
            close.CloseDay(new(day.Day, 1150, 1200)).Error?.Code == "ALREADY_CLOSED",
            "Closed rows must be immutable.");

        Check(
            checkout.Checkout(new(Guid.NewGuid(), [new(13, 1, 250)], 250)).Error?.Code == "DAY_CLOSED",
            "New sales must be blocked.");

        Check(
            checkout.Checkout(request).RequireData().Id == sale.Id,
            "An exact receipt retry must still work after closing.");

        clock.Now = new(2026, 12, 6, 17, 30, 0, TimeSpan.Zero);

        Check(!billingMenu.ShowBilling().RequireData().IsClosed, "The next day opens its own counter.");

        Check(
            report.ShowDailySales().RequireData().Receipts.Count == 0,
            "Next local midnight must exclude the prior day's sales.");

        checkout.Checkout(new(Guid.NewGuid(), [new(13, 1, 250)], 250)).RequireData();

        #endregion

        #region Confirm the original data remains intact

        var settings = provider.GetRequiredService<CafeSettingsService>();

        Check(settings.ReadStoreName().RequireData() == "Existing café", "Existing store name must load.");

        settings.SaveStoreName("RoastHouse test café").RequireData();

        Check(settings.ReadStoreName().RequireData() == "RoastHouse test café", "Store name must persist.");

        using var reopened = database.OpenCafe();

        Check(
            reopened.ExecuteScalar<long>("SELECT COUNT(*) FROM CafeVariant") == 14,
            "Reopening must not duplicate seed items.");

        Check(
            reopened.ExecuteScalar<long>("SELECT COUNT(*) FROM PracticeOperation WHERE OperationId='old'") == 1,
            "Legacy operations must remain.");

        Check(
            reopened.ExecuteScalar<long>("SELECT COUNT(*) FROM PracticeItem WHERE ItemId='legacy'") == 1,
            "Legacy items must remain.");

        Check(
            reopened.ExecuteScalar<string>("SELECT Value FROM AppSettings WHERE Key='TaxRate'") == "12.50",
            "Legacy settings must remain.");

        Console.WriteLine(
            "PASS: sized billing, exact cash, replay safety, atomic rollback, price snapshots, owner gates, Rangoon reports, drawer close and legacy retention.");

        #endregion
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class CafeClock : TimeProvider
    {
        public DateTimeOffset Now {
            get;
            set;
        }

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
