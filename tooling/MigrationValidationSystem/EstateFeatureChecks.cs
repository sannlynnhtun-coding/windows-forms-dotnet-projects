using Shared;
using System.Data;
using System.Data.Common;
using System.Reflection;

internal static partial class FeatureChecks
{

    private static object EstateExecute(
        Assembly assembly,
        object factory,
        string feature,
        params (string Name, object Value)[] entries)
    {
        #region Prepare result

        var result = assembly.CreateWorkflowService(feature, factory).ExecuteWorkflowAction(
            assembly.CreateNamedWorkflowRequest(
            feature,
            entries));

        #endregion

        #region Apply operation changes

        Require(result.ResultFlag("IsSuccess"), feature + ": " + result.ReadProperty("Message"));

        #endregion

        #region Return operation result

        return result.ResultData();

        #endregion
    }

    private static void CheckEstate(Assembly assembly)
    {
        #region Check Estate

        string folder = Path.Combine(Path.GetTempPath(), "EstateFeatureTests-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(folder);

        string database = Path.Combine(folder, "accountmanagement.db");
        var source = Environment.GetEnvironmentVariable("ESTATE_VALIDATION_DB");

        if (!string.IsNullOrWhiteSpace(source))
            File.Copy(source, database);

        string cs = "Data Source=" + database + ";Pooling=False";
        var factory = Activator.CreateInstance(
            assembly.GetType(
            "RealEstateManagementSystem.Shared.DatabaseConnections",
            true));

        DbConnection Open()
        {
            #region Prepare connection

            var connection = (DbConnection)factory.GetType().GetMethod("CreateConnection").Invoke(factory, [cs]);

            #endregion

            #region Open connection

            connection.Open();

            #endregion

            #region Return operation result

            return connection;

            #endregion
        }

        object Scalar(string sql)
        {
            #region Prepare connection

            using var connection = Open();
            using var command = connection.CreateCommand();

            #endregion

            #region Configure command

            command.CommandText = sql;

            #endregion

            #region Return operation result

            return command.ExecuteScalar();

            #endregion
        }

        void Command(string sql)
        {
            #region Prepare connection

            using var connection = Open();
            using var command = connection.CreateCommand();

            #endregion

            #region Configure command

            command.CommandText = sql;

            command.ExecuteNonQuery();

            #endregion
        }

        void VerifyReport(object response, string template)
        {
            #region Prepare data

            var data = (DataSet)response.ReadProperty("Data");
            string xml = Path.Combine(folder, Path.GetFileNameWithoutExtension(template) + ".xml");

            #endregion

            #region Write xml

            data.WriteXml(xml, XmlWriteMode.WriteSchema);

            #endregion

            if (Environment.GetEnvironmentVariable("ESTATE_VERIFY_CRYSTAL") == "0")
            {
                Require(data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0, "Populated report data " + template);
                Console.WriteLine("SKIP Crystal PDF export for " + template);

                return;
            }

            #region Prepare start

            var start = new System.Diagnostics.ProcessStartInfo(
                Path.Combine(
                Path.GetDirectoryName(assembly.Location),
                "ReportHost",
                "LegacyReportSystem.exe"))
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            #endregion

            #region Process items

            foreach (string value in new[]
            {
                "--verify-data",
                Path.Combine(Path.GetDirectoryName(assembly.Location), template),
                xml,
                "dataset"
            }

            )
                start.ArgumentList.Add(value);

            #endregion

            #region Prepare process

            using var process = System.Diagnostics.Process.Start(start);

            #endregion

            #region Process conditional steps

            var standardOut = process.StandardOutput.ReadToEndAsync();
            var standardError = process.StandardError.ReadToEndAsync();

            if (!process.WaitForExit(20000))
            {
                process.Kill(true);
                process.WaitForExit();

                throw new InvalidOperationException("Report verification timeout: " + template + ": " + standardError.GetAwaiter().GetResult());
            }

            #endregion

            #region Apply operation changes

            Require(process.ExitCode == 0, "Populated report " + template + ": " + standardError.GetAwaiter().GetResult());

            Console.WriteLine("PASS populated Crystal report " + template);

            #endregion
        }

        try
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                var schema = Path.Combine(Path.GetDirectoryName(assembly.Location), "schema.sql");

                Command(File.ReadAllText(schema));
            }

            string group = "Feature Group", company = "Feature Company", unit = "Feature Unit", tax = "Feature Tax", account = "O'Brien Account", customer = "O'Brien Customer";

            foreach (var spec in new[]
            {
                ("Group", "GROUPID", "GROUPNAME", group),
                ("ProductCompany", "PRODUCTCOMPANYID", "PRODUCTCOMPANYNAME", company),
                ("Unit", "UNITID", "UNITNAME", unit),
                ("Tax", "TAXID", "TAXNAME", tax)
            }

            )
            {
                var editor = EstateExecute(assembly, factory, "Get" + spec.Item1 + "Editor", ("ConnectionString", cs));

                EstateExecute(
                    assembly,
                    factory,
                    "Create" + spec.Item1,
                    ("ConnectionString", cs),
                    (spec.Item2, editor.ReadProperty("NextId")),
                    (spec.Item3, spec.Item4),
                    ("TAXATIONTYPE", "Exclusive"),
                    ("TAXPER", "0"));
            }

            var nextAccount = EstateExecute(assembly, factory, "GetCustomerAccountEditor", ("ConnectionString", cs));

            EstateExecute(
                assembly,
                factory,
                "CreateCustomerAccount",
                ("ConnectionString", cs),
                ("ACCOUNTID", nextAccount.ReadProperty("NextId")),
                ("ACCOUNTNAME", account),
                ("ADDRESS", "Address"),
                ("PHONE", "123"),
                ("OPBAL", "0"),
                ("DC", "DR"));

            EstateExecute(
                assembly,
                factory,
                "CreateCustomer",
                ("ConnectionString", cs),
                ("CUSTOMERNAME", customer),
                ("ADDRESS", "Address"));

            var item = EstateExecute(
                assembly,
                factory,
                "CreateEstateItem",
                ("ConnectionString", cs),
                ("Id", "0"),
                ("Name", "O'Brien Item"),
                ("Group", group),
                ("Company", company),
                ("Unit", unit),
                ("Tax", tax),
                ("PurchaseRate", "100"),
                ("SaleRate", "200"),
                ("Mrp", "250"),
                ("OpeningStock", "10"),
                ("MinimumQuantity", "0"),
                ("ConversionFactor", "0"));
            int itemId = (int)item.ReadProperty("Id");
            var saleLine = assembly
                .CreateWorkflowModel(
                "CreateSaleInvoice",
                "CreateSaleInvoiceLine",
                itemId,
                "2",
                "200",
                "0",
                "S-1",
                "M-1")
                .ToSingletonArray(
);
            var sale = EstateExecute(
                assembly,
                factory,
                "CreateSaleInvoice",
                ("ConnectionString", cs),
                ("AccountName", account),
                ("Paid", "100"),
                ("Lines", saleLine));
            int saleId = (int)sale.ReadProperty("Id");

            Require((decimal)sale.ReadProperty("Total") == 400m, "Estate invoice amount");

            Require(
                Convert.ToInt32(Scalar("SELECT COUNT(*) FROM SaleDetail WHERE SALEMASTERID=" + saleId)) == 1,
                "Sale detail persisted");

            Require(
                Convert.ToInt32(
                    Scalar(
                    "SELECT SUM(DEBIT)-SUM(CREDIT) FROM LedgerPosting WHERE (VOUCHERTYPE='VAT INVOICE' OR VOUCHERTYPE='VATINVOICE INSTANT PAYMENT') AND VOCHERNO=" + saleId)) == 300,
                "Invoice and payment ledger entries");

            VerifyReport(
                EstateExecute(assembly, factory, "GetSaleInvoiceReport", ("ConnectionString", cs), ("Id", saleId)),
                @"CrystalReport\rptVatInvoice.rpt");

            var purchaseLine = assembly
                .CreateWorkflowModel(
                "CreatePurchaseInvoice",
                "CreatePurchaseInvoiceLine",
                itemId,
                "2",
                "100",
                "0",
                "S-2",
                "M-2")
                .ToSingletonArray(
);

            EstateExecute(
                assembly,
                factory,
                "CreatePurchaseInvoice",
                ("ConnectionString", cs),
                ("AccountName", account),
                ("VendorNumber", "V-1"),
                ("Lines", purchaseLine));

            Require(
                Convert.ToInt32(Scalar("SELECT SUM(INQTY)-SUM(OUTQTY) FROM INVENTORY WHERE ITEMID=" + itemId)) == 10,
                "Invoice stock postings preserve balance");

            var quick = EstateExecute(
                assembly,
                factory,
                "RecordQuickReceipt",
                ("ConnectionString", cs),
                ("AccountName", account),
                ("Amount", "50"),
                ("PaymentMode", "Cash"));

            VerifyReport(
                EstateExecute(
                    assembly,
                    factory,
                    "GetQuickReceiptReport",
                    ("ConnectionString", cs),
                    ("PostingId", quick.ReadProperty("PostingId"))),
                @"CrystalReport\QuickReceipt.rpt");

            EstateExecute(
                assembly,
                factory,
                "RecordQuickPayment",
                ("ConnectionString", cs),
                ("AccountName", account),
                ("Amount", "20"),
                ("PaymentMode", "Cheque"),
                ("ChequeNumber", "O'Brien cheque"));

            var schedules = Array.CreateInstance(
                assembly.GetType(
                    "RealEstateManagementSystem.Features.Plots.PlotSales.CreatePlotSaleInstallment",
                    true),
                2);

            schedules.SetValue(
                assembly.CreateWorkflowModel("CreatePlotSale", "CreatePlotSaleInstallment", 1, DateTime.Today, 400),
                0);

            schedules.SetValue(
                assembly.CreateWorkflowModel(
                    "CreatePlotSale",
                    "CreatePlotSaleInstallment",
                    2,
                    DateTime.Today.AddDays(30),
                    400),
                1);

            var plot = EstateExecute(
                assembly,
                factory,
                "CreatePlotSale",
                ("ConnectionString", cs),
                ("CustomerName", customer),
                ("PlotNumber", "P-1"),
                ("SurveyNumber", "S-1"),
                ("Size", "10"),
                ("Rate", "100"),
                ("Booking", "100"),
                ("Agreement", "100"),
                ("Installments", schedules));
            int plotId = (int)plot.ReadProperty("Id");
            var receipt = EstateExecute(
                assembly,
                factory,
                "RecordPlotReceipt",
                ("ConnectionString", cs),
                ("PlotId", plotId),
                ("InstallmentNumber", 1),
                ("Amount", "400"),
                ("PaymentMode", "Cash"));
            int receiptId = (int)receipt.ReadProperty("Id");

            EstateExecute(
                assembly,
                factory,
                "RecordPlotReceipt",
                ("ConnectionString", cs),
                ("PlotId", plotId),
                ("InstallmentNumber", 2),
                ("Amount", "400"),
                ("PaymentMode", "Cash"));

            Require(
                Convert.ToInt32(Scalar("SELECT BALANCEAMOUNT FROM PlotSell WHERE PLOTSELLID=" + plotId)) == 0,
                "Plot payments settle the balance");

            var excess = assembly.CreateWorkflowService("RecordPlotReceipt", factory).ExecuteWorkflowAction(
                assembly.CreateNamedWorkflowRequest(
                    "RecordPlotReceipt",
                    ("ConnectionString", cs),
                    ("PlotId", plotId),
                    ("InstallmentNumber", 1),
                    ("Amount", "1"),
                    ("PaymentMode", "Cash")));

            Require(excess.ResultFlag("IsValidationError"), "Plot overpayment is rejected");

            EstateExecute(
                assembly,
                factory,
                "UpdatePlotReceipt",
                ("ConnectionString", cs),
                ("Id", receiptId),
                ("PlotId", plotId),
                ("InstallmentNumber", 1),
                ("Amount", "200"),
                ("PaymentMode", "Cash"));

            Require(
                Convert.ToInt32(Scalar("SELECT BALANCEAMOUNT FROM PlotSell WHERE PLOTSELLID=" + plotId)) == 200,
                "Amended receipt rebuilds plot balance");

            Require(
                Convert.ToString(
                    Scalar(
                    "SELECT PAIDSTATUS FROM Installment WHERE PLOTSELLID=" + plotId + " AND INSTALLMENTNO=1")) == "UNPAID",
                "Amended receipt updates installment status");

            VerifyReport(
                EstateExecute(assembly, factory, "GetPlotSaleReport", ("ConnectionString", cs), ("Id", plotId)),
                "rptInvoice.rpt");

            VerifyReport(
                EstateExecute(assembly, factory, "GetPlotReceiptReport", ("ConnectionString", cs), ("Id", receiptId)),
                "rptReceipt.rpt");

            EstateExecute(assembly, factory, "GetEstateStock", ("ConnectionString", cs));

            EstateExecute(assembly, factory, "GetPlotLedger", ("ConnectionString", cs), ("PlotId", plotId));

            EstateExecute(assembly, factory, "GetPlotSales", ("ConnectionString", cs));

            EstateExecute(assembly, factory, "GetPlotReceipts", ("ConnectionString", cs));

            int accountId = Convert.ToInt32(Scalar("SELECT MAX(ACCOUNTID) FROM Account"));

            EstateExecute(assembly, factory, "GetAccountLedger", ("ConnectionString", cs), ("Id", accountId));

            int call = (int)EstateExecute(
                    assembly,
                    factory,
                    "GetNextServiceCallNumber",
                    ("ConnectionString", cs))
                .ReadProperty(
                "Id");

            EstateExecute(
                assembly,
                factory,
                "CreateServiceCall",
                ("ConnectionString", cs),
                ("CALLID", call.ToString()),
                ("ACCOUNTID", accountId.ToString()),
                ("ACCOUNTNAME", account),
                ("ITEMID", itemId.ToString()),
                ("ITEMNAME", "O'Brien Item"),
                ("EMPLOYEEID", accountId.ToString()),
                ("EMPLOYEENAME", account),
                ("PHONE", "123"),
                ("PROBLEM", "O'Brien issue"),
                ("CALLSTATUS", "Open"));

            EstateExecute(assembly, factory, "GetServiceCallsReport", ("ConnectionString", cs));

            var unsupported = assembly.CreateWorkflowService("CreateServiceCall", factory).ExecuteWorkflowAction(
                assembly.CreateNamedWorkflowRequest(
                    "CreateServiceCall",
                    ("ConnectionString", cs),
                    ("CALLID", (call + 1).ToString()),
                    ("ACCOUNTID", accountId.ToString()),
                    ("ITEMID", itemId.ToString()),
                    ("EMPLOYEEID", accountId.ToString()),
                    ("WARANTYSTATUS", "In Warranty")));

            Require(
                unsupported.ResultFlag("IsInvalidData"),
                "Unsupported call fields produce a clear result without changing the schema");

            if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Expiry WHERE Sr=1")) == 0)
                Command("INSERT INTO Expiry(Sr) VALUES(1)");

            Command("UPDATE Expiry SET ExpiryDate=NULL,FirstDay=NULL WHERE Sr=1");

            var license = assembly.CreateWorkflowService("CheckApplicationLicense", factory, TimeProvider.System);
            var licensed = license.ExecuteWorkflowAction(
                assembly.CreateWorkflowModel(
                    "CheckApplicationLicense",
                    "CheckApplicationLicenseRequest",
                    cs));

            Require(
                licensed.ResultFlag("IsSuccess") && (int)licensed.ResultData().ReadProperty("RemainingDays") == 10,
                "Original ten-day trial initialization: " + licensed.ReadProperty("Message"));

            Command("UPDATE Expiry SET ExpiryDate=date('now','localtime') WHERE Sr=1");

            Require(
                license
                    .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                    "CheckApplicationLicense",
                    "CheckApplicationLicenseRequest",
                    cs))
                    .ResultFlag(
                    "IsInvalidData"),
                "Trial expiration stays enforced");

            var files = Activator.CreateInstance(
                assembly.GetType(
                    "RealEstateManagementSystem.Shared.CompanyFiles",
                    true),
                folder);
            var createCompany = assembly.CreateWorkflowService("CreateCompany", factory, files);
            var created = createCompany.ExecuteWorkflowAction(
                assembly.CreateNamedWorkflowRequest(
                    "CreateCompany",
                    ("Name", "Company O'Brien"),
                    ("YearFrom", DateTime.Today),
                    ("YearTo", DateTime.Today.AddYears(1))));

            Require(created.ResultFlag("IsSuccess"), "Company database staging: " + created.ReadProperty("Message"));

            Require(
                File.Exists(Path.Combine(folder, "Company O'Brien", "accountmanagement.db")),
                "Published company file");

            var provider = (IServiceProvider)assembly
                .GetType("RealEstateManagementSystem.Shared.AppServices", true)
                .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
                .GetValue(null);

            foreach (string name in new[]
            {
                "PRODUCTCREATION",
                "Purchase",
                "SALESINVOICEcs",
                "PLOTSELL",
                "RECEIPT",
                "PAYMENT",
                "RECEIPTIT",
                "CALLRECORDER",
                "Ledger",
                "LEDGERAM",
                "SELECTCOMPANY",
                "MAINFORM",
                "GROUP",
                "PRODUCTCOMPANY",
                "UNIT",
                "TAX",
                "SUPPLIER",
                "CUSTOMER",
                "CUSTOMERENTRY",
                "COMPANY"
            }

            )
            {
                using var form = (System.Windows.Forms.Form)provider.GetService(
                    assembly.GetType(
                    "RealEstateManagementSystem." + name,
                    true));

                Require(form != null, "Estate form DI: " + name);
            }
        }
        finally
        {
            string resolved = Path.GetFullPath(folder);

            Require(
                Path.GetDirectoryName(resolved) == Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar)
                    && Path.GetFileName(resolved).StartsWith("EstateFeatureTests-"),
                "Estate test cleanup boundary");

            Directory.Delete(resolved, true);
        }

        #endregion
    }
}
