using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using LeaveManagementSystem.Features.Reports.LeaveReports;

namespace LeaveManagementSystem;

public partial class frmReports
{
    private void dtglist_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        #region dtglist Cell Click

        if (e.RowIndex < 0)
            return;

        var result = services.GetRequiredService<LeaveReportsGetEmployeeLeaveReportService>().GetEmployeeLeaveReport(
            new(
            Convert.ToString(
            dtglist.Rows[e.RowIndex].Cells[0].Value)));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        try
        {
            var report = new DesktopMigration.Reporting.ReportDocument();

            report.Load(System.IO.Path.Combine(Application.StartupPath, "reports", "categ.rpt"));

            report.SetDataSource(result.Data.Table);

            crystalReportViewer1.ReportSource = report;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }
}
