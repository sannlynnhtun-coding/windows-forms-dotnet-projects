using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        #region Apply operation changes

        Application.EnableVisualStyles();

        Application.SetCompatibleTextRenderingDefault(false);

        #endregion

        #region Process conditional steps

        if (args.Length == 2 && args[0] == "--verify-list")
        {
            int failures = 0;
            var results = new System.Collections.Generic.List<string>();

            foreach (string path in File.ReadAllLines(args[1]))
            {
                try
                {
                    using (var report = new ReportDocument())
                    {
                        report.Load(path);

                        report.Close();
                    }

                    Console.WriteLine("PASS " + path);

                    results.Add("PASS " + path);
                }
                catch (Exception ex)
                {
                    results.Add("FAIL " + path + ": " + ex.Message);

                    failures++;
                }
            }

            File.WriteAllLines(args[1] + ".results", results);

            Environment.ExitCode = failures == 0 ? 0 : 1;

            return;
        }

        if (args.Length == 4 && args[0] == "--verify-data")
        {
            try
            {
                using (var data = new DataSet())
                using (var report = new ReportDocument())
                {
                    var settings = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Prohibit,
                        XmlResolver = null
                    };

                    using (var reader = XmlReader.Create(args[2], settings))
                        data.ReadXml(reader, XmlReadMode.ReadSchema);

                    report.Load(args[1]);

                    if (args[3] == "table")
                        report.SetDataSource(data.Tables[0]);
                    else
                        report.SetDataSource(data);

                    using (var export = report.ExportToStream(
                        CrystalDecisions.Shared.ExportFormatType.PortableDocFormat))
                    {
                        if (export.Length == 0)
                            throw new InvalidOperationException("Report export was empty.");
                    }

                    report.Close();
                }

                Console.WriteLine("PASS populated report " + Path.GetFileName(args[1]));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());

                Environment.ExitCode = 1;
            }

            return;
        }

        if (args.Length == 3 && args[0] == "--inspect-report")
        {
            using (var report = new ReportDocument())
            {
                report.Load(args[1]);

                var lines = new System.Collections.Generic.List<string>();

                foreach (Table table in report.Database.Tables)
                {
                    lines.Add("TABLE " + table.Name + " LOCATION " + table.Location);

                    foreach (FieldDefinition field in table.Fields)
                        lines.Add("  FIELD " + field.Name);
                }

                foreach (ReportDocument child in report.Subreports)
                {
                    lines.Add("SUBREPORT " + child.Name);

                    foreach (Table table in child.Database.Tables)
                        lines.Add("  TABLE " + table.Name + " LOCATION " + table.Location);
                }

                File.WriteAllLines(args[2], lines);

                report.Close();
            }

            return;
        }

        #endregion

        #region Prepare operation data

        string request = null;

        #endregion

        #region Execute operation and handle failures

        try
        {
            if (args.Length != 1)
                throw new ArgumentException("A report request is required.");

            request = Path.GetFullPath(args[0]);

            if (!Path.GetDirectoryName(request).Equals(
                Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase)
                || !Path.GetFileName(request).StartsWith("DesktopReport-", StringComparison.Ordinal))
                throw new ArgumentException("Invalid report request directory.");

            string[] options = File.ReadAllLines(Path.Combine(request, "request.txt"));

            if (options.Length != 2)
                throw new ArgumentException("Invalid report request.");

            using (var data = new DataSet())
            using (var report = new ReportDocument())
            using (var window = new Form
            {
                Text = Path.GetFileNameWithoutExtension(options[0]),
                Width = 1100,
                Height = 800,
                StartPosition = FormStartPosition.CenterScreen
            }

            )
            using (var viewer = new CrystalReportViewer
            {
                Dock = DockStyle.Fill
            }

            )
            {
                var settings = new XmlReaderSettings
                {
                    DtdProcessing = DtdProcessing.Prohibit,
                    XmlResolver = null
                };

                using (var reader = XmlReader.Create(Path.Combine(request, "data.xml"), settings))
                    data.ReadXml(reader, XmlReadMode.ReadSchema);

                report.Load(options[0]);

                if (options[1] == "table")
                    report.SetDataSource(data.Tables[0]);
                else
                    report.SetDataSource(data);

                viewer.ReportSource = report;

                window.Controls.Add(viewer);

                Application.Run(window);

                viewer.ReportSource = null;

                report.Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message + "\n\nReports require the SAP Crystal Reports 13.0.33 (64-bit) runtime and .NET Framework 4.8.",
                "Unable to open report",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (request != null && Path.GetFileName(request).StartsWith("DesktopReport-", StringComparison.Ordinal)
                && string.Equals(
                    Path.GetDirectoryName(request),
                    Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar),
                    StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    Directory.Delete(request, true);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }

        #endregion
    }
}
