using Shared;
using System.Data;
using System.Data.Common;
using System.Reflection;

internal static partial class FeatureChecks
{
    private static void CheckBakeryDatabase(Assembly assembly)
    {
        #region Check Bakery Database

        string folder = Path.Combine(Path.GetTempPath(), "BakeryFeatureTests-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(folder);

        string path = Path.Combine(folder, "dbBakeshop.accdb");

        File.Copy(Path.Combine(Path.GetDirectoryName(assembly.Location), "dbBakeshop.accdb"), path);

        var production = Activator.CreateInstance(
            assembly.GetType(
            "BakeryInventorySystem.Shared.DatabaseConnections",
            true));
        var create = production.GetType().GetMethod("CreateConnection");
        using var prototype = (DbConnection)create.Invoke(production, [null]);
        var builder = new DbConnectionStringBuilder
        {
            ConnectionString = prototype.ConnectionString
        };

        builder["Data Source"] = path;

        builder["OLE DB Services"] = -2;

        DbConnection Connection() => (DbConnection)create.Invoke(production, [builder.ConnectionString]);

        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "BakeryInventorySystem.Shared.IDatabaseConnections",
                true),
            Connection);

        try
        {
            try
            {
                using var connection = Connection();

                connection.Open();
            }
            catch (InvalidOperationException ex)
            when (ex.Message.Contains(
                "not registered",
                StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("SKIP native bakery database: compatible x64 ACE provider is not installed.");

                return;
            }

            object Action(string feature, params (string Name, object Value)[] values)
            {
                #region Prepare service

                var service = feature == "GetNextProductNumber" ? assembly.CreateWorkflowService(
                    feature,
                    factory,
                    TimeProvider.System) : assembly.CreateWorkflowService(
                        feature,
                        factory);
                var result = service.ExecuteWorkflowAction(assembly.CreateNamedWorkflowRequest(feature, values));

                #endregion

                #region Apply operation changes

                Require(result.ResultFlag("IsSuccess"), feature + ": " + result.ReadProperty("Message"));

                #endregion

                #region Return operation result

                return result.ResultData();

                #endregion
            }

            string code = (string)Action("GetNextProductNumber").ReadProperty("Id");

            Action(
                "CreateProduct",
                ("Code", code),
                ("Name", "O'Brien Bread"),
                ("Description", "Test bread"),
                ("Category", "Bread"),
                ("Price", "10"));

            var receipt = Action("ReceiveStock", ("Code", code), ("Quantity", "3"));
            var issue = Action("IssueStock", ("Code", code), ("Quantity", "2"), ("Unit", "Piece"));
            var details = Action("GetProductDetails", ("Code", code));

            Require(
                Convert.ToInt32(((DataTable)details.ReadProperty("Table")).Rows[0]["PROQTY"]) == 1,
                "Native bakery stock balance");

            var failed = assembly.CreateWorkflowService("CancelStockReceipt", factory).ExecuteWorkflowAction(
                assembly.CreateNamedWorkflowRequest(
                    "CancelStockReceipt",
                    ("TransactionId", receipt.ReadProperty(
                    "TransactionId"))));

            Require(failed.ResultFlag("IsValidationError"), "Cannot reverse a receipt after its stock has been sold");

            Action("CancelStockIssue", ("TransactionId", issue.ReadProperty("TransactionId")));

            Action("CancelStockReceipt", ("TransactionId", receipt.ReadProperty("TransactionId")));

            details = Action("GetProductDetails", ("Code", code));

            Require(
                Convert.ToInt32(((DataTable)details.ReadProperty("Table")).Rows[0]["PROQTY"]) == 0,
                "Native bakery reversals restore opening balance");

            Action("GetStockReceiptReport", ("Period", "Today"), ("Category", "Bread"), ("Search", "O'Brien"));

            Action("GetStockIssueReport", ("Period", "Weekly"), ("Category", "Bread"), ("Search", "O'Brien"));

            Console.WriteLine("PASS native bakery stock transactions and Access report queries");
        }
        finally
        {
            string resolved = Path.GetFullPath(folder);

            Require(
                Path.GetDirectoryName(resolved) == Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar)
                    && Path.GetFileName(resolved).StartsWith("BakeryFeatureTests-"),
                "Bakery test cleanup boundary");

            Directory.Delete(resolved, true);
        }

        #endregion
    }
}
