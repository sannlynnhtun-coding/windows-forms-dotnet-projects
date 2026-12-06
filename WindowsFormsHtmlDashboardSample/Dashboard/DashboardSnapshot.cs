namespace WindowsFormsHtmlDashboardSample.Dashboard
{
    #region Related declarations

    public sealed class DashboardSnapshot
    {
        public string GeneratedAt {
            get;
            set;
        }

        public PosSummary Summary {
            get;
            set;
        }

        public List<SeriesPoint> HourlySales {
            get;
            set;
        }

        public List<SeriesPoint> HourlyTransactions {
            get;
            set;
        }

        public List<SeriesPoint> CategorySales {
            get;
            set;
        }

        public List<SeriesPoint> PaymentMix {
            get;
            set;
        }

        public List<SeriesPoint> WeekSales {
            get;
            set;
        }

        public List<ProductRank> TopProducts {
            get;
            set;
        }

        public List<RecentSale> RecentSales {
            get;
            set;
        }

        public List<InventoryAlert> InventoryAlerts {
            get;
            set;
        }
    }

    public sealed class PosSummary
    {
        public decimal TodaySales {
            get;
            set;
        }

        public decimal SalesChange {
            get;
            set;
        }

        public int Transactions {
            get;
            set;
        }

        public decimal TransactionsChange {
            get;
            set;
        }

        public decimal AverageTicket {
            get;
            set;
        }

        public decimal AverageTicketChange {
            get;
            set;
        }

        public decimal GrossMargin {
            get;
            set;
        }

        public decimal GrossMarginChange {
            get;
            set;
        }

        public int ItemsSold {
            get;
            set;
        }

        public int LowStockCount {
            get;
            set;
        }
    }

    public sealed class SeriesPoint
    {
        public string Name {
            get;
            set;
        }

        public decimal Value {
            get;
            set;
        }
    }

    public sealed class ProductRank
    {
        public string Name {
            get;
            set;
        }

        public string Category {
            get;
            set;
        }

        public int Units {
            get;
            set;
        }

        public decimal Revenue {
            get;
            set;
        }
    }

    public sealed class RecentSale
    {
        public string Number {
            get;
            set;
        }

        public string Time {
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

        public int Items {
            get;
            set;
        }

        public decimal Total {
            get;
            set;
        }
    }

    public sealed class InventoryAlert
    {
        public string Product {
            get;
            set;
        }

        public string Category {
            get;
            set;
        }

        public int OnHand {
            get;
            set;
        }

        public int ReorderLevel {
            get;
            set;
        }
    }

    #endregion
}
