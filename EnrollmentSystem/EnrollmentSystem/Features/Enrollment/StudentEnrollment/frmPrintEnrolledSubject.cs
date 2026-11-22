using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Features.Enrollment.StudentEnrollment;

namespace EnrollmentSystem;

public partial class frmPrintEnrolledSubject : Form
{
    private readonly IServiceProvider services;

    public frmPrintEnrolledSubject() : this(AppServices.Provider)
    {
    }

    public frmPrintEnrolledSubject(IServiceProvider services)
    {
        #region Initialize frm Print Enrolled Subject

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string studentId = "";

    public frmPrintEnrolledSubject(string id, IServiceProvider services) : this(services)
    {
        #region Initialize frm Print Enrolled Subject

        studentId = id;

        #endregion
    }

    public frmPrintEnrolledSubject(string id) : this(id, AppServices.Provider)
    {
    }

    private void frmPrintEnrolledSubject_Load(object sender, EventArgs e)
    {
        #region frm Print Enrolled Subject Load

        var result = services
            .GetRequiredService<StudentEnrollmentGetEnrolledSubjectsReportService>()
            .GetEnrolledSubjectsReport(
            new(
            studentId));

        if (result.IsSuccess)
            Render(result.Data.Table, "cashiercopy");
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void Render(DataTable table, string template)
    {
        #region Render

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
}
