using Shared;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Resources;
using System.Runtime.Loader;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        #region Prepare path

        var path = Path.GetFullPath(args[0]);
        var resolver = new AssemblyDependencyResolver(path);

        #endregion

        #region Configure assembly load context.default

        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            var dependency = resolver.ResolveAssemblyToPath(name);

            return dependency == null ? null : context.LoadFromAssemblyPath(dependency);
        };
        AssemblyLoadContext.Default.ResolvingUnmanagedDll += (assembly, name) =>
        {
            var dependency = resolver.ResolveUnmanagedDllToPath(name);

            return dependency == null ? IntPtr.Zero : System.Runtime.InteropServices.NativeLibrary.Load(dependency);
        };

        #endregion

        #region Execute operation and handle failures

        try
        {
            var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);

            if (args.Length > 2 && args[1] == "--database-schema")
            {
                var factory = Activator.CreateInstance(
                    assembly.GetType(
                    assembly.GetName().Name + ".Shared.DatabaseConnections",
                    true));
                using var connection = (DbConnection)factory.GetType().GetMethod("CreateConnection").Invoke(
                    factory,
                    [args[2]]);

                connection.Open();

                var columns = connection.GetSchema("Columns");

                foreach (DataRow row in columns.Rows)
                    Console.WriteLine(row["TABLE_NAME"] + "." + row["COLUMN_NAME"] + " " + row["DATA_TYPE"]);

                return 0;
            }

            if (args.Length > 1 && args[1] == "--practice-config")
            {
                var type = assembly.GetType("BusinessPracticeSystem.Shared.Database.PracticeSchema", true);

                type.GetMethod("ValidateConfiguration").Invoke(null, null);

                Console.WriteLine("PASS practice schema configuration");

                return 0;
            }

            if (args.Length > 2 && args[1] == "--practice-check")
            {
                BusinessPracticeChecks.Run(assembly, args[2]);

                return 0;
            }

            int count = 0;

            if (args.Length > 1 && args[1] == "--feature-tests")
            {
                FeatureChecks.Run(assembly);

                if (assembly.GetName().Name == "BusinessPracticeSystem")
                    BusinessPracticeChecks.Run(assembly);

                return 0;
            }

            if (args.Length > 1 && args[1] == "--dataset-xml")
            {
                foreach (var type in assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(DataSet))))
                {
                    using var data = (DataSet)Activator.CreateInstance(type);
                    data.EnforceConstraints = false;

                    foreach (DataTable table in data.Tables)
                    {
                        var row = table.NewRow();

                        foreach (DataColumn column in table.Columns)
                        {
                            if (column.ReadOnly || column.AutoIncrement)
                                continue;

                            row[column] = column.DataType == typeof(string) ? "sample" : column.DataType == typeof(DateTime) ? new DateTime(
                                2020,
                                1,
                                2) : column.DataType == typeof(byte[]) ? new byte[]
                            {
                                1,
                                2,
                                3
                            }

                            : column.DataType == typeof(Guid) ? Guid.NewGuid() : Convert.ChangeType(1, column.DataType);
                        }

                        table.Rows.Add(row);
                    }

                    using var clone = data.Clone();

                    if (clone.GetType() != type || clone.Tables.Count != data.Tables.Count)
                        throw new InvalidOperationException("Typed dataset cloning lost its schema.");

                    using var xml = new MemoryStream();

                    data.WriteXml(xml, XmlWriteMode.WriteSchema);

                    xml.Position = 0;

                    using var restored = (DataSet)Activator.CreateInstance(type);
                    restored.EnforceConstraints = false;

                    restored.ReadXml(xml, XmlReadMode.ReadSchema);

                    foreach (DataTable table in data.Tables)
                    {
                        var actual = restored.Tables[table.TableName];

                        if (actual.GetType() != table.GetType() || actual.Rows.Count != 1)
                            throw new InvalidOperationException("Typed dataset XML round-trip lost table data.");

                        foreach (DataColumn column in table.Columns)
                        {
                            var expected = table.Rows[0][column];
                            var value = actual.Rows[0][column.ColumnName];

                            if (expected is byte[] bytes ? value is not byte[] other || !bytes.SequenceEqual(other) : !Equals(
                                expected,
                                value))
                                throw new InvalidOperationException(
                                    "XML round-trip changed column " + column.ColumnName);
                        }
                    }

                    Console.WriteLine("PASS typed dataset XML and clone " + type.FullName);
                }

                return 0;
            }

            if (args.Length > 1 && args[1] == "--database-config")
            {
                var type = assembly.GetTypes().FirstOrDefault(t => t.Name == "SQLConfig");

                if (type != null)
                    _ = Activator.CreateInstance(type, true);

                Console.WriteLine("PASS database connection configuration");

                return 0;
            }

            if (args.Length > 1)
            {
                Application.EnableVisualStyles();

                Application.SetCompatibleTextRenderingDefault(false);

                using var form = (Form)Activator.CreateInstance(assembly.GetType(args[1], true));

                Console.WriteLine("PASS form " + form.GetType().FullName);

                return 0;
            }

            foreach (var name in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".resources")))
            {
                var manager = new ResourceManager(name[..^10], assembly);
                var set = manager.GetResourceSet(System.Globalization.CultureInfo.InvariantCulture, true, false);

                foreach (DictionaryEntry entry in set)
                {
                    _ = entry.Value;

                    count++;
                }

                manager.ReleaseAllResources();
            }

            Console.WriteLine("PASS " + assembly.GetName().Name + ": " + count + " resource values");

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.ToString());

            return 1;
        }

        #endregion
    }
}
