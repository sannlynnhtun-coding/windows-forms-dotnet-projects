namespace FitnessTrackingApp
{
    internal static class GoalPeriodHelper
    {
        public const string Daily = "Daily";

        public const string Weekly = "Weekly";

        public const string AllTime = "AllTime";

        public static string Normalize(string goalPeriod)
        {
            if (string.IsNullOrWhiteSpace(goalPeriod))
                return AllTime;

            string value = goalPeriod.Trim().Replace("-", string.Empty).Replace(" ", string.Empty);

            if (value.Equals(Daily, StringComparison.OrdinalIgnoreCase))
                return Daily;

            if (value.Equals(Weekly, StringComparison.OrdinalIgnoreCase))
                return Weekly;

            if (value.Equals(AllTime, StringComparison.OrdinalIgnoreCase))
                return AllTime;

            return AllTime;
        }

        public static string ToDisplayName(string goalPeriod)
        {
            string normalized = Normalize(goalPeriod);

            if (normalized == Daily)
                return "Daily";

            if (normalized == Weekly)
                return "Weekly";

            return "All-time";
        }

        public static string FromDisplayName(string displayName)
        {
            return Normalize(displayName);
        }

        public static bool TryGetDateRange(string goalPeriod, out DateTime startDate, out DateTime endDate)
        {
            string normalized = Normalize(goalPeriod);
            DateTime today = DateTime.Today;

            if (normalized == Daily)
            {
                startDate = today;

                endDate = today.AddDays(1);

                return true;
            }

            if (normalized == Weekly)
            {
                int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;

                startDate = today.AddDays(-daysSinceMonday);

                endDate = startDate.AddDays(7);

                return true;
            }

            startDate = DateTime.MinValue;

            endDate = DateTime.MaxValue;

            return false;
        }
    }
}
