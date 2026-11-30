using Shared;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

internal static partial class FeatureChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Configure culture info

        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

        CheckReceiverHelpers(assembly);

        #endregion

        #region Prepare app

        string app = assembly.GetName().Name;
        var resultType = assembly.GetType(app + ".Shared.Result`1", true).MakeGenericType(typeof(string));

        #endregion

        #region Process items

        foreach (var pair in new[]
        {
            ("ValidationError", "IsValidationError"),
            ("SystemError", "IsSystemError"),
            ("Error", "IsDataError"),
            ("NotFoundError", "IsNotFound"),
            ("DuplicateRecordError", "IsDuplicateRecord"),
            ("InvalidDataError", "IsInvalidData"),
            ("BadRequestError", "IsBadRequest")
        }

        )
        {
            var result = resultType.GetMethod(pair.Item1).Invoke(null, ["message", null]);

            Require(
                result.ResultFlag(pair.Item2) && result.ResultFlag("IsError") && !result.ResultFlag("IsSuccess"),
                pair.Item1);
        }

        #endregion

        #region Apply operation changes

        Require(
            resultType.GetMethod("Success").Invoke(null, ["data", "message"]).ResultFlag("IsSuccess"),
            "Success result");

        #endregion

        #region Process items

        foreach (var service in assembly.GetTypes().Where(
            t => (t.Namespace?.StartsWith(app + ".Features.") == true
                || t.Namespace?.StartsWith(app + ".Shared.") == true)
            && t.Name.EndsWith("Service")))
        {
            foreach (var constructor in service.GetConstructors())
                Require(
                    constructor.GetParameters().All(
                        p => !p.ParameterType.Name.EndsWith("Service")
                        && !typeof(System.Windows.Forms.Control).IsAssignableFrom(p.ParameterType)),
                    "Feature dependency boundary: " + service.Name);

            foreach (var method in service.GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Require(
                    method.ReturnType.IsGenericType
                        && method.ReturnType.GetGenericTypeDefinition().FullName == app + ".Shared.Result`1",
                    "Result contract: " + service.Name);

                Require(
                    method.ReturnType.GetGenericArguments()[0].Namespace == service.Namespace,
                    "Response belongs to its feature: " + service.Name);
            }

            var operation = service
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Single();
            string feature = operation.Name;

            Require(
                service.Name == service.Namespace.Split('.').Last() + feature + "Service",
                "Workflow action service name: " + service.Name);

            Require(
                operation.GetParameters()[0].ParameterType.Name == feature + "Request",
                "Action method matches its request: " + service.Name);

            foreach (string suffix in new[]
            {
                "Request",
                "Response"
            }

            )
            {
                var model = assembly.GetType(service.Namespace + "." + feature + suffix, true);

                Require(model.IsSealed, "Sealed feature model: " + model.Name);

                foreach (var property in model.GetProperties(BindingFlags.Instance | BindingFlags.Public))
                    Require(
                        property.SetMethod is null
                            || property.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(
                                typeof(System.Runtime.CompilerServices.IsExternalInit)),
                        "Immutable feature model: " + model.Name + "." + property.Name);
            }
        }

        #endregion

        #region Process conditional steps

        if (app == "MemberManagementSystem")
            CheckMembers(assembly);
        else if (app == "BillingSystem")
            CheckBilling(assembly);
        else if (app == "PizzaOrderingSystem")
            CheckPizza(assembly);
        else if (app == "RealEstateManagementSystem")
        {
            CheckAuthentication(assembly, app);

            CheckEstate(assembly);
        }
        else if (app == "EnrollmentSystem")
        {
            CheckAuthentication(assembly, app);

            CheckEnrollment(assembly);
        }
        else if (app == "BakeryInventorySystem")
        {
            CheckAuthentication(assembly, app);

            CheckBakery(assembly);

            CheckBakeryDatabase(assembly);
        }
        else if (app == "HumanResourceManagementSystem")
        {
            CheckAuthentication(assembly, app);

            CheckHumanResources(assembly);
        }
        else if (app == "InventorySystem")
        {
            CheckAuthentication(assembly, app);

            CheckInventory(assembly);
        }
        else if (app == "PayrollSystem")
        {
            CheckAuthentication(assembly, app);

            CheckPayroll(assembly);
        }
        else if (app is "SchoolLibrarySystem" or "LibraryManagementSystem")
        {
            CheckAuthentication(assembly, app);

            CheckLibrary(assembly);
        }
        else if (app == "LeaveManagementSystem")
        {
            CheckAuthentication(assembly, app);

            CheckLeave(assembly);
        }
        else if (app == "CafePointOfSaleSystem")
        {
            CheckAuthentication(assembly, app);

            CheckCafe(assembly);
        }
        else if (app == "BusinessPracticeSystem")
            Require(
                !WorkflowOwnership.Actions.ContainsKey((app, "AuthenticateUser")),
                "Local practice profile has no invented authentication workflow");
        else
            CheckAuthentication(assembly, app);

        #endregion

        #region Write line

        Console.WriteLine("PASS feature contracts and behavior " + app);

        #endregion
    }

    private static void Require(bool condition, string message)
    {
        #region Require

        if (!condition)
            throw new InvalidOperationException(message);

        #endregion
    }

    private static void CheckEnrollment(Assembly assembly)
    {
        #region Prepare connection

        var connection = new ScriptedConnection();
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "EnrollmentSystem.Shared.IDatabaseConnections",
                true),
            () => connection);

        #endregion

        #region Configure connection

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT IDNO") ? "7" : sql.StartsWith(
            "SELECT COUNT(*) FROM tblsection") ? 1 : sql.StartsWith(
            "SELECT COUNT(*) FROM schoolyr") ? 0 : sql.StartsWith(
            "INSERT INTO schoolyr") ? 99L : 1;

        #endregion

        #region Prepare enroll

        var enroll = assembly.CreateWorkflowService("EnrollStudent", factory);
        var request = assembly.CreateWorkflowModel(
            "EnrollStudent",
            "EnrollStudentRequest",
            "7",
            "Grade 1",
            "A",
            "2026-2027");

        #endregion

        #region Apply operation changes

        Require(
            enroll.ExecuteWorkflowAction(request).ResultFlag("IsSuccess") && connection.Committed,
            "Enrollment commits all writes");

        Require(
            connection.Calls.Single(c => c.Sql.StartsWith("INSERT INTO grades")).Parameters.Values.Contains(99L),
            "Grades use only the newly created school-year key");

        connection.Committed = false;
        connection.RolledBack = false;

        connection.Calls.Clear();

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT IDNO") ? "7" : sql.StartsWith(
            "SELECT COUNT(*)") ? 1 : throw new InvalidOperationException(
            "Duplicate enrollment must not write");

        Require(
            enroll.ExecuteWorkflowAction(request).ResultFlag("IsDuplicateRecord") && !connection.Committed
                && connection.RolledBack,
            "Duplicate enrollment rolls back");

        connection.Calls.Clear();

        connection.Committed = false;
        connection.RolledBack = false;
        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT (Autonumber || EndValue)") ? "0001" : sql.StartsWith(
            "INSERT INTO tblrequirements") ? throw new DataException(
            "Injected requirements failure") : 1;

        #endregion

        #region Prepare create

        var create = assembly.CreateWorkflowService("CreateStudent", factory, TimeProvider.System);
        var student = assembly.CreateWorkflowModel(
            "CreateStudent",
            "CreateStudentRequest",
            DateTime.Today.Year + "0001",
            "O'Brien",
            "Student",
            "M",
            "MALE",
            new DateTime(2018, 1, 2),
            "Town",
            "Address",
            "Guardian",
            "Address",
            "123456",
            "School",
            "120",
            "25",
            true,
            true,
            false,
            false);

        #endregion

        #region Apply operation changes

        Require(
            create.ExecuteWorkflowAction(student).ResultFlag("IsSystemError") && connection.RolledBack
                && !connection.Committed,
            "Registration rolls back student and requirements together");

        Require(connection.Calls.All(c => !c.Sql.Contains("O'Brien")), "Student name is parameterized");

        #endregion

        #region Prepare provider

        var provider = (IServiceProvider)assembly
            .GetType("EnrollmentSystem.Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        #endregion

        #region Process items

        foreach (string name in new[]
        {
            "frmAddStudent",
            "frmListofStudents",
            "frmSubjects",
            "frmListofSubject",
            "frmLevel",
            "frmSection",
            "frmSy",
            "frmEnrollStudents",
            "frmEnrolledStudents",
            "frmUser",
            "frmReports",
            "Form1"
        }

        )
        {
            using var form = (System.Windows.Forms.Form)provider.GetService(
                assembly.GetType(
                "EnrollmentSystem." + name,
                true));

            Require(form != null, "Enrollment form DI: " + name);
        }

        #endregion
    }

    private static void CheckBakery(Assembly assembly)
    {
        #region Prepare total

        var total = assembly.CreateWorkflowService("CalculateStockTotal").ExecuteWorkflowAction(
            assembly.CreateWorkflowModel("CalculateStockTotal", "CalculateStockTotalRequest", "2.50", "3", "10"));

        #endregion

        #region Apply operation changes

        Require(
            total.ResultFlag("IsSuccess") && (decimal)total.ResultData().ReadProperty("Total") == 7.5m
                && (int)total.ResultData().ReadProperty("Remaining") == 7,
            "Bakery stock arithmetic");

        #endregion

        #region Prepare connection

        var connection = new ScriptedConnection();
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "BakeryInventorySystem.Shared.IDatabaseConnections",
                true),
            () => connection);

        #endregion

        #region Configure connection

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT (STARTNUM") ? "1001" : sql.StartsWith(
            "SELECT PROPRICE") ? 2.50m : 1;

        #endregion

        #region Prepare request

        var request = assembly.CreateWorkflowModel(
            "IssueStock",
            "IssueStockRequest",
            "O'Brien",
            "3",
            DateTime.Today,
            "Piece");

        #endregion

        #region Apply operation changes

        Require(
            assembly.CreateWorkflowService("IssueStock", factory).ExecuteWorkflowAction(request).ResultFlag("IsSuccess")
                && connection.Committed,
            "Bakery stock transaction");

        #endregion

        #region Prepare insert

        var insert = connection.Calls.Single(c => c.Sql.StartsWith("INSERT INTO tblStockOut"));

        #endregion

        #region Apply operation changes

        Require(
            !insert.Sql.Contains("O'Brien") && insert.Sql.Contains("@code") && insert.Parameters.Values.Contains("O'Brien")
                && insert.Parameters.Values.Contains(7.5m),
            "Dapper named parameters and total");

        connection.Committed = false;
        connection.RolledBack = false;
        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT (STARTNUM") ? "1002" : sql.StartsWith(
            "SELECT PROPRICE") ? 2.50m : sql.StartsWith(
            "UPDATE tblProductInfo") ? 0 : 1;

        Require(
            assembly.CreateWorkflowService("IssueStock", factory).ExecuteWorkflowAction(request).ResultFlag(
                "IsValidationError")
                && !connection.Committed
                && connection.RolledBack,
            "Insufficient bakery stock rolls back counter and writes");

        connection.Calls.Clear();

        connection.Respond = (sql, parameters) => new DataTable();

        #endregion

        #region Prepare report

        var report = assembly.CreateWorkflowService("GetStockReceiptReport", factory).ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
                "GetStockReceiptReport",
                "GetStockReceiptReportRequest",
                "Today",
                "Bread",
                "O'Brien",
                DateTime.Today,
                DateTime.Today));

        #endregion

        #region Apply operation changes

        Require(report.ResultFlag("IsSuccess"), "Bakery report result");

        Require(
            connection.Calls.Single().Parameters.Values.Count(v => Equals(v, "%O'Brien%")) == 1,
            "Repeated Dapper placeholders share a named parameter");

        #endregion
    }

    private static void CheckHumanResources(Assembly assembly)
    {
        #region Prepare total

        var total = assembly.CreateWorkflowService("CalculatePayment").ExecuteWorkflowAction(
            assembly.CreateWorkflowModel("CalculatePayment", "CalculatePaymentRequest", "1000", "200", "50"));

        #endregion

        #region Apply operation changes

        Require(
            total.ResultFlag("IsSuccess") && (decimal)total.ResultData().ReadProperty("Total") == 1250m,
            "HR salary components");

        Require(
            assembly
                .CreateWorkflowService("CalculatePayment")
                .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel("CalculatePayment", "CalculatePaymentRequest", "bad", "200", "50"))
                .ResultFlag(
                "IsValidationError"),
            "Invalid salary input");

        #endregion

        #region Prepare connection

        var connection = new ScriptedConnection
        {
            Respond = (sql, parameters) => 1
        };
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "HumanResourceManagementSystem.Shared.IDatabaseConnections",
                true),
            () => connection);
        var requestType = assembly.GetType(
            "HumanResourceManagementSystem.Features.Payroll.Payments.CreatePaymentRequest",
            true);
        var values = requestType
            .GetConstructors()
            .Single(c => c.IsPublic)
            .GetParameters()
            .Select(
                p => p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : p.Name == "BASICSAL" ? "1000" : p.Name == "INCENTIVES" ? "200" : p.Name == "APPRISAL" ? "50" : "O'Brien")
            .ToArray();

        #endregion

        #region Apply operation changes

        Require(
            assembly
                .CreateWorkflowService("CreatePayment", factory)
                .ExecuteWorkflowAction(
                Activator.CreateInstance(
                requestType,
                values))
                .ResultFlag(
                "IsSuccess"),
            "HR payment write");

        Require(
            connection.Calls.Single().Parameters.Values.Contains(1250m)
                && !connection.Calls.Single().Sql.Contains("O'Brien"),
            "Salary recomputed and text parameterized");

        #endregion

        #region Prepare provider

        var provider = (IServiceProvider)assembly
            .GetType("HumanResourceManagementSystem.Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        #endregion

        #region Process items

        foreach (string name in new[]
        {
            "Employee_Details",
            "DepartmentDetails",
            "Attendance_Details",
            "JobHistoryDetails",
            "Leave_Details",
            "Payment_Details",
            "Users"
        }

        )
        {
            using var form = (System.Windows.Forms.Form)provider.GetService(
                assembly.GetType(
                "HumanResourceManagementSystem." + name,
                true));

            Require(form != null, "HR form DI: " + name);
        }

        #endregion
    }

    private static void CheckInventory(Assembly assembly)
    {
        #region Check Inventory

        var connection = new ScriptedConnection();
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "InventorySystem.Shared.IDatabaseConnections",
                true),
            () => connection);

        DataTable Stock(int quantity)
        {
            #region Prepare table

            var table = new DataTable();

            #endregion

            #region Add

            table.Columns.Add("PRICE", typeof(decimal));
            table.Columns.Add("QTY", typeof(int));

            table.Rows.Add(12.50m, quantity);

            #endregion

            #region Return operation result

            return table;

            #endregion
        }

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT COUNT") ? 1 : sql.StartsWith("SELECT STRT ||") ? "OUT0001" : sql.StartsWith(
            "SELECT PRICE") ? Stock(
            5) : 1;

        var line = assembly.CreateWorkflowModel("IssueStock", "IssueStockLine", "I-1", 2);
        var lines = Array.CreateInstance(line.GetType(), 1);

        lines.SetValue(line, 0);

        var request = assembly.CreateWorkflowModel("IssueStock", "IssueStockRequest", "O'Brien", lines);
        var issue = assembly.CreateWorkflowService("IssueStock", factory, TimeProvider.System);

        Require(
            issue.ExecuteWorkflowAction(request).ResultFlag("IsSuccess") && connection.Committed,
            "Stock issue commits all writes");

        Require(
            connection.Calls.All(c => !c.Sql.Contains("O'Brien"))
                && connection.Calls.Any(c => c.Parameters.Values.Contains("O'Brien")),
            "Customer input is bound, not SQL");

        Require(
            connection.Calls.Any(
                c => c.Sql.StartsWith("INSERT INTO tblstock_in_out")
                && (decimal)c.Parameters["total"] == 25m),
            "Authoritative stock price");

        connection.Committed = false;
        connection.RolledBack = false;

        connection.Calls.Clear();

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT COUNT") ? 1 : sql.StartsWith("SELECT STRT ||") ? "OUT0002" : sql.StartsWith(
            "SELECT PRICE") ? Stock(
            1) : 1;

        Require(
            issue.ExecuteWorkflowAction(request).ResultFlag("IsValidationError") && !connection.Committed
                && connection.RolledBack,
            "Insufficient stock rolls back");

        Require(
            connection.Calls.All(c => !c.Sql.StartsWith("INSERT") && !c.Sql.StartsWith("UPDATE")),
            "No partial issue on insufficient stock");

        connection.Calls.Clear();

        connection.RolledBack = false;

        var returnLine = assembly.CreateWorkflowModel("ReturnStock", "ReturnStockLine", "17", 2);
        var returns = Array.CreateInstance(returnLine.GetType(), 1);

        returns.SetValue(returnLine, 0);

        connection.Respond = (sql, parameters) =>
        {
            if (sql.StartsWith("SELECT STRT ||"))
                return "RET0001";

            if (sql.StartsWith("SELECT ITEMID"))
            {
                var table = new DataTable();

                table.Columns.Add("ITEMID");
                table.Columns.Add("QTY", typeof(int));
                table.Columns.Add("TOTALPRICE", typeof(decimal));
                table.Columns.Add("SUPLIERCUSTOMERID");

                table.Rows.Add("I-1", 4, 50m, "O'Brien");

                return table;
            }

            return 1;
        };

        var returned = assembly.CreateWorkflowService("ReturnStock", factory, TimeProvider.System).ExecuteWorkflowAction(
            assembly.CreateWorkflowModel("ReturnStock", "ReturnStockRequest", "OUT0001", returns));

        Require(returned.ResultFlag("IsSuccess") && connection.Committed, "Return commits atomically");

        Require(
            connection.Calls.Any(
                c => c.Sql.StartsWith("INSERT INTO tblstock_return")
                && (decimal)c.Parameters["total"] == 25m),
            "Return uses outstanding transaction price");

        #endregion
    }

    private static void CheckLeave(Assembly assembly)
    {
        #region Prepare rules

        var rules = assembly.GetType("LeaveManagementSystem.Shared.LeaveRules", true);
        var duration = rules.GetMethod("Duration", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        DateTime start = new(2026, 1, 31), end = new(2026, 2, 1);
        var result = duration.Invoke(null, [start, end]);

        #endregion

        #region Apply operation changes

        Require(
            result.ResultFlag("IsSuccess") && (decimal)result.ResultData() == 0.5m,
            "Leave half-day policy across month boundary");

        Require(
            duration.Invoke(null, [end, start]).ResultFlag("IsValidationError"),
            "Reverse leave dates cannot credit leave");

        #endregion

        #region Prepare adult

        var adult = rules.GetMethod("Adult", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        #endregion

        #region Apply operation changes

        Require(
            !(bool)adult.Invoke(null, [new DateTime(2008, 11, 23), new DateTime(2026, 11, 22)]),
            "Employee must reach eighteenth birthday");

        #endregion

        #region Prepare provider

        var provider = (IServiceProvider)assembly
            .GetType("LeaveManagementSystem.Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        #endregion

        #region Process items

        foreach (string name in new[]
        {
            "ApplyLeave",
            "CreateEmployee",
            "CreateUser"
        }

        )
        {
            var request = assembly.WorkflowModelType(name, name + "Request");
            var args = request
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(
                    p => p.ParameterType == typeof(string) ? (object)"" : p.ParameterType == typeof(DateTime) ? DateTime.Today : Activator.CreateInstance(
                    p.ParameterType))
                .ToArray();
            var service = provider.GetService(
                assembly.WorkflowServiceType(name));

            Require(
                service.ExecuteWorkflowAction(Activator.CreateInstance(request, args)).ResultFlag("IsValidationError"),
                name + " validates before database I/O");
        }

        foreach (string name in new[]
        {
            "frmMaintenance",
            "frmHistory",
            "frmApplyLeave",
            "frmEmployee",
            "frmListofEmployee",
            "frmReports",
            "frmUser",
            "Form1"
        }

        )
        {
            using var form = (System.Windows.Forms.Form)provider.GetService(
                assembly.GetType(
                "LeaveManagementSystem." + name,
                true));

            Require(form != null, "Leave form DI: " + name);
        }

        #endregion
    }

    private static void CheckMembers(Assembly assembly)
    {
        #region Prepare folder

        string folder = Path.Combine(Path.GetTempPath(), "MemberFeatureTests-" + Guid.NewGuid().ToString("N"));

        #endregion

        #region Create directory

        Directory.CreateDirectory(folder);

        #endregion

        #region Execute operation and handle failures

        try
        {
            var database = Activator.CreateInstance(
                assembly.GetType(
                    "MemberManagementSystem.Shared.MemberDatabase",
                    true),
                Path.Combine(
                    folder,
                    "members.db"));
            var initialize = assembly.CreateWorkflowService("InitializeMemberDatabase", database);

            Require(
                initialize
                    .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                    "InitializeMemberDatabase",
                    "InitializeMemberDatabaseRequest"))
                    .ResultFlag(
                    "IsSuccess"),
                "Initialize members");

            var create = assembly.CreateWorkflowService("CreateMember", database);

            Require(
                create
                    .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                    "CreateMember",
                    "CreateMemberRequest",
                    "",
                    "",
                    "",
                    "",
                    ""))
                    .ResultFlag(
                    "IsValidationError"),
                "Required member fields");

            var created = create.ExecuteWorkflowAction(
                assembly.CreateWorkflowModel(
                    "CreateMember",
                    "CreateMemberRequest",
                    "O'Brien",
                    "Member",
                    "Address",
                    "30",
                    "Female"));

            Require(created.ResultFlag("IsSuccess"), "Create member with apostrophe");

            long id = (long)created.ResultData().ReadProperty("Id");
            var get = assembly.CreateWorkflowService("GetMembers", database);
            var listed = get.ExecuteWorkflowAction(assembly.CreateWorkflowModel("GetMembers", "GetMembersRequest"));
            var members = ((IEnumerable)listed.ResultData().ReadProperty("Members")).Cast<object>().ToList();

            Require(members.Count == 1 && (string)members[0].ReadProperty("Firstname") == "O'Brien", "List members");

            var update = assembly.CreateWorkflowService("UpdateMember", database);

            Require(
                update
                    .ExecuteWorkflowAction(
                        assembly.CreateWorkflowModel(
                            "UpdateMember",
                            "UpdateMemberRequest",
                            id,
                            "Updated",
                            "Member",
                            "Address",
                            "31",
                            "Female"))
                    .ResultFlag(
                    "IsSuccess"),
                "Update member");

            Require(
                update
                    .ExecuteWorkflowAction(
                        assembly.CreateWorkflowModel(
                            "UpdateMember",
                            "UpdateMemberRequest",
                            id + 100,
                            "Absent",
                            "Member",
                            "Address",
                            "31",
                            "Female"))
                    .ResultFlag(
                    "IsNotFound"),
                "Missing update result");

            var delete = assembly.CreateWorkflowService("DeleteMember", database);

            Require(
                delete
                    .ExecuteWorkflowAction(assembly.CreateWorkflowModel("DeleteMember", "DeleteMemberRequest", id))
                    .ResultFlag(
                    "IsSuccess"),
                "Delete member");

            Require(
                delete
                    .ExecuteWorkflowAction(assembly.CreateWorkflowModel("DeleteMember", "DeleteMemberRequest", id))
                    .ResultFlag(
                    "IsNotFound"),
                "Repeated delete result");

            Require(
                delete
                    .ExecuteWorkflowAction(assembly.CreateWorkflowModel("DeleteMember", "DeleteMemberRequest", 0L))
                    .ResultFlag(
                    "IsInvalidData"),
                "Invalid member selection");
        }
        finally
        {
            string resolved = Path.GetFullPath(folder);

            Require(
                Path.GetDirectoryName(resolved) == Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar)
                    && Path.GetFileName(resolved).StartsWith("MemberFeatureTests-"),
                "Temporary cleanup boundary");

            Directory.Delete(resolved, true);
        }

        #endregion
    }

    private static void CheckBilling(Assembly assembly)
    {
        #region Prepare service

        var path = Path.Combine(Path.GetTempPath(), "BillingSystemValidation", Guid.NewGuid() + ".db");
        var catalogType = assembly.GetType("BillingSystem.Shared.BillingPriceCatalog", throwOnError: true);
        var catalog = Activator.CreateInstance(catalogType, path, null, null);
        var service = assembly.CreateWorkflowService("CalculateBill", catalog);
        object[] args = Enumerable.Repeat<object>("0", 17).ToArray();

        #endregion

        #region Configure args[0]

        args[0] = "1";

        args[8] = "1";

        args[16] = "2.50";

        #endregion

        #region Prepare result

        var result = service.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
            "CalculateBill",
            "CalculateBillRequest",
            args));

        #endregion

        #region Apply operation changes

        Require(
            result.ResultFlag("IsSuccess") && (decimal)result.ResultData().ReadProperty("SubTotal") == 5m
                && (decimal)result.ResultData().ReadProperty("Tax") == 0.0225m
                && (decimal)result.ResultData().ReadProperty("Total") == 5.0225m,
            "Bill prices and original tax rate");

        args[16] = "$2.50";

        Require(
            service
                .ExecuteWorkflowAction(assembly.CreateWorkflowModel("CalculateBill", "CalculateBillRequest", args))
                .ResultFlag(
                "IsSuccess"),
            "Recalculate formatted service charge");

        args[0] = "bad";

        Require(
            service
                .ExecuteWorkflowAction(assembly.CreateWorkflowModel("CalculateBill", "CalculateBillRequest", args))
                .ResultFlag(
                "IsValidationError"),
            "Invalid bill quantity");

        args[0] = decimal.MaxValue.ToString(CultureInfo.InvariantCulture);

        Require(
            service
                .ExecuteWorkflowAction(assembly.CreateWorkflowModel("CalculateBill", "CalculateBillRequest", args))
                .ResultFlag(
                "IsValidationError"),
            "Bill overflow returns a result");

        #endregion
    }

    private static void CheckPizza(Assembly assembly)
    {
        #region Prepare drink

        var drink = assembly.CreateWorkflowModel("QuotePizzaOrder", "QuotePizzaOrderDrink", "Coke - Can", "2");
        var drinks = Array.CreateInstance(drink.GetType(), 1);

        #endregion

        #region Set value

        drinks.SetValue(drink, 0);

        #endregion

        #region Prepare existing type

        var existingType = assembly.GetType(
            "PizzaOrderingSystem.Features.Ordering.PizzaOrders.QuotePizzaOrderExistingLine",
            true);
        var request = assembly.CreateWorkflowModel(
            "QuotePizzaOrder",
            "QuotePizzaOrderRequest",
            0,
            "Normal Crust",
            new[] { "  Pepperoni Toppings" },
            drinks,
            new[] { "Chicken Wings" },
            Array.CreateInstance(existingType, 0));
        var path = Path.Combine(Path.GetTempPath(), "PizzaOrderingSystemValidation", Guid.NewGuid() + ".db");
        var catalogType = assembly.GetType("PizzaOrderingSystem.Shared.PizzaMenuCatalog", throwOnError: true);
        var catalog = Activator.CreateInstance(catalogType, path, null, null);
        var quoteService = assembly.CreateWorkflowService("QuotePizzaOrder", catalog);
        var quote = quoteService.ExecuteWorkflowAction(request);

        #endregion

        #region Apply operation changes

        Require(
            quote.ResultFlag("IsSuccess") && (decimal)quote.ResultData().ReadProperty("SubTotal") == 10.65m
                && (decimal)quote.ResultData().ReadProperty("Tax") == 1.3845m,
            "Pizza catalog and tax");

        #endregion

        #region Prepare extreme

        var extreme = assembly.CreateWorkflowModel(
            "QuotePizzaOrder",
            "QuotePizzaOrderExistingLine",
            "Extreme",
            "1",
            decimal.MaxValue.ToString(CultureInfo.InvariantCulture));
        var extremeRequest = assembly.CreateWorkflowModel(
            "QuotePizzaOrder",
            "QuotePizzaOrderRequest",
            null,
            null,
            Array.Empty<string>(),
            Array.CreateInstance(drink.GetType(), 0),
            Array.Empty<string>(),
            extreme.ToSingletonArray());

        #endregion

        #region Apply operation changes

        Require(
            quoteService.ExecuteWorkflowAction(extremeRequest).ResultFlag(
                "IsValidationError"),
            "Pizza overflow returns a result");

        #endregion

        #region Prepare payment

        var payment = assembly.CreateWorkflowService("TakePizzaPayment");
        var insufficient = payment.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
                "TakePizzaPayment",
                "TakePizzaPaymentRequest",
                "First",
                "Last",
                "Address",
                "Postal",
                "Cash",
                "$10.00",
                "5"));

        #endregion

        #region Apply operation changes

        Require(
            insufficient.ResultFlag("IsValidationError")
                && (decimal)insufficient.ResultData().ReadProperty("Change") == -5m,
            "Insufficient payment");

        #endregion

        #region Prepare paid

        var paid = payment.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
                "TakePizzaPayment",
                "TakePizzaPaymentRequest",
                "First",
                "Last",
                "Address",
                "Postal",
                "Cash",
                "$10.00",
                "20"));

        #endregion

        #region Apply operation changes

        Require(
            paid.ResultFlag("IsSuccess") && (decimal)paid.ResultData().ReadProperty("Change") == 10m,
            "Payment change");

        #endregion
    }

    private static void CheckAuthentication(Assembly assembly, string app)
    {
        #region Prepare request type

        var requestType = assembly.WorkflowModelType("AuthenticateUser", "AuthenticateUserRequest");
        var emptyArgs = requestType
            .GetConstructors()
            .Single(c => c.IsPublic)
            .GetParameters()
            .Select(p => (object)"")
            .ToArray();
        var provider = (IServiceProvider)assembly
            .GetType(app + ".Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);
        var type = assembly.WorkflowServiceType("AuthenticateUser");
        var service = provider.GetService(type);

        #endregion

        #region Apply operation changes

        Require(
            service.ExecuteWorkflowAction(Activator.CreateInstance(requestType, emptyArgs)).ResultFlag(
                "IsValidationError"),
            "Authentication input validation");

        #endregion

        #region Process conditional steps

        if (app != "CafePointOfSaleSystem")
        {
            var connection = new ScriptedConnection();
            var contract = assembly.GetType(app + ".Shared.IDatabaseConnections", true);
            var factory = ConnectionFactoryProxy.Create(contract, () => connection);

            service = assembly.CreateWorkflowService("AuthenticateUser", factory);

            var args = emptyArgs
                .Select(
                    (value, index) => (object)(index == 0 ? "O'Brien" : index == 1 ? "CaseSensitivePassword" : "unused"))
                .ToArray();
            DataTable users = new();

            users.Columns.Add("Username");
            users.Columns.Add("Password");

            users.Rows.Add("O'Brien", app == "HumanResourceManagementSystem" ? "CaseSensitivePassword" : "Role");

            connection.Respond = (sql, parameters) => users;

            Require(
                service.ExecuteWorkflowAction(Activator.CreateInstance(requestType, args)).ResultFlag("IsSuccess"),
                "Authentication accepts a matching account");

            Require(
                connection.Calls.All(c => !c.Sql.Contains("O'Brien") && !c.Sql.Contains("CaseSensitivePassword")),
                "Authentication binds credentials as data");

            if (app == "HumanResourceManagementSystem")
            {
                args[1] = "casesensitivepassword";

                Require(
                    service.ExecuteWorkflowAction(Activator.CreateInstance(requestType, args)).ResultFlag(
                        "IsInvalidData"),
                    "Password comparison preserves case sensitivity");
            }

            connection.Respond = (sql, parameters) => users.Clone();

            Require(
                service.ExecuteWorkflowAction(Activator.CreateInstance(requestType, args)).ResultFlag("IsInvalidData"),
                "Missing account returns an expected failure");

            connection.Respond = (sql, parameters) => throw new DataException("Injected database failure");

            Require(
                service.ExecuteWorkflowAction(Activator.CreateInstance(requestType, args)).ResultFlag("IsSystemError"),
                "Authentication database failures return results");
        }

        #endregion
    }

    private static void CheckCafe(Assembly assembly)
    {
        #region Prepare cart

        var cart = Activator.CreateInstance(
            assembly.GetType(
            "CafePointOfSaleSystem.Features.Sales.Checkout.CafeCart",
            true));
        var add = assembly.CreateWorkflowService("AddCartItem", cart);
        var missingPrice = add.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
            "AddCartItem",
            "AddCartItemRequest",
            1,
            "Coffee",
            null));

        #endregion

        #region Apply operation changes

        Require(missingPrice.ResultFlag("IsInvalidData"), "A product without a price cannot be sold");

        #endregion

        #region Process items

        for (int count = 0; count < 2; count++)
            Require(
                add
                    .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                    "AddCartItem",
                    "AddCartItemRequest",
                    1,
                    "Coffee",
                    2.50m))
                    .ResultFlag(
                    "IsSuccess"),
                "Add cart line");

        #endregion

        #region Apply operation changes

        Require((decimal)cart.ReadProperty("Total") == 5m, "Repeated cart quantities");

        #endregion

        #region Prepare remove

        var remove = assembly.CreateWorkflowService("RemoveCartItem", cart);

        #endregion

        #region Apply operation changes

        Require(
            remove
                .ExecuteWorkflowAction(assembly.CreateWorkflowModel("RemoveCartItem", "RemoveCartItemRequest", -1))
                .ResultFlag(
                "IsInvalidData"),
            "Missing cart selection");

        Require(
            remove
                .ExecuteWorkflowAction(assembly.CreateWorkflowModel("RemoveCartItem", "RemoveCartItemRequest", 0))
                .ResultFlag(
                "IsSuccess")
                && (decimal)cart.ReadProperty("Total") == 2.50m,
            "Remove cart line");

        #endregion

        #region Prepare payment

        var payment = assembly.CreateWorkflowService("TakeCafePayment");
        var partial = payment.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
            "TakeCafePayment",
            "TakeCafePaymentRequest",
            10m,
            "4"));

        #endregion

        #region Apply operation changes

        Require(
            partial.ResultFlag("IsSuccess") && !(bool)partial.ResultData().ReadProperty("IsPaid")
                && (decimal)partial.ResultData().ReadProperty("Remaining") == 6m,
            "Partial cafe payment");

        #endregion

        #region Prepare settled

        var settled = payment.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
            "TakeCafePayment",
            "TakeCafePaymentRequest",
            6m,
            "10"));

        #endregion

        #region Apply operation changes

        Require(
            settled.ResultFlag("IsSuccess") && (bool)settled.ResultData().ReadProperty("IsPaid")
                && (decimal)settled.ResultData().ReadProperty("Change") == 4m,
            "Cafe payment settlement");

        #endregion

        #region Prepare context type

        var contextType = assembly.GetType("CafePointOfSaleSystem.Database1Entities", true);
        var factoryType = typeof(Func<>).MakeGenericType(contextType);
        var failure = System.Linq.Expressions.Expression.Throw(
            System.Linq.Expressions.Expression.New(typeof(InvalidOperationException)),
            contextType);
        var factory = System.Linq.Expressions.Expression.Lambda(factoryType, failure).Compile();
        var registration = assembly.CreateWorkflowService("RegisterUser", factory);

        #endregion

        #region Apply operation changes

        Require(
            registration
                .ExecuteWorkflowAction(
                assembly.CreateWorkflowModel(
                "RegisterUser",
                "RegisterUserRequest",
                "",
                "",
                "",
                "",
                ""))
                .ResultFlag(
                "IsValidationError"),
            "Registration validation before I/O");

        Require(
            registration
                .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                        "RegisterUser",
                        "RegisterUserRequest",
                        "user",
                        "password",
                        "Name",
                        "Surname",
                        "email"))
                .ResultFlag(
                "IsSystemError"),
            "Registration database error result");

        #endregion

        #region Prepare create

        var create = assembly.CreateWorkflowService("CreateProduct", factory);

        #endregion

        #region Apply operation changes

        Require(
            create
                .ExecuteWorkflowAction(
                assembly.CreateWorkflowModel(
                "CreateProduct",
                "CreateProductRequest",
                "",
                "bad",
                null,
                null))
                .ResultFlag(
                "IsValidationError"),
            "Product validation before I/O");

        #endregion

        #region Prepare item type

        var itemType = assembly.GetType("CafePointOfSaleSystem.Features.Sales.Checkout.RecordCafeSaleItem", true);
        var sale = assembly.CreateWorkflowService("RecordCafeSale", factory);

        #endregion

        #region Apply operation changes

        Require(
            sale
                .ExecuteWorkflowAction(
                    assembly.CreateWorkflowModel(
                        "RecordCafeSale",
                        "RecordCafeSaleRequest",
                        Array.CreateInstance(
                        itemType,
                        0)))
                .ResultFlag(
                "IsInvalidData"),
            "An empty sale does not write to the database");

        #endregion
    }

    private static void CheckPayroll(Assembly assembly)
    {
        #region Prepare calculator

        var calculator = assembly.CreateWorkflowService("CalculatePayroll");
        object[] inputs = ["800", "5", "2", "1", "100", "50", "25", "10", "20", "30", "40"];
        var result = calculator.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
            "CalculatePayroll",
            "CalculatePayrollRequest",
            inputs));

        #endregion

        #region Apply operation changes

        Require(
            result.ResultFlag("IsSuccess") && (decimal)result.ResultData().ReadProperty("RateWage") == 4000m
                && (decimal)result.ResultData().ReadProperty("Overtime") == 200m
                && (decimal)result.ResultData().ReadProperty("HolidayPay") == 800m
                && (decimal)result.ResultData().ReadProperty("Gross") == 5000m
                && (decimal)result.ResultData().ReadProperty("Deductions") == 275m
                && (decimal)result.ResultData().ReadProperty("Net") == 4725m,
            "Payroll earnings and deductions");

        inputs[0] = "bad";

        Require(
            calculator
                .ExecuteWorkflowAction(
                assembly.CreateWorkflowModel(
                "CalculatePayroll",
                "CalculatePayrollRequest",
                inputs))
                .ResultFlag(
                "IsValidationError"),
            "Invalid payroll amounts");

        #endregion

        #region Prepare provider

        var provider = (IServiceProvider)assembly
            .GetType("PayrollSystem.Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        #endregion

        #region Process items

        foreach (string feature in new[]
        {
            "CreateEmployee",
            "SavePayroll"
        }

        )
        {
            var type = assembly.WorkflowModelType(feature, feature + "Request");
            var args = type
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(p => p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : "")
                .ToArray();
            var service = provider.GetService(
                assembly.WorkflowServiceType(feature));

            Require(
                service.ExecuteWorkflowAction(Activator.CreateInstance(type, args)).ResultFlag("IsValidationError"),
                feature + " validates before I/O");
        }

        #endregion
    }

    private static void CheckLibrary(Assembly assembly)
    {
        #region Prepare calculator

        var calculator = assembly.CreateWorkflowService("CalculateOverdueFee");
        var quoted = calculator.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
                "CalculateOverdueFee",
                "CalculateOverdueFeeRequest",
                "49",
                "24",
                "5",
                "20"));

        #endregion

        #region Apply operation changes

        Require(
            quoted.ResultFlag("IsSuccess") && (decimal)quoted.ResultData().ReadProperty("Total") == 10m
                && (decimal)quoted.ResultData().ReadProperty("Change") == 10m,
            "Original whole-period library fee policy");

        #endregion

        #region Prepare invalid

        var invalid = calculator.ExecuteWorkflowAction(
            assembly.CreateWorkflowModel(
                "CalculateOverdueFee",
                "CalculateOverdueFeeRequest",
                "49",
                "0",
                "5",
                "20"));

        #endregion

        #region Apply operation changes

        Require(invalid.ResultFlag("IsValidationError"), "A zero fee interval does not divide by zero");

        #endregion

        #region Prepare provider

        var provider = (IServiceProvider)assembly
            .GetType(assembly.GetName().Name + ".Shared.AppServices", true)
            .GetProperty("Provider", BindingFlags.NonPublic | BindingFlags.Static)
            .GetValue(null);

        #endregion

        #region Process items

        foreach (string feature in new[]
        {
            "CreateBook",
            "CreateBorrower",
            "BorrowBook",
            "SettleOverdueLoan"
        }

        )
        {
            var request = assembly.WorkflowModelType(feature, feature + "Request");
            var args = request
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(p => p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : "")
                .ToArray();
            var module = provider.GetService(assembly.WorkflowServiceType(feature));
            var result = module.ExecuteWorkflowAction(Activator.CreateInstance(request, args));

            Require(
                result.ResultFlag("IsValidationError") || result.ResultFlag("IsInvalidData"),
                feature + " validates before database I/O");
        }

        #endregion
    }
}
