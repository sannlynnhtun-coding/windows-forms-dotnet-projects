using System.Data;
using System.Data.Common;
using System.Reflection;

internal static partial class FeatureChecks
{
    private static object NamedRequest(Assembly assembly, string feature, params (string Name, object Value)[] entries)
    {
        #region Prepare operation data

        var values = entries.ToDictionary(x => x.Name, x => x.Value, StringComparer.OrdinalIgnoreCase);
        var type = assembly.GetType(assembly.GetName().Name + ".Features." + feature + "." + feature + "Request", true);
        var args = type
            .GetConstructors()
            .Single(c => c.IsPublic)
            .GetParameters()
            .Select(
                p => values.TryGetValue(p.Name, out var value) ? value : p.ParameterType == typeof(string) ? "" : p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : p.ParameterType.IsValueType ? Activator.CreateInstance(
                p.ParameterType) : null)
            .ToArray();

        #endregion

        #region Return operation result

        return Activator.CreateInstance(type, args);

        #endregion
    }

    private static object EstateExecute(
        Assembly assembly,
        object factory,
        string feature,
        params (string Name, object Value)[] entries)
    {
        #region Prepare operation data

        var result = Execute(Service(assembly, feature, factory), NamedRequest(assembly, feature, entries));

        #endregion

        #region Apply operation changes

        Require(Flag(result, "IsSuccess"), feature + ": " + Property(result, "Message"));

        #endregion

        #region Return operation result

        return Data(result);

        #endregion
    }

    private static Array One(object value)
    {
        #region Prepare operation data

        var array = Array.CreateInstance(value.GetType(), 1);

        #endregion

        #region Apply operation changes

        array.SetValue(value, 0);

        #endregion

        #region Return operation result

        return array;

        #endregion
    }

    private static void CheckEstate(Assembly assembly)
    {
        #region Check Estate

        string folder = Path.Combine(Path.GetTempPath(), "EstateFeatureTests-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(folder);

        string database = Path.Combine(folder, "accountmanagement.mdb");
        string source = Path.Combine(Path.GetDirectoryName(assembly.Location), "Data", "accountmanagement.mdb");

        File.Copy(source, database);

        string cs = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + database + ";OLE DB Services=-2";
        var factory = Activator.CreateInstance(
            assembly.GetType(
            "RealEstateManagementSystem.Shared.DatabaseConnections",
            true));

        DbConnection Open()
        {
            #region Prepare operation data

            var connection = (DbConnection)factory.GetType().GetMethod("CreateConnection").Invoke(factory, [cs]);

            #endregion

            #region Apply operation changes

            connection.Open();

            #endregion

            #region Return operation result

            return connection;

            #endregion
        }

        object Scalar(string sql)
        {
            #region Prepare operation data

            using var connection = Open();
            using var command = connection.CreateCommand();

            #endregion

            #region Apply operation changes

            command.CommandText = sql;

            #endregion

            #region Return operation result

            return command.ExecuteScalar();

            #endregion
        }

        void Command(string sql)
        {
            #region Prepare operation data

            using var connection = Open();
            using var command = connection.CreateCommand();

            #endregion

            #region Apply operation changes

            command.CommandText = sql;

            command.ExecuteNonQuery();

            #endregion
        }

        void VerifyReport(object response, string template)
        {
            #region Prepare operation data

            var data = (DataSet)Property(response, "Data");
            string xml = Path.Combine(folder, Path.GetFileNameWithoutExtension(template) + ".xml");

            #endregion

            #region Apply operation changes

            data.WriteXml(xml, XmlWriteMode.WriteSchema);

            #endregion

            #region Prepare operation data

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

            #region Prepare operation data

            using var process = System.Diagnostics.Process.Start(start);

            #endregion

            #region Process conditional steps

            if (!process.WaitForExit(15000))
            {
                process.Kill(true);

                throw new InvalidOperationException("Report verification timeout: " + template);
            }

            #endregion

            #region Apply operation changes

            Require(process.ExitCode == 0, "Populated report " + template + ": " + process.StandardError.ReadToEnd());

            Console.WriteLine("PASS populated Crystal report " + template);

            #endregion
        }

        try
        {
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
                    (spec.Item2, Property(editor, "NextId")),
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
                ("ACCOUNTID", Property(nextAccount, "NextId")),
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
            int itemId = (int)Property(item, "Id");
            var saleLine = One(
                Model(
                assembly,
                "CreateSaleInvoice",
                "CreateSaleInvoiceLine",
                itemId,
                "2",
                "200",
                "0",
                "S-1",
                "M-1"));
            var sale = EstateExecute(
                assembly,
                factory,
                "CreateSaleInvoice",
                ("ConnectionString", cs),
                ("AccountName", account),
                ("Paid", "100"),
                ("Lines", saleLine));
            int saleId = (int)Property(sale, "Id");

            Require((decimal)Property(sale, "Total") == 400m, "Estate invoice amount");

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

            var purchaseLine = One(
                Model(
                assembly,
                "CreatePurchaseInvoice",
                "CreatePurchaseInvoiceLine",
                itemId,
                "2",
                "100",
                "0",
                "S-2",
                "M-2"));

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
                    ("PostingId", Property(quick, "PostingId"))),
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
                    "RealEstateManagementSystem.Features.CreatePlotSale.CreatePlotSaleInstallment",
                    true),
                2);

            schedules.SetValue(
                Model(assembly, "CreatePlotSale", "CreatePlotSaleInstallment", 1, DateTime.Today, 400),
                0);

            schedules.SetValue(
                Model(
                    assembly,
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
            int plotId = (int)Property(plot, "Id");
            var receipt = EstateExecute(
                assembly,
                factory,
                "RecordPlotReceipt",
                ("ConnectionString", cs),
                ("PlotId", plotId),
                ("InstallmentNumber", 1),
                ("Amount", "400"),
                ("PaymentMode", "Cash"));
            int receiptId = (int)Property(receipt, "Id");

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

            var excess = Execute(
                Service(assembly, "RecordPlotReceipt", factory),
                NamedRequest(
                    assembly,
                    "RecordPlotReceipt",
                    ("ConnectionString", cs),
                    ("PlotId", plotId),
                    ("InstallmentNumber", 1),
                    ("Amount", "1"),
                    ("PaymentMode", "Cash")));

            Require(Flag(excess, "IsValidationError"), "Plot overpayment is rejected");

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

            int call = (int)Property(
                EstateExecute(
                    assembly,
                    factory,
                    "GetNextServiceCallNumber",
                    ("ConnectionString", cs)),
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

            var unsupported = Execute(
                Service(assembly, "CreateServiceCall", factory),
                NamedRequest(
                    assembly,
                    "CreateServiceCall",
                    ("ConnectionString", cs),
                    ("CALLID", (call + 1).ToString()),
                    ("ACCOUNTID", accountId.ToString()),
                    ("ITEMID", itemId.ToString()),
                    ("EMPLOYEEID", accountId.ToString()),
                    ("WARANTYSTATUS", "In Warranty")));

            Require(
                Flag(unsupported, "IsInvalidData"),
                "Unsupported call fields produce a clear result without changing the schema");

            if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Expiry WHERE Sr=1")) == 0)
                Command("INSERT INTO Expiry(Sr) VALUES(1)");

            Command("UPDATE Expiry SET ExpiryDate=NULL,FirstDay=NULL WHERE Sr=1");

            var license = Service(assembly, "CheckApplicationLicense", factory, TimeProvider.System);
            var licensed = Execute(
                license,
                Model(
                    assembly,
                    "CheckApplicationLicense",
                    "CheckApplicationLicenseRequest",
                    cs));

            Require(
                Flag(licensed, "IsSuccess") && (int)Property(Data(licensed), "RemainingDays") == 10,
                "Original ten-day trial initialization: " + Property(licensed, "Message"));

            Command("UPDATE Expiry SET ExpiryDate=Date() WHERE Sr=1");

            Require(
                Flag(
                    Execute(license, Model(assembly, "CheckApplicationLicense", "CheckApplicationLicenseRequest", cs)),
                    "IsInvalidData"),
                "Trial expiration stays enforced");

            var files = Activator.CreateInstance(
                assembly.GetType(
                    "RealEstateManagementSystem.Shared.CompanyFiles",
                    true),
                folder);
            var createCompany = Service(assembly, "CreateCompany", factory, files);
            var created = Execute(
                createCompany,
                NamedRequest(
                    assembly,
                    "CreateCompany",
                    ("Name", "Company O'Brien"),
                    ("YearFrom", DateTime.Today),
                    ("YearTo", DateTime.Today.AddYears(1))));

            Require(Flag(created, "IsSuccess"), "Company database staging: " + Property(created, "Message"));

            Require(
                File.Exists(Path.Combine(folder, "Company O'Brien", "accountmanagement.mdb")),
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
