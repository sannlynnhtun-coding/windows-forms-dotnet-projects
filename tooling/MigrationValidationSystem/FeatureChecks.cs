using System.Collections;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

internal static partial class FeatureChecks
{
    internal static void Run(Assembly assembly)
    {
        #region Apply operation changes

        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

        #endregion

        #region Prepare operation data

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

            Require(Flag(result, pair.Item2) && Flag(result, "IsError") && !Flag(result, "IsSuccess"), pair.Item1);
        }

        #endregion

        #region Apply operation changes

        Require(Flag(resultType.GetMethod("Success").Invoke(null, ["data", "message"]), "IsSuccess"), "Success result");

        #endregion

        #region Process items

        foreach (var service in assembly.GetTypes().Where(
            t => t.Namespace?.StartsWith(app + ".Features.") == true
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

            string feature = service.Namespace.Split('.').Last();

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
        else
            CheckAuthentication(assembly, app);

        #endregion

        #region Apply operation changes

        Console.WriteLine("PASS feature contracts and behavior " + app);

        #endregion
    }

    private static object Model(Assembly assembly, string feature, string model, params object[] args) => Activator.CreateInstance(
        assembly.GetType(
            assembly
                .GetName()
                .Name + ".Features." + feature + "." + model,
            true),
        args);

    private static object Service(Assembly assembly, string feature, params object[] args) => Model(
        assembly,
        feature,
        feature + "Service",
        args);

    private static object Execute(object service, object request) => service.GetType().GetMethod("Execute").Invoke(
        service,
        [request]);

    private static object Data(object result) => result.GetType().GetProperty("Data").GetValue(result);

    private static bool Flag(object result, string flag) => (bool)result.GetType().GetProperty(flag).GetValue(result);

    private static object Property(object value, string name) => value.GetType().GetProperty(name).GetValue(value);

    private static void Require(bool condition, string message)
    {
        #region Require

        if (!condition)
            throw new InvalidOperationException(message);

        #endregion
    }

    private static void CheckEnrollment(Assembly assembly)
    {
        #region Prepare operation data

        var connection = new ScriptedConnection();
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "EnrollmentSystem.Shared.IDatabaseConnections",
                true),
            () => connection);

        #endregion

        #region Apply operation changes

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT IDNO") ? "7" : sql.StartsWith(
            "SELECT COUNT(*) FROM tblsection") ? 1 : sql.StartsWith(
            "SELECT COUNT(*) FROM schoolyr") ? 0 : sql.StartsWith(
            "SELECT LAST_INSERT_ID") ? 99L : 1;

        #endregion

        #region Prepare operation data

        var enroll = Service(assembly, "EnrollStudent", factory);
        var request = Model(assembly, "EnrollStudent", "EnrollStudentRequest", "7", "Grade 1", "A", "2026-2027");

        #endregion

        #region Apply operation changes

        Require(Flag(Execute(enroll, request), "IsSuccess") && connection.Committed, "Enrollment commits all writes");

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
            Flag(Execute(enroll, request), "IsDuplicateRecord") && !connection.Committed && connection.RolledBack,
            "Duplicate enrollment rolls back");

        connection.Calls.Clear();

        connection.Committed = false;
        connection.RolledBack = false;
        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT CONCAT") ? "0001" : sql.StartsWith(
            "INSERT INTO tblrequirements") ? throw new DataException(
            "Injected requirements failure") : 1;

        #endregion

        #region Prepare operation data

        var create = Service(assembly, "CreateStudent", factory, TimeProvider.System);
        var student = Model(
            assembly,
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
            Flag(Execute(create, student), "IsSystemError") && connection.RolledBack && !connection.Committed,
            "Registration rolls back student and requirements together");

        Require(connection.Calls.All(c => !c.Sql.Contains("O'Brien")), "Student name is parameterized");

        #endregion

        #region Prepare operation data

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
        #region Prepare operation data

        var total = Execute(
            Service(assembly, "CalculateStockTotal"),
            Model(assembly, "CalculateStockTotal", "CalculateStockTotalRequest", "2.50", "3", "10"));

        #endregion

        #region Apply operation changes

        Require(
            Flag(total, "IsSuccess") && (decimal)Property(Data(total), "Total") == 7.5m
                && (int)Property(Data(total), "Remaining") == 7,
            "Bakery stock arithmetic");

        #endregion

        #region Prepare operation data

        var connection = new ScriptedConnection();
        var factory = ConnectionFactoryProxy.Create(
            assembly.GetType(
                "BakeryInventorySystem.Shared.IDatabaseConnections",
                true),
            () => connection);

        #endregion

        #region Apply operation changes

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT (STARTNUM") ? "1001" : sql.StartsWith(
            "SELECT PROPRICE") ? 2.50m : 1;

        #endregion

        #region Prepare operation data

        var request = Model(assembly, "IssueStock", "IssueStockRequest", "O'Brien", "3", DateTime.Today, "Piece");

        #endregion

        #region Apply operation changes

        Require(
            Flag(Execute(Service(assembly, "IssueStock", factory), request), "IsSuccess") && connection.Committed,
            "Bakery stock transaction");

        #endregion

        #region Prepare operation data

        var insert = connection.Calls.Single(c => c.Sql.StartsWith("INSERT INTO tblStockOut"));

        #endregion

        #region Apply operation changes

        Require(
            !insert.Sql.Contains("O'Brien") && insert.Sql.Contains("?") && insert.Parameters.Values.Contains("O'Brien")
                && insert.Parameters.Values.Contains(7.5m),
            "OleDb positional parameters and total");

        connection.Committed = false;
        connection.RolledBack = false;
        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT (STARTNUM") ? "1002" : sql.StartsWith(
            "SELECT PROPRICE") ? 2.50m : sql.StartsWith(
            "UPDATE tblProductInfo") ? 0 : 1;

        Require(
            Flag(Execute(Service(assembly, "IssueStock", factory), request), "IsValidationError")
                && !connection.Committed
                && connection.RolledBack,
            "Insufficient bakery stock rolls back counter and writes");

        connection.Calls.Clear();

        connection.Respond = (sql, parameters) => new DataTable();

        #endregion

        #region Prepare operation data

        var report = Execute(
            Service(assembly, "GetStockReceiptReport", factory),
            Model(
                assembly,
                "GetStockReceiptReport",
                "GetStockReceiptReportRequest",
                "Today",
                "Bread",
                "O'Brien",
                DateTime.Today,
                DateTime.Today));

        #endregion

        #region Apply operation changes

        Require(Flag(report, "IsSuccess"), "Bakery report result");

        Require(
            connection.Calls.Single().Parameters.Values.Count(v => Equals(v, "%O'Brien%")) == 2,
            "Repeated OleDb search placeholders bind in order");

        #endregion
    }

    private static void CheckHumanResources(Assembly assembly)
    {
        #region Prepare operation data

        var total = Execute(
            Service(assembly, "CalculatePayment"),
            Model(assembly, "CalculatePayment", "CalculatePaymentRequest", "1000", "200", "50"));

        #endregion

        #region Apply operation changes

        Require(Flag(total, "IsSuccess") && (decimal)Property(Data(total), "Total") == 1250m, "HR salary components");

        Require(
            Flag(
                Execute(
                    Service(assembly, "CalculatePayment"),
                    Model(assembly, "CalculatePayment", "CalculatePaymentRequest", "bad", "200", "50")),
                "IsValidationError"),
            "Invalid salary input");

        #endregion

        #region Prepare operation data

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
            "HumanResourceManagementSystem.Features.CreatePayment.CreatePaymentRequest",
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
            Flag(
                Execute(Service(assembly, "CreatePayment", factory), Activator.CreateInstance(requestType, values)),
                "IsSuccess"),
            "HR payment write");

        Require(
            connection.Calls.Single().Parameters.Values.Contains(1250m)
                && !connection.Calls.Single().Sql.Contains("O'Brien"),
            "Salary recomputed and text parameterized");

        #endregion

        #region Prepare operation data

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
            #region Prepare operation data

            var table = new DataTable();

            #endregion

            #region Apply operation changes

            table.Columns.Add("PRICE", typeof(decimal));

            table.Columns.Add("QTY", typeof(int));

            table.Rows.Add(12.50m, quantity);

            #endregion

            #region Return operation result

            return table;

            #endregion
        }

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT COUNT") ? 1 : sql.StartsWith("SELECT CONCAT") ? "OUT0001" : sql.StartsWith(
            "SELECT PRICE") ? Stock(
            5) : 1;

        var line = Model(assembly, "IssueStock", "IssueStockLine", "I-1", 2);
        var lines = Array.CreateInstance(line.GetType(), 1);

        lines.SetValue(line, 0);

        var request = Model(assembly, "IssueStock", "IssueStockRequest", "O'Brien", lines);
        var issue = Service(assembly, "IssueStock", factory, TimeProvider.System);

        Require(Flag(Execute(issue, request), "IsSuccess") && connection.Committed, "Stock issue commits all writes");

        Require(
            connection.Calls.All(c => !c.Sql.Contains("O'Brien"))
                && connection.Calls.Any(c => c.Parameters.Values.Contains("O'Brien")),
            "Customer input is bound, not SQL");

        Require(
            connection.Calls.Any(
                c => c.Sql.StartsWith("INSERT INTO tblstock_in_out")
                && (decimal)c.Parameters["@total"] == 25m),
            "Authoritative stock price");

        connection.Committed = false;
        connection.RolledBack = false;

        connection.Calls.Clear();

        connection.Respond = (sql, parameters) => sql.StartsWith("SELECT COUNT") ? 1 : sql.StartsWith("SELECT CONCAT") ? "OUT0002" : sql.StartsWith(
            "SELECT PRICE") ? Stock(
            1) : 1;

        Require(
            Flag(Execute(issue, request), "IsValidationError") && !connection.Committed && connection.RolledBack,
            "Insufficient stock rolls back");

        Require(
            connection.Calls.All(c => !c.Sql.StartsWith("INSERT") && !c.Sql.StartsWith("UPDATE")),
            "No partial issue on insufficient stock");

        connection.Calls.Clear();

        connection.RolledBack = false;

        var returnLine = Model(assembly, "ReturnStock", "ReturnStockLine", "17", 2);
        var returns = Array.CreateInstance(returnLine.GetType(), 1);

        returns.SetValue(returnLine, 0);

        connection.Respond = (sql, parameters) =>
        {
            if (sql.StartsWith("SELECT CONCAT"))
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

        var returned = Execute(
            Service(assembly, "ReturnStock", factory, TimeProvider.System),
            Model(assembly, "ReturnStock", "ReturnStockRequest", "OUT0001", returns));

        Require(Flag(returned, "IsSuccess") && connection.Committed, "Return commits atomically");

        Require(
            connection.Calls.Any(
                c => c.Sql.StartsWith("INSERT INTO tblstock_return")
                && (decimal)c.Parameters["@total"] == 25m),
            "Return uses outstanding transaction price");

        #endregion
    }

    private static void CheckLeave(Assembly assembly)
    {
        #region Prepare operation data

        var rules = assembly.GetType("LeaveManagementSystem.Shared.LeaveRules", true);
        var duration = rules.GetMethod("Duration", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        DateTime start = new(2026, 1, 31), end = new(2026, 2, 1);
        var result = duration.Invoke(null, [start, end]);

        #endregion

        #region Apply operation changes

        Require(
            Flag(result, "IsSuccess") && (decimal)Data(result) == 0.5m,
            "Leave half-day policy across month boundary");

        Require(
            Flag(duration.Invoke(null, [end, start]), "IsValidationError"),
            "Reverse leave dates cannot credit leave");

        #endregion

        #region Prepare operation data

        var adult = rules.GetMethod("Adult", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        #endregion

        #region Apply operation changes

        Require(
            !(bool)adult.Invoke(null, [new DateTime(2008, 11, 23), new DateTime(2026, 11, 22)]),
            "Employee must reach eighteenth birthday");

        #endregion

        #region Prepare operation data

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
            var request = assembly.GetType("LeaveManagementSystem.Features." + name + "." + name + "Request", true);
            var args = request
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(
                    p => p.ParameterType == typeof(string) ? (object)"" : p.ParameterType == typeof(DateTime) ? DateTime.Today : Activator.CreateInstance(
                    p.ParameterType))
                .ToArray();
            var service = provider.GetService(
                assembly.GetType(
                "LeaveManagementSystem.Features." + name + "." + name + "Service",
                true));

            Require(
                Flag(Execute(service, Activator.CreateInstance(request, args)), "IsValidationError"),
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
        #region Prepare operation data

        string folder = Path.Combine(Path.GetTempPath(), "MemberFeatureTests-" + Guid.NewGuid().ToString("N"));

        #endregion

        #region Apply operation changes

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
            var initialize = Service(assembly, "InitializeMemberDatabase", database);

            Require(
                Flag(
                    Execute(initialize, Model(assembly, "InitializeMemberDatabase", "InitializeMemberDatabaseRequest")),
                    "IsSuccess"),
                "Initialize members");

            var create = Service(assembly, "CreateMember", database);

            Require(
                Flag(
                    Execute(create, Model(assembly, "CreateMember", "CreateMemberRequest", "", "", "", "", "")),
                    "IsValidationError"),
                "Required member fields");

            var created = Execute(
                create,
                Model(assembly, "CreateMember", "CreateMemberRequest", "O'Brien", "Member", "Address", "30", "Female"));

            Require(Flag(created, "IsSuccess"), "Create member with apostrophe");

            long id = (long)Property(Data(created), "Id");
            var get = Service(assembly, "GetMembers", database);
            var listed = Execute(get, Model(assembly, "GetMembers", "GetMembersRequest"));
            var members = ((IEnumerable)Property(Data(listed), "Members")).Cast<object>().ToList();

            Require(members.Count == 1 && (string)Property(members[0], "Firstname") == "O'Brien", "List members");

            var update = Service(assembly, "UpdateMember", database);

            Require(
                Flag(
                    Execute(
                        update,
                        Model(
                            assembly,
                            "UpdateMember",
                            "UpdateMemberRequest",
                            id,
                            "Updated",
                            "Member",
                            "Address",
                            "31",
                            "Female")),
                    "IsSuccess"),
                "Update member");

            Require(
                Flag(
                    Execute(
                        update,
                        Model(
                            assembly,
                            "UpdateMember",
                            "UpdateMemberRequest",
                            id + 100,
                            "Absent",
                            "Member",
                            "Address",
                            "31",
                            "Female")),
                    "IsNotFound"),
                "Missing update result");

            var delete = Service(assembly, "DeleteMember", database);

            Require(
                Flag(Execute(delete, Model(assembly, "DeleteMember", "DeleteMemberRequest", id)), "IsSuccess"),
                "Delete member");

            Require(
                Flag(Execute(delete, Model(assembly, "DeleteMember", "DeleteMemberRequest", id)), "IsNotFound"),
                "Repeated delete result");

            Require(
                Flag(Execute(delete, Model(assembly, "DeleteMember", "DeleteMemberRequest", 0L)), "IsInvalidData"),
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
        #region Prepare operation data

        var service = Service(assembly, "CalculateBill");
        object[] args = Enumerable.Repeat<object>("0", 17).ToArray();

        #endregion

        #region Apply operation changes

        args[0] = "1";

        args[8] = "1";

        args[16] = "2.50";

        #endregion

        #region Prepare operation data

        var result = Execute(service, Model(assembly, "CalculateBill", "CalculateBillRequest", args));

        #endregion

        #region Apply operation changes

        Require(
            Flag(result, "IsSuccess") && (decimal)Property(Data(result), "SubTotal") == 5m
                && (decimal)Property(Data(result), "Tax") == 0.0225m
                && (decimal)Property(Data(result), "Total") == 5.0225m,
            "Bill prices and original tax rate");

        args[16] = "$2.50";

        Require(
            Flag(Execute(service, Model(assembly, "CalculateBill", "CalculateBillRequest", args)), "IsSuccess"),
            "Recalculate formatted service charge");

        args[0] = "bad";

        Require(
            Flag(Execute(service, Model(assembly, "CalculateBill", "CalculateBillRequest", args)), "IsValidationError"),
            "Invalid bill quantity");

        args[0] = decimal.MaxValue.ToString(CultureInfo.InvariantCulture);

        Require(
            Flag(Execute(service, Model(assembly, "CalculateBill", "CalculateBillRequest", args)), "IsValidationError"),
            "Bill overflow returns a result");

        #endregion
    }

    private static void CheckPizza(Assembly assembly)
    {
        #region Prepare operation data

        var drink = Model(assembly, "QuotePizzaOrder", "QuotePizzaOrderDrink", "Coke - Can", "2");
        var drinks = Array.CreateInstance(drink.GetType(), 1);

        #endregion

        #region Apply operation changes

        drinks.SetValue(drink, 0);

        #endregion

        #region Prepare operation data

        var existingType = assembly.GetType(
            "PizzaOrderingSystem.Features.QuotePizzaOrder.QuotePizzaOrderExistingLine",
            true);
        var request = Model(
            assembly,
            "QuotePizzaOrder",
            "QuotePizzaOrderRequest",
            0,
            "Normal Crust",
            new[] { "  Pepperoni Toppings" },
            drinks,
            new[] { "Chicken Wings" },
            Array.CreateInstance(existingType, 0));
        var quote = Execute(Service(assembly, "QuotePizzaOrder"), request);

        #endregion

        #region Apply operation changes

        Require(
            Flag(quote, "IsSuccess") && (decimal)Property(Data(quote), "SubTotal") == 10.65m
                && (decimal)Property(Data(quote), "Tax") == 1.3845m,
            "Pizza catalog and tax");

        #endregion

        #region Prepare operation data

        var extreme = Model(
            assembly,
            "QuotePizzaOrder",
            "QuotePizzaOrderExistingLine",
            "Extreme",
            "1",
            decimal.MaxValue.ToString(CultureInfo.InvariantCulture));
        var extremeRequest = Model(
            assembly,
            "QuotePizzaOrder",
            "QuotePizzaOrderRequest",
            null,
            null,
            Array.Empty<string>(),
            Array.CreateInstance(drink.GetType(), 0),
            Array.Empty<string>(),
            One(extreme));

        #endregion

        #region Apply operation changes

        Require(
            Flag(Execute(Service(assembly, "QuotePizzaOrder"), extremeRequest), "IsValidationError"),
            "Pizza overflow returns a result");

        #endregion

        #region Prepare operation data

        var payment = Service(assembly, "TakePizzaPayment");
        var insufficient = Execute(
            payment,
            Model(
                assembly,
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
            Flag(insufficient, "IsValidationError") && (decimal)Property(Data(insufficient), "Change") == -5m,
            "Insufficient payment");

        #endregion

        #region Prepare operation data

        var paid = Execute(
            payment,
            Model(
                assembly,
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

        Require(Flag(paid, "IsSuccess") && (decimal)Property(Data(paid), "Change") == 10m, "Payment change");

        #endregion
    }

    private static void CheckAuthentication(Assembly assembly, string app)
    {
        #region Prepare operation data

        var requestType = assembly.GetType(app + ".Features.AuthenticateUser.AuthenticateUserRequest", true);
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
        var type = assembly.GetType(app + ".Features.AuthenticateUser.AuthenticateUserService", true);
        var service = provider.GetService(type);

        #endregion

        #region Apply operation changes

        Require(
            Flag(Execute(service, Activator.CreateInstance(requestType, emptyArgs)), "IsValidationError"),
            "Authentication input validation");

        #endregion

        #region Process conditional steps

        if (app != "CafePointOfSaleSystem")
        {
            var connection = new ScriptedConnection();
            var contract = assembly.GetType(app + ".Shared.IDatabaseConnections", true);
            var factory = ConnectionFactoryProxy.Create(contract, () => connection);

            service = Service(assembly, "AuthenticateUser", factory);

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
                Flag(Execute(service, Activator.CreateInstance(requestType, args)), "IsSuccess"),
                "Authentication accepts a matching account");

            Require(
                connection.Calls.All(c => !c.Sql.Contains("O'Brien") && !c.Sql.Contains("CaseSensitivePassword")),
                "Authentication binds credentials as data");

            if (app == "HumanResourceManagementSystem")
            {
                args[1] = "casesensitivepassword";

                Require(
                    Flag(Execute(service, Activator.CreateInstance(requestType, args)), "IsInvalidData"),
                    "Password comparison preserves case sensitivity");
            }

            connection.Respond = (sql, parameters) => users.Clone();

            Require(
                Flag(Execute(service, Activator.CreateInstance(requestType, args)), "IsInvalidData"),
                "Missing account returns an expected failure");

            connection.Respond = (sql, parameters) => throw new DataException("Injected database failure");

            Require(
                Flag(Execute(service, Activator.CreateInstance(requestType, args)), "IsSystemError"),
                "Authentication database failures return results");
        }

        #endregion
    }

    private static void CheckCafe(Assembly assembly)
    {
        #region Prepare operation data

        var cart = Activator.CreateInstance(assembly.GetType("CafePointOfSaleSystem.Shared.CafeCart", true));
        var add = Service(assembly, "AddCartItem", cart);
        var missingPrice = Execute(add, Model(assembly, "AddCartItem", "AddCartItemRequest", 1, "Coffee", null));

        #endregion

        #region Apply operation changes

        Require(Flag(missingPrice, "IsInvalidData"), "A product without a price cannot be sold");

        #endregion

        #region Process items

        for (int count = 0; count < 2; count++)
            Require(
                Flag(
                    Execute(add, Model(assembly, "AddCartItem", "AddCartItemRequest", 1, "Coffee", 2.50m)),
                    "IsSuccess"),
                "Add cart line");

        #endregion

        #region Apply operation changes

        Require((decimal)Property(cart, "Total") == 5m, "Repeated cart quantities");

        #endregion

        #region Prepare operation data

        var remove = Service(assembly, "RemoveCartItem", cart);

        #endregion

        #region Apply operation changes

        Require(
            Flag(Execute(remove, Model(assembly, "RemoveCartItem", "RemoveCartItemRequest", -1)), "IsInvalidData"),
            "Missing cart selection");

        Require(
            Flag(Execute(remove, Model(assembly, "RemoveCartItem", "RemoveCartItemRequest", 0)), "IsSuccess")
                && (decimal)Property(cart, "Total") == 2.50m,
            "Remove cart line");

        #endregion

        #region Prepare operation data

        var payment = Service(assembly, "TakeCafePayment");
        var partial = Execute(payment, Model(assembly, "TakeCafePayment", "TakeCafePaymentRequest", 10m, "4"));

        #endregion

        #region Apply operation changes

        Require(
            Flag(partial, "IsSuccess") && !(bool)Property(Data(partial), "IsPaid")
                && (decimal)Property(Data(partial), "Remaining") == 6m,
            "Partial cafe payment");

        #endregion

        #region Prepare operation data

        var settled = Execute(payment, Model(assembly, "TakeCafePayment", "TakeCafePaymentRequest", 6m, "10"));

        #endregion

        #region Apply operation changes

        Require(
            Flag(settled, "IsSuccess") && (bool)Property(Data(settled), "IsPaid")
                && (decimal)Property(Data(settled), "Change") == 4m,
            "Cafe payment settlement");

        #endregion

        #region Prepare operation data

        var contextType = assembly.GetType("CafePointOfSaleSystem.Database1Entities", true);
        var factoryType = typeof(Func<>).MakeGenericType(contextType);
        var failure = System.Linq.Expressions.Expression.Throw(
            System.Linq.Expressions.Expression.New(typeof(InvalidOperationException)),
            contextType);
        var factory = System.Linq.Expressions.Expression.Lambda(factoryType, failure).Compile();
        var registration = Service(assembly, "RegisterUser", factory);

        #endregion

        #region Apply operation changes

        Require(
            Flag(
                Execute(registration, Model(assembly, "RegisterUser", "RegisterUserRequest", "", "", "", "", "")),
                "IsValidationError"),
            "Registration validation before I/O");

        Require(
            Flag(
                Execute(
                    registration,
                    Model(
                        assembly,
                        "RegisterUser",
                        "RegisterUserRequest",
                        "user",
                        "password",
                        "Name",
                        "Surname",
                        "email")),
                "IsSystemError"),
            "Registration database error result");

        #endregion

        #region Prepare operation data

        var create = Service(assembly, "CreateProduct", factory);

        #endregion

        #region Apply operation changes

        Require(
            Flag(
                Execute(create, Model(assembly, "CreateProduct", "CreateProductRequest", "", "bad", null, null)),
                "IsValidationError"),
            "Product validation before I/O");

        #endregion

        #region Prepare operation data

        var itemType = assembly.GetType("CafePointOfSaleSystem.Features.RecordCafeSale.RecordCafeSaleItem", true);
        var sale = Service(assembly, "RecordCafeSale", factory);

        #endregion

        #region Apply operation changes

        Require(
            Flag(
                Execute(
                    sale,
                    Model(
                        assembly,
                        "RecordCafeSale",
                        "RecordCafeSaleRequest",
                        Array.CreateInstance(
                        itemType,
                        0))),
                "IsInvalidData"),
            "An empty sale does not write to the database");

        #endregion
    }

    private static void CheckPayroll(Assembly assembly)
    {
        #region Prepare operation data

        var calculator = Service(assembly, "CalculatePayroll");
        object[] inputs = ["800", "5", "2", "1", "100", "50", "25", "10", "20", "30", "40"];
        var result = Execute(calculator, Model(assembly, "CalculatePayroll", "CalculatePayrollRequest", inputs));

        #endregion

        #region Apply operation changes

        Require(
            Flag(result, "IsSuccess") && (decimal)Property(Data(result), "RateWage") == 4000m
                && (decimal)Property(Data(result), "Overtime") == 200m
                && (decimal)Property(Data(result), "HolidayPay") == 800m
                && (decimal)Property(Data(result), "Gross") == 5000m
                && (decimal)Property(Data(result), "Deductions") == 275m
                && (decimal)Property(Data(result), "Net") == 4725m,
            "Payroll earnings and deductions");

        inputs[0] = "bad";

        Require(
            Flag(
                Execute(calculator, Model(assembly, "CalculatePayroll", "CalculatePayrollRequest", inputs)),
                "IsValidationError"),
            "Invalid payroll amounts");

        #endregion

        #region Prepare operation data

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
            var type = assembly.GetType("PayrollSystem.Features." + feature + "." + feature + "Request", true);
            var args = type
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(p => p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : "")
                .ToArray();
            var service = provider.GetService(
                assembly.GetType(
                "PayrollSystem.Features." + feature + "." + feature + "Service",
                true));

            Require(
                Flag(Execute(service, Activator.CreateInstance(type, args)), "IsValidationError"),
                feature + " validates before I/O");
        }

        #endregion
    }

    private static void CheckLibrary(Assembly assembly)
    {
        #region Prepare operation data

        var calculator = Service(assembly, "CalculateOverdueFee");
        var quoted = Execute(
            calculator,
            Model(
                assembly,
                "CalculateOverdueFee",
                "CalculateOverdueFeeRequest",
                "49",
                "24",
                "5",
                "20"));

        #endregion

        #region Apply operation changes

        Require(
            Flag(quoted, "IsSuccess") && (decimal)Property(Data(quoted), "Total") == 10m
                && (decimal)Property(Data(quoted), "Change") == 10m,
            "Original whole-period library fee policy");

        #endregion

        #region Prepare operation data

        var invalid = Execute(
            calculator,
            Model(
                assembly,
                "CalculateOverdueFee",
                "CalculateOverdueFeeRequest",
                "49",
                "0",
                "5",
                "20"));

        #endregion

        #region Apply operation changes

        Require(Flag(invalid, "IsValidationError"), "A zero fee interval does not divide by zero");

        #endregion

        #region Prepare operation data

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
            string prefix = assembly.GetName().Name + ".Features." + feature + "." + feature;
            var request = assembly.GetType(prefix + "Request", true);
            var args = request
                .GetConstructors()
                .Single(c => c.IsPublic)
                .GetParameters()
                .Select(p => p.ParameterType == typeof(DateTime) ? (object)DateTime.Today : "")
                .ToArray();
            var module = provider.GetService(assembly.GetType(prefix + "Service", true));
            var result = Execute(module, Activator.CreateInstance(request, args));

            Require(
                Flag(result, "IsValidationError") || Flag(result, "IsInvalidData"),
                feature + " validates before database I/O");
        }

        #endregion
    }
}
