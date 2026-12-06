namespace WindowsFormsHtmlDashboardSample.Dashboard
{
    public sealed class PosMemoryDatabase
    {
        private readonly object syncRoot = new object();

        private readonly Random random = new Random();

        private readonly List<Product> products = new List<Product>();

        private readonly List<Sale> sales = new List<Sale>();

        private int saleSequence = 24000;

        public PosMemoryDatabase()
        {
            Reset();
        }

        public void Reset()
        {
            lock (syncRoot)
            {
                products.Clear();

                sales.Clear();

                saleSequence = 24000;

                SeedProducts();

                SeedSales();
            }
        }

        public void RecordRandomSale()
        {
            lock (syncRoot)
            {
                sales.Add(CreateRandomSale(DateTime.Now));
            }
        }

        public string GetDashboardJson()
        {
            lock (syncRoot)
            {
                return JsonSerializer.Serialize(BuildSnapshot());
            }
        }

        private void SeedProducts()
        {
            products.Add(new Product(1, "Cold Brew Bottle", "Drinks", 4.75m, 1.42m, 38, 14));
            products.Add(new Product(2, "Citrus Sparkler", "Drinks", 3.90m, 1.08m, 22, 18));
            products.Add(new Product(3, "Smoked Turkey Melt", "Kitchen", 9.80m, 4.25m, 31, 12));
            products.Add(new Product(4, "Breakfast Wrap", "Kitchen", 7.60m, 3.10m, 16, 10));
            products.Add(new Product(5, "House Espresso Beans", "Retail", 14.50m, 7.45m, 12, 9));
            products.Add(new Product(6, "Ceramic Cup", "Retail", 11.00m, 5.25m, 8, 10));
            products.Add(new Product(7, "Mango Cup", "Produce", 5.25m, 2.30m, 18, 11));
            products.Add(new Product(8, "Berry Parfait", "Produce", 6.35m, 2.85m, 20, 8));
            products.Add(new Product(9, "Almond Croissant", "Bakery", 4.25m, 1.55m, 28, 16));
            products.Add(new Product(10, "Sourdough Loaf", "Bakery", 7.95m, 3.20m, 11, 8));
            products.Add(new Product(11, "Market Salad", "Kitchen", 10.75m, 4.85m, 24, 10));
            products.Add(new Product(12, "Gift Card Load", "Services", 25.00m, 0.00m, 100, 0));
        }

        private void SeedSales()
        {
            var today = DateTime.Today;

            for (var dayOffset = -6; dayOffset <= 0; dayOffset++)
            {
                var businessDate = today.AddDays(dayOffset);
                var salesCount = dayOffset == 0 ? random.Next(34, 46) : random.Next(62, 92);

                for (var i = 0; i < salesCount; i++)
                {
                    var hour = random.Next(7, 22);
                    var minute = random.Next(0, 60);
                    var soldAt = businessDate.AddHours(hour).AddMinutes(minute);

                    if (dayOffset == 0 && soldAt > DateTime.Now)
                    {
                        soldAt = DateTime.Now.AddMinutes(-random.Next(1, 180));
                    }

                    sales.Add(CreateRandomSale(soldAt));
                }
            }
        }

        private DashboardSnapshot BuildSnapshot()
        {
            var now = DateTime.Now;
            var today = now.Date;
            var yesterday = today.AddDays(-1);
            var todaySales = sales.Where(sale => sale.SoldAt.Date == today).ToList();
            var yesterdaySales = sales.Where(sale => sale.SoldAt.Date == yesterday).ToList();
            var todayRevenue = todaySales.Sum(sale => sale.Total);
            var yesterdayRevenue = yesterdaySales.Sum(sale => sale.Total);
            var todayMargin = CalculateMargin(todaySales);
            var yesterdayMargin = CalculateMargin(yesterdaySales);
            var todayAverageTicket = todaySales.Count == 0 ? 0m : todayRevenue / todaySales.Count;
            var yesterdayAverageTicket = yesterdaySales.Count == 0 ? 0m : yesterdayRevenue / yesterdaySales.Count;

            return new DashboardSnapshot
            {
                GeneratedAt = now.ToString("MMM d, yyyy h:mm tt"),
                Summary = new PosSummary
                {
                    TodaySales = RoundMoney(todayRevenue),
                    SalesChange = PercentChange(todayRevenue, yesterdayRevenue),
                    Transactions = todaySales.Count,
                    TransactionsChange = PercentChange(todaySales.Count, yesterdaySales.Count),
                    AverageTicket = RoundMoney(todayAverageTicket),
                    AverageTicketChange = PercentChange(todayAverageTicket, yesterdayAverageTicket),
                    GrossMargin = RoundMoney(todayMargin),
                    GrossMarginChange = PercentChange(todayMargin, yesterdayMargin),
                    ItemsSold = todaySales.Sum(sale => sale.Items),
                    LowStockCount = products.Count(product => product.OnHand <= product.ReorderLevel)
                },
                HourlySales = BuildHourlySeries(todaySales, sale => sale.Total),
                HourlyTransactions = BuildHourlySeries(todaySales, sale => 1m),
                CategorySales = BuildCategorySeries(todaySales),
                PaymentMix = BuildPaymentMix(todaySales),
                WeekSales = BuildWeekSeries(today),
                TopProducts = BuildTopProducts(todaySales),
                RecentSales = BuildRecentSales(todaySales),
                InventoryAlerts = BuildInventoryAlerts()
            };
        }

        private List<SeriesPoint> BuildHourlySeries(List<Sale> source, Func<Sale, decimal> selector)
        {
            var points = new List<SeriesPoint>();

            for (var hour = 7; hour <= 22; hour++)
            {
                var value = source
                    .Where(sale => sale.SoldAt.Hour == hour)
                    .Sum(selector);

                points.Add(
                    new SeriesPoint
                {
                    Name = hour.ToString("00") + ":00",
                    Value = RoundMoney(value)
                });
            }

            return points;
        }

        private List<SeriesPoint> BuildCategorySeries(List<Sale> source)
        {
            return source
                .SelectMany(sale => sale.Lines)
                .GroupBy(line => line.Category)
                .OrderByDescending(group => group.Sum(line => line.Total))
                .Select(
                    group => new SeriesPoint
                {
                    Name = group.Key,
                    Value = RoundMoney(group.Sum(line => line.Total))
                })
                .ToList();
        }

        private List<SeriesPoint> BuildPaymentMix(List<Sale> source)
        {
            return source
                .GroupBy(sale => sale.PaymentMethod)
                .OrderByDescending(group => group.Sum(sale => sale.Total))
                .Select(
                    group => new SeriesPoint
                {
                    Name = group.Key,
                    Value = RoundMoney(group.Sum(sale => sale.Total))
                })
                .ToList();
        }

        private List<SeriesPoint> BuildWeekSeries(DateTime today)
        {
            var points = new List<SeriesPoint>();

            for (var dayOffset = -6; dayOffset <= 0; dayOffset++)
            {
                var date = today.AddDays(dayOffset);
                var value = sales
                    .Where(sale => sale.SoldAt.Date == date)
                    .Sum(sale => sale.Total);

                points.Add(
                    new SeriesPoint
                {
                    Name = date.ToString("ddd"),
                    Value = RoundMoney(value)
                });
            }

            return points;
        }

        private List<ProductRank> BuildTopProducts(List<Sale> source)
        {
            return source
                .SelectMany(sale => sale.Lines)
                .GroupBy(line => (line.ProductName, line.Category))
                .Select(
                    group => new ProductRank
                {
                    Name = group.Key.ProductName,
                    Category = group.Key.Category,
                    Units = group.Sum(line => line.Quantity),
                    Revenue = RoundMoney(group.Sum(line => line.Total))
                })
                .OrderByDescending(product => product.Revenue)
                .Take(7)
                .ToList();
        }

        private List<RecentSale> BuildRecentSales(List<Sale> source)
        {
            return source
                .OrderByDescending(sale => sale.SoldAt)
                .Take(10)
                .Select(
                    sale => new RecentSale
                {
                    Number = sale.Number,
                    Time = sale.SoldAt.ToString("h:mm tt"),
                    Cashier = sale.Cashier,
                    PaymentMethod = sale.PaymentMethod,
                    Items = sale.Items,
                    Total = RoundMoney(sale.Total)
                })
                .ToList();
        }

        private List<InventoryAlert> BuildInventoryAlerts()
        {
            return products
                .Where(product => product.OnHand <= product.ReorderLevel)
                .OrderBy(product => product.OnHand - product.ReorderLevel)
                .Take(6)
                .Select(
                    product => new InventoryAlert
                {
                    Product = product.Name,
                    Category = product.Category,
                    OnHand = product.OnHand,
                    ReorderLevel = product.ReorderLevel
                })
                .ToList();
        }

        private Sale CreateRandomSale(DateTime soldAt)
        {
            var lineCount = random.Next(1, 5);
            var availableProducts = products.OrderBy(product => random.Next()).Take(lineCount).ToList();
            var lines = new List<SaleLine>();

            foreach (var product in availableProducts)
            {
                var quantity = product.Category == "Services" ? 1 : random.Next(1, 4);

                product.OnHand = Math.Max(0, product.OnHand - quantity);

                lines.Add(new SaleLine(product.Name, product.Category, quantity, product.UnitPrice, product.UnitCost));
            }

            return new Sale
            {
                Number = "S-" + (++saleSequence).ToString("00000"),
                SoldAt = soldAt,
                Cashier = Pick("Maya", "Ko", "Nora", "Eli", "June"),
                PaymentMethod = PickWeighted(
                    new[]
                {
                    new WeightedText("Card", 55),
                    new WeightedText("Cash", 18),
                    new WeightedText("Wallet", 19),
                    new WeightedText("Voucher", 8)
                }),
                Lines = lines
            };
        }

        private decimal CalculateMargin(List<Sale> source)
        {
            var revenue = source.Sum(sale => sale.Total);

            if (revenue == 0m)
            {
                return 0m;
            }

            var cost = source.Sum(sale => sale.Cost);

            return (revenue - cost) / revenue * 100m;
        }

        private decimal PercentChange(decimal current, decimal previous)
        {
            if (previous == 0m)
            {
                return current == 0m ? 0m : 100m;
            }

            return decimal.Round((current - previous) / previous * 100m, 1);
        }

        private string Pick(params string[] values)
        {
            return values[random.Next(values.Length)];
        }

        private string PickWeighted(IEnumerable<WeightedText> options)
        {
            var materialized = options.ToList();
            var total = materialized.Sum(option => option.Weight);
            var ticket = random.Next(1, total + 1);
            var running = 0;

            foreach (var option in materialized)
            {
                running += option.Weight;

                if (ticket <= running)
                {
                    return option.Text;
                }
            }

            return materialized[0].Text;
        }

        private decimal RoundMoney(decimal value)
        {
            return decimal.Round(value, 2);
        }

        private sealed class Product
        {
            public Product(
                int id,
                string name,
                string category,
                decimal unitPrice,
                decimal unitCost,
                int onHand,
                int reorderLevel)
            {
                Id = id;

                Name = name;

                Category = category;

                UnitPrice = unitPrice;

                UnitCost = unitCost;

                OnHand = onHand;

                ReorderLevel = reorderLevel;
            }

            public int Id {
                get;
                private set;
            }

            public string Name {
                get;
                private set;
            }

            public string Category {
                get;
                private set;
            }

            public decimal UnitPrice {
                get;
                private set;
            }

            public decimal UnitCost {
                get;
                private set;
            }

            public int OnHand {
                get;
                set;
            }

            public int ReorderLevel {
                get;
                private set;
            }
        }

        private sealed class Sale
        {
            public string Number {
                get;
                set;
            }

            public DateTime SoldAt {
                get;
                set;
            }

            public string Cashier {
                get;
                set;
            }

            public string PaymentMethod {
                get;
                set;
            }

            public List<SaleLine> Lines {
                get;
                set;
            }

            public int Items
            {
                get { return Lines.Sum(line => line.Quantity); }
            }

            public decimal Total
            {
                get { return Lines.Sum(line => line.Total); }
            }

            public decimal Cost
            {
                get { return Lines.Sum(line => line.Cost); }
            }
        }

        private sealed class SaleLine
        {
            public SaleLine(string productName, string category, int quantity, decimal unitPrice, decimal unitCost)
            {
                ProductName = productName;

                Category = category;

                Quantity = quantity;

                UnitPrice = unitPrice;

                UnitCost = unitCost;
            }

            public string ProductName {
                get;
                private set;
            }

            public string Category {
                get;
                private set;
            }

            public int Quantity {
                get;
                private set;
            }

            public decimal UnitPrice {
                get;
                private set;
            }

            public decimal UnitCost {
                get;
                private set;
            }

            public decimal Total
            {
                get { return Quantity * UnitPrice; }
            }

            public decimal Cost
            {
                get { return Quantity * UnitCost; }
            }
        }

        private sealed class WeightedText
        {
            public WeightedText(string text, int weight)
            {
                Text = text;

                Weight = weight;
            }

            public string Text {
                get;
                private set;
            }

            public int Weight {
                get;
                private set;
            }
        }
    }
}
