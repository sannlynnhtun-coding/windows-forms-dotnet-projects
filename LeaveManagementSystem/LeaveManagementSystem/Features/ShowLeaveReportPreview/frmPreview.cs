using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;

namespace LeaveManagementSystem;

public partial class frmPreview : Form
{
    public frmPreview() : this(new DataTable(), "selectedemployee")
    {
    }

    public frmPreview(DataTable table, string template)
    {
        #region Initialize frm Preview

        InitializeComponent();

        try
        {
            var report = new DesktopMigration.Reporting.ReportDocument();

            report.Load(System.IO.Path.Combine(Application.StartupPath, "reports", template + ".rpt"));

            report.SetDataSource(table);

            crystalReportViewer1.ReportSource = report;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }

    private void frmPreview_Load(object sender, EventArgs e)
    {
    }
}
