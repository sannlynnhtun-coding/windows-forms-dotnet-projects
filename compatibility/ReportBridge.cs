using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace DesktopMigration.Reporting
{
    // Crystal Reports runs in a separate .NET Framework process. No Crystal
    // assemblies are loaded into the .NET 10 application.
    public class ReportDocument : IDisposable
    {
        internal string ReportPath
        {
            get;
            private set;
        }

        internal DataSet Data
        {
            get;
            private set;
        }

        internal bool SingleTable
        {
            get;
            private set;
        }

        public void Load(string path)
        {
            #region Configure path

            path = Path.GetFullPath(path);

            #endregion

            #region Validate input

            if (!File.Exists(path))
                throw new FileNotFoundException("Report template was not found.", path);

            #endregion

            #region Configure report path

            ReportPath = path;

            #endregion
        }

        public void SetDataSource(DataTable table)
        {
            #region Apply operation changes

            Data?.Dispose();

            Data = new DataSet("ReportData");

            Data.Tables.Add(table.Copy());

            SingleTable = true;

            #endregion
        }

        public void SetDataSource(DataSet data)
        {
            #region Apply operation changes

            Data?.Dispose();

            Data = data.Copy();

            SingleTable = false;

            #endregion
        }

        internal void Open()
        {
            #region Validate input

            if (ReportPath == null || Data == null)
                throw new InvalidOperationException("Select a report and load its data first.");

            #endregion

            #region Prepare host

            string host = Path.Combine(AppContext.BaseDirectory, "ReportHost", "LegacyReportSystem.exe");

            #endregion

            #region Validate input

            if (!File.Exists(host))
                throw new FileNotFoundException("The report viewer is missing. Rebuild the solution.", host);

            #endregion

            #region Prepare request

            string request = Path.Combine(Path.GetTempPath(), "DesktopReport-" + Guid.NewGuid().ToString("N"));

            #endregion

            #region Create directory

            Directory.CreateDirectory(request);

            #endregion

            #region Execute operation and handle failures

            try
            {
                Data.WriteXml(Path.Combine(request, "data.xml"), XmlWriteMode.WriteSchema);

                File.WriteAllLines(
                    Path.Combine(request, "request.txt"),
                    new[] { ReportPath, SingleTable ? "table" : "dataset" });

                Process.Start(
                    new ProcessStartInfo(host)
                    {
                        Arguments = "\"" + request + "\"",
                        UseShellExecute = false
                    });
            }
            catch
            {
                Directory.Delete(request, true);

                throw;
            }

            #endregion
        }

        public void Dispose()
        {
            #region Apply operation changes

            Data?.Dispose();

            Data = null;

            #endregion
        }
    }

    public class ReportViewer : UserControl
    {
        private readonly Button open = new Button
        {
            Text = "Open report",
            AutoSize = true,
            Dock = DockStyle.Top
        };

        private ReportDocument source;

        private bool opened;

        public ReportViewer()
        {
            #region Initialize Report Viewer

            Controls.Add(open);

            open.Click += (sender, args) => OpenReport();

            #endregion
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ReportDocument ReportSource
        {
            get
            {
                #region Get value

                return source;

                #endregion
            }
            set
            {
                #region Process conditional steps

                if (!ReferenceEquals(source, value))
                    source?.Dispose();

                #endregion

                #region Configure source

                source = value;

                opened = false;

                #endregion

                #region Process conditional steps

                if (Visible && IsHandleCreated)
                    OpenReport();

                #endregion
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            #region On visible changed

            base.OnVisibleChanged(e);

            #endregion

            #region Process conditional steps

            if (Visible && source != null && !opened)
                OpenReport();

            #endregion
        }

        private void OpenReport()
        {
            #region Open Report

            try
            {
                source?.Open();

                opened = source != null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            #endregion
        }

        protected override void Dispose(bool disposing)
        {
            #region Process conditional steps

            if (disposing)
                source?.Dispose();

            #endregion

            #region Dispose base

            base.Dispose(disposing);

            #endregion
        }
    }
}
