using System.Reflection;

internal static class BusinessPracticeStartupChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Check explicit startup arguments without launching a form

        var method = assembly.GetType("BusinessPracticeSystem.Program", true).GetMethod(
            "ParseArguments",
            BindingFlags.Public | BindingFlags.Static);

        BusinessPracticeFixture.Require(method is not null, "Startup parser is implemented");

        foreach (var input in new[] { new[] { "--title", "99", "--workspace", "demo" }, new[] { "--title", "1", "--title", "2" }, new[] { "--workspace", "../outside" }, new[] { "--unknown" } })
        {
            var result = method.Invoke(null, new object[] { input });

            BusinessPracticeFixture.Require(
                (bool)result.GetType().GetProperty("IsError").GetValue(result),
                "Invalid startup input is rejected");
        }

        var empty = method.Invoke(null, new object[] { Array.Empty<string>() });

        BusinessPracticeFixture.Require(
            (bool)empty.GetType().GetProperty("IsSuccess").GetValue(empty),
            "No-argument startup selects home without reset");

        #endregion
    }
}
