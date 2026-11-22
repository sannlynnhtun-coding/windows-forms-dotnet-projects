using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using SchoolLibrarySystem.Shared;
using SchoolLibrarySystem.Features.Reports.ActivityLogs;

namespace SchoolLibrarySystem;

public partial class frmLogs : Form
{
    private readonly ActivityLogsGetActivityLogsReportService logs;

    public frmLogs() : this(AppServices.Provider.GetRequiredService<ActivityLogsGetActivityLogsReportService>())
    {
    }

    public frmLogs(ActivityLogsGetActivityLogsReportService logs)
    {
        #region Initialize frm Logs

        this.logs = logs;

        InitializeComponent();

        #endregion
    }

    private void frmLogs_Load(object sender, EventArgs e)
    {
        #region frm Logs Load

        var result = logs.GetActivityLogsReport(new());

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        try
        {
            var document = new DesktopMigration.Reporting.ReportDocument();

            document.Load(Path.Combine(AppContext.BaseDirectory, "report", "LogsReport.rpt"));

            document.SetDataSource(result.Data.Table);

            crystalReportViewer1.ReportSource = document;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }
}
