using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;
using LibraryManagementSystem.Features.GetBookCatalogReport;
using LibraryManagementSystem.Features.GetBookCopyCountReport;
using LibraryManagementSystem.Features.GetBorrowedBooksReport;
using LibraryManagementSystem.Features.GetReturnedBooksReport;
using LibraryManagementSystem.Features.GetOverdueBooksReport;

namespace LibraryManagementSystem;

public partial class frmReport : Form
{
    private readonly GetBookCatalogReportService catalog;

    private readonly GetBookCopyCountReportService copies;

    private readonly GetBorrowedBooksReportService borrowed;

    private readonly GetReturnedBooksReportService returned;

    private readonly GetOverdueBooksReportService overdue;

    public frmReport() : this(AppServices.Provider)
    {
    }

    public frmReport(IServiceProvider services)
    {
        #region Initialize frm Report

        catalog = services.GetRequiredService<GetBookCatalogReportService>();

        copies = services.GetRequiredService<GetBookCopyCountReportService>();

        borrowed = services.GetRequiredService<GetBorrowedBooksReportService>();

        returned = services.GetRequiredService<GetReturnedBooksReportService>();

        overdue = services.GetRequiredService<GetOverdueBooksReportService>();

        InitializeComponent();

        #endregion
    }

    private void Render(DataTable table, string template)
    {
        #region Render

        try
        {
            var document = new DesktopMigration.Reporting.ReportDocument();

            document.Load(Path.Combine(AppContext.BaseDirectory, "report", template + ".rpt"));

            document.SetDataSource(table);

            crystalReportViewer1.ReportSource = document;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }

    private void frmReport_Load(object sender, EventArgs e)
    {
    }

    private void ShowSelectedReport(string period)
    {
        #region Show Selected Report

        switch (cboStatus.Text)
        {
            case "Borrowed":
                ShowBorrowedReport(period);
                break;

            case "Returned":
                ShowReturnedReport(period);
                break;

            case "Overdue":
                ShowOverdueReport(period);
                break;
        }

        #endregion
    }

    private void rdoDaily_CheckedChanged(object sender, EventArgs e)
    {
        #region rdo Daily Checked Changed

        if (rdoDaily.Checked)
            ShowSelectedReport("Daily");

        #endregion
    }

    private void rdoWeekly_CheckedChanged(object sender, EventArgs e)
    {
        #region rdo Weekly Checked Changed

        if (rdoWeekly.Checked)
            ShowSelectedReport("Weekly");

        #endregion
    }

    private void rdoMonthly_CheckedChanged(object sender, EventArgs e)
    {
        #region rdo Monthly Checked Changed

        if (rdoMonthly.Checked)
            ShowSelectedReport("Monthly");

        #endregion
    }

    private void btn_preview_Click(object sender, EventArgs e) => ShowSelectedReport("DateRange");
}
