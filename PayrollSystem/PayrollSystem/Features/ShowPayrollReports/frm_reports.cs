using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;
using PayrollSystem.Features.GetWeeklyPayrollReport;
using PayrollSystem.Features.GetPayslipReport;

namespace PayrollSystem;

public partial class frm_reports : Form
{
    private readonly GetWeeklyPayrollReportService weekly;

    private readonly GetPayslipReportService payslip;

    public frm_reports() : this(AppServices.Provider)
    {
    }

    public frm_reports(IServiceProvider services)
    {
        #region Initialize frm reports

        weekly = services.GetRequiredService<GetWeeklyPayrollReportService>();

        payslip = services.GetRequiredService<GetPayslipReportService>();

        InitializeComponent();

        #endregion
    }

    private void RenderReport(DataTable table, string name)
    {
        #region Render Report

        try
        {
            var document = new DesktopMigration.Reporting.ReportDocument();

            document.Load(Path.Combine(AppContext.BaseDirectory, "report", name + ".rpt"));

            document.SetDataSource(table);

            crystalReportViewer1.ReportSource = document;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }
}
