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

        string path = Path.Combine(folder, "bakery.db");
        var imported = Environment.GetEnvironmentVariable("BAKERY_VALIDATION_DB");

        if (!string.IsNullOrWhiteSpace(imported))
            File.Copy(imported, path);

        var production = Activator.CreateInstance(
            assembly.GetType("BakeryInventorySystem.Shared.DatabaseConnections", true));
        var create = production.GetType().GetMethod("CreateConnection");
        var builder = new DbConnectionStringBuilder
        {
            ["Data Source"] = path,
            ["Pooling"] = false
        };

        DbConnection Connection() => (DbConnection)create.Invoke(production, [builder.ConnectionString]);

        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "BakeryInventorySystem.Shared.IDatabaseConnections",
                true),
            Connection);

        try
        {
            if (string.IsNullOrWhiteSpace(imported))
            {
                using var connection = Connection();
                using var command = connection.CreateCommand();

                connection.Open();

                var schema = Path.Combine(Path.GetDirectoryName(assembly.Location), "schema.sql");

                command.CommandText = File.ReadAllText(schema);

                command.ExecuteNonQuery();

                command.CommandText = "INSERT INTO tblAutonumber(ID,STARTNUM,INCNUM) VALUES (1,'100','1'),(2,'200','1')";

                command.ExecuteNonQuery();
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
                ("Price", "11.5"));

            var receipt = Action("ReceiveStock", ("Code", code), ("Quantity", "3"), ("Date", DateTime.Today));
            var issue = Action(
                "IssueStock",
                ("Code", code),
                ("Quantity", "2"),
                ("Unit", "Piece"),
                ("Date", DateTime.Today));
            var receiptReport = Action(
                "GetStockReceiptReport",
                ("Period", "Today"),
                ("Category", "Bread"),
                ("Search", ""));
            var receiptRows = ((DataTable)receiptReport.ReadProperty("Table")).Rows.Cast<DataRow>();
            var receiptRow = receiptRows.Single(row => Convert.ToString(row["ProductCode"]) == code);

            Require(Convert.ToDecimal(receiptRow["TotalPrice"]) == 34m, "Bakery report preserves midpoint rounding");

            var issueReport = Action(
                "GetStockIssueReport",
                ("Period", "Weekly"),
                ("Category", "Bread"),
                ("Search", "O'Brien"));
            var issueRows = ((DataTable)issueReport.ReadProperty("Table")).Rows.Cast<DataRow>();

            Require(
                issueRows.Any(row => Convert.ToString(row["ProductCode"]) == code),
                "Bakery weekly report includes current issue");

            var details = Action("GetProductDetails", ("Code", code));

            Require(
                Convert.ToInt32(((DataTable)details.ReadProperty("Table")).Rows[0]["PROQTY"]) == 1,
                "Turso bakery stock balance");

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
                "Turso bakery reversals restore opening balance");

            Action("GetStockReceiptReport", ("Period", "Today"), ("Category", "Bread"), ("Search", "O'Brien"));

            Action("GetStockIssueReport", ("Period", "Weekly"), ("Category", "Bread"), ("Search", "O'Brien"));

            Console.WriteLine("PASS Turso bakery stock transactions and report queries");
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
