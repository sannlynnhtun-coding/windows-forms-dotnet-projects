internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        #region Create an isolated restaurant workspace

        var directory = Path.Combine(Path.GetTempPath(), "RestaurantPosChecks-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        try
        {
            var database = new RestaurantPosDatabase(Path.Combine(directory, "restaurant.db"));
            var services = new ServiceCollection();

            services.AddFeatures();

            services.AddSingleton(database);

            services.AddSingleton<TimeProvider>(new FixedClock());

            using var provider = services.BuildServiceProvider();
            var session = provider.GetRequiredService<PosSession>();

            session.SignIn("Manager", "Demo manager");

            if (args.Contains("--ui"))
            {
                ApplicationConfiguration.Initialize();

                using var dashboard = provider.GetRequiredService<DashboardForm>();

                dashboard.SetOperator("Demo manager", "Manager");

                Application.Run(dashboard);

                return;
            }

            Run(provider, database, session);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }

        #endregion
    }

    private static T Success<T>(Result<T> result)
    {
        #region Require a successful typed outcome

        if (result.IsFailure)
            throw new InvalidOperationException(result.Error.Code + ": " + result.Error.Reason);

        var data = result.Data;

        if (data is null)
            throw new InvalidOperationException("Successful result had no data.");

        return data;

        #endregion
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Run(ServiceProvider provider, RestaurantPosDatabase database, PosSession session)
    {
        #region Preserve legacy records and initialize additive restaurant tables

        using (var connection = database.OpenRestaurant())
        {
            connection.Execute(
                "CREATE TABLE PracticeItem(ItemId TEXT PRIMARY KEY,Name TEXT,UnitPriceMinor INTEGER,Quantity INTEGER)");

            connection.Execute("INSERT INTO PracticeItem VALUES('legacy','Preserve me',99,5)");

            connection.Execute("CREATE TABLE AppSettings(Key TEXT PRIMARY KEY,Value TEXT NOT NULL)");

            connection.Execute("INSERT INTO AppSettings VALUES('ShopName','Legacy bistro')");
        }

        Check(database.GetSettings()["ShopName"] == "Legacy bistro", "Settings reads must preserve existing values.");

        database.SaveSetting("OrgName", "Checked bistro");

        Check(database.GetSettings()["OrgName"] == "Checked bistro", "Settings writes must round-trip through Turso.");

        var open = provider.GetRequiredService<OrdersOpenOrderService>();
        var add = provider.GetRequiredService<OrdersAddItemService>();
        var send = provider.GetRequiredService<OrdersSendOrderService>();
        var pay = provider.GetRequiredService<OrdersPayOrderService>();
        var cancel = provider.GetRequiredService<OrdersCancelOrderService>();
        var voidItem = provider.GetRequiredService<OrdersVoidItemService>();
        var menu = provider.GetRequiredService<MenuSaveMenuService>();
        var read = provider.GetRequiredService<OrdersGetOrderService>();
        var kitchen = provider.GetRequiredService<KitchenShowKitchenService>();
        var advance = provider.GetRequiredService<KitchenAdvanceKitchenService>();
        var order = Success(open.OpenOrder(new(1)));

        Check(Success(open.OpenOrder(new(1))).Id == order.Id, "Occupied tables must resume the same order.");

        Check(open.OpenOrder(new(999)).IsFailure, "Unknown table must fail.");

        Success(menu.SaveMenu(new(1, "Spring rolls", "Starters", 4500, true)));

        Success(menu.SaveMenu(new(5, "Iced tea", "Drinks", 2000, true)));

        var first = Success(add.AddItem(new(order.Id, 1, 2, "No chilli; 'quoted'")));

        Success(add.AddItem(new(order.Id, 5, 1, "")));

        Check(Success(read.GetOrder(order.Id)).TotalMinor == 11000, "Exact integer total must be 11,000.");

        Check(pay.PayOrder(new(order.Id, 15000)).IsFailure, "Draft items must block checkout.");

        Success(menu.SaveMenu(new(5, "Iced tea", "Drinks", 2000, false)));

        Check(add.AddItem(new(order.Id, 5, 1, "")).IsFailure, "Unavailable items must fail.");

        foreach (var quantity in new[] { -1, 0, 1001 })
            Check(add.AddItem(new(order.Id, 1, quantity, "")).IsFailure, "Invalid quantity must fail.");

        Check(add.AddItem(new(order.Id, 1, 1, new string('x', 201))).IsFailure, "Oversized notes must fail.");

        Success(menu.SaveMenu(new(1, "New price", "Starters", 9900, true)));

        Check(Success(read.GetOrder(order.Id)).TotalMinor == 11000, "Snapshots must survive menu price changes.");

        #endregion

        #region Verify idempotent kitchen sending and strict state progression

        Success(send.SendOrder(new(order.Id)));

        Success(send.SendOrder(new(order.Id)));

        Check(Success(kitchen.ShowKitchen()).Count == 2, "Repeated send must not duplicate tickets.");

        Success(advance.AdvanceKitchen(new(first.Id, "Sent")));

        Check(advance.AdvanceKitchen(new(first.Id, "Sent")).IsFailure, "A stale kitchen transition must fail.");

        Success(advance.AdvanceKitchen(new(first.Id, "Preparing")));

        Success(advance.AdvanceKitchen(new(first.Id, "Ready")));

        Check(advance.AdvanceKitchen(new(first.Id, "Served")).IsFailure, "Terminal kitchen state must not advance.");

        #endregion

        #region Verify insufficient cash, idempotent payment, and table release

        Check(pay.PayOrder(new(order.Id, 10000)).IsFailure, "Insufficient cash must fail.");

        using (var connection = database.OpenRestaurant())
            Check(
                connection.ExecuteScalar<long>("SELECT COUNT(*) FROM RestaurantPayment") == 0,
                "Rejected checkout must not write.");

        var receipt = Success(pay.PayOrder(new(order.Id, 15000)));

        Check(receipt.ChangeMinor == 4000, "Cash change must be exact.");

        Check(Success(pay.PayOrder(new(order.Id, 15000))).Id == receipt.Id, "Retry must return the original receipt.");

        Check(Success(open.OpenOrder(new(1))).Id != order.Id, "Paid table must be free for a new order.");

        Check(Success(kitchen.ShowKitchen()).Count == 1, "Unserved items remain visible after payment.");

        Check(add.AddItem(new(order.Id, 1, 1, "")).IsFailure, "Paid orders cannot accept new lines.");

        #endregion

        #region Verify role gates, audited void, and cancellation

        var counter = Success(open.OpenOrder(new(null)));
        var draft = Success(add.AddItem(new(counter.Id, 1, 1, "")));

        Check(cancel.CancelOrder(new(counter.Id)).IsFailure, "An active item must prevent cancellation.");

        session.SignIn("Waiter", "Demo waiter");

        Check(voidItem.VoidItem(new(draft.Id, "Changed mind")).IsFailure, "Waiter cannot void.");

        Check(menu.SaveMenu(new(0, "Denied", "Mains", 100, true)).IsFailure, "Waiter cannot maintain menu.");

        session.SignIn("Manager", "Demo manager");

        Check(voidItem.VoidItem(new(draft.Id, " ")).IsFailure, "Void requires a reason.");

        Success(voidItem.VoidItem(new(draft.Id, "Changed mind")));

        Success(cancel.CancelOrder(new(counter.Id)));

        Check(Success(read.GetOrder(counter.Id)).Order.Status == "Cancelled", "Cancelled history must remain.");

        using (var connection = database.OpenRestaurant())
            Check(
                connection.ExecuteScalar<long>("SELECT COUNT(*) FROM RestaurantVoid") == 1,
                "Void must be audited once.");

        #endregion

        #region Prove payment rollback on an injected storage failure

        var failed = Success(open.OpenOrder(new(2)));

        Success(add.AddItem(new(failed.Id, 1, 1, "")));

        Success(send.SendOrder(new(failed.Id)));

        using (var connection = TursoDatabase.TursoDb.CreateEmbeddedConnection(
            "Data Source=" + database.DatabasePath + ";Pooling=False"))
        {
            connection.Open();

            TursoDatabase.EmbeddedCommands.Execute(
                connection,
                null,
                "CREATE TRIGGER FailPayment BEFORE UPDATE OF Status ON RestaurantOrder WHEN NEW.Status='Paid' BEGIN SELECT RAISE(ABORT,'Injected test failure'); END");
        }

        var threw = false;

        try
        {
            pay.PayOrder(new(failed.Id, 20000));
        }
        catch (Turso.Data.Sqlite.SqliteException) { threw = true; }

        Check(threw, "Injected persistence failure must surface.");

        using (var connection = database.OpenRestaurant())
        {
            connection.Execute("DROP TRIGGER FailPayment");

            Check(
                connection.ExecuteScalar<long>("SELECT COUNT(*) FROM RestaurantPayment WHERE OrderId=@Id", failed) == 0,
                "Payment insert must roll back.");

            Check(
                connection.ExecuteScalar<string>("SELECT Status FROM RestaurantOrder WHERE Id=@Id", failed) == "Open",
                "Order transition must roll back.");
        }

        #endregion

        #region Verify Rangoon day boundaries and legacy preservation

        using (var connection = database.OpenRestaurant())
        {
            foreach (var stamp in new[] { "2026-12-04T17:29:59Z", "2026-12-04T17:30:00Z", "2026-12-05T17:29:59Z", "2026-12-05T17:30:00Z" })
            {
                var timestamp = DateTimeOffset.Parse(stamp).ToUniversalTime().ToString("O");

                connection.Execute(
                    "INSERT INTO RestaurantOrder(Status,OpenedAt,ClosedAt) VALUES('Paid',@timestamp,@timestamp)",
                    new
                    {
                        timestamp
                    });

                var orderId = connection.ExecuteScalar<long>("SELECT last_insert_rowid()");

                connection.Execute(
                    "INSERT INTO RestaurantPayment VALUES(@id,@orderId,100,100,0,@timestamp)",
                    new
                    {
                        id = Guid
                    .NewGuid()
                    .ToString(
                    "N"),
                        orderId,
                        timestamp
                    });
            }

            Check(
                connection.ExecuteScalar<long>("SELECT COUNT(*) FROM PracticeItem WHERE ItemId='legacy'") == 1,
                "Legacy stock must remain.");

            Check(
                connection.ExecuteScalar<string>("SELECT Value FROM AppSettings WHERE Key='ShopName'") == "Legacy bistro",
                "Legacy settings must remain.");
        }

        var daily = Success(provider.GetRequiredService<SalesShowDailySalesService>().ShowDailySales(new(2026, 12, 5)));

        Check(
            daily.Receipts.Count == 3 && daily.TotalMinor == 11200,
            "Only the intended Rangoon business day may contribute.");

        session.SignIn("", "");

        Check(open.OpenOrder(new(null)).IsFailure, "Unsigned callers must be denied.");

        session.SignIn("Manager", "Demo manager");

        foreach (var type in new[] { typeof(LoginForm), typeof(DashboardForm), typeof(TableLayoutForm), typeof(RestaurantPosForm), typeof(BillingForm), typeof(MenuManagementForm), typeof(KitchenDisplayForm), typeof(ReportsForm), typeof(SettingsForm), typeof(VoidReasonForm) })
        {
            using var form = (Form)provider.GetRequiredService(type);

            Check(form.Text.Length > 0, "Every separate form must construct through DI.");
        }

        Console.WriteLine(
            "PASS: table ownership, snapshots, availability, kitchen idempotency/state, role gates, audited void, cash/change, payment idempotency/rollback, Rangoon boundaries, legacy preservation and ten distinct forms.");

        #endregion
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.Parse("2026-12-05T05:00:00Z");
    }
}
