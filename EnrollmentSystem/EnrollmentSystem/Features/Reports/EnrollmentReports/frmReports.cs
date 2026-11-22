using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using EnrollmentSystem.Shared.AcademicLookups;

namespace EnrollmentSystem;

public partial class frmReports : Form
{
    private readonly IServiceProvider services;

    public frmReports() : this(AppServices.Provider)
    {
    }

    public frmReports(IServiceProvider services)
    {
        #region Initialize frm Reports

        this.services = services;

        InitializeComponent();

        cboLevel.SelectedIndexChanged += (sender, e) => LoadSections();

        #endregion
    }

    private void frmReports_Load(object sender, EventArgs e)
    {
        #region frm Reports Load

        var resultcboLevel = services.GetRequiredService<AcademicLookupsGetLevelsService>().GetLevels(new(""));

        if (resultcboLevel.IsSuccess)
        {
            cboLevel.Items.Clear();

            foreach (DataRow row in resultcboLevel.Data.Table.Rows)
                cboLevel.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcboLevel.Message);

        var resultcbosy = services.GetRequiredService<AcademicLookupsGetAcademicYearsService>().GetAcademicYears(
            new(""));

        if (resultcbosy.IsSuccess)
        {
            cbosy.Items.Clear();

            foreach (DataRow row in resultcbosy.Data.Table.Rows)
                cbosy.Items.Add(Convert.ToString(row[1]));
        }
        else
            MessageBox.Show(resultcbosy.Message);

        LoadSections();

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
