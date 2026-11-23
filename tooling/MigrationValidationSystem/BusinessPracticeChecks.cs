using System.Reflection;

internal static class BusinessPracticeChecks
{
    internal static void Run(Assembly assembly, string workflow = "All")
    {
        #region Run explicitly named suites without false skips

        var names = workflow == "All"
            ? new[] { "Foundation", "Startup", "SupermarketCheckout", "Party", "HardwareBilling", "BookstoreSales", "StationeryStock" }
            : new[] { workflow };

        foreach (var name in names)
        {
            var type = typeof(BusinessPracticeChecks).Assembly.GetType("BusinessPractice" + name + "Checks");

            if (type is null)
                throw new InvalidOperationException("Required practice suite is not implemented: " + name);

            type.GetMethod("Run", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { assembly });
        }

        #endregion
    }
}
