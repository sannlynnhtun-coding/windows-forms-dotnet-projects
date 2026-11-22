using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmReport : Form
{
    private readonly IServiceProvider services;

    public frmReport() : this(AppServices.Provider)
    {
    }

    public frmReport(IServiceProvider services)
    {
        #region Initialize frm Report

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmReport_Load(object sender, EventArgs e)
    {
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
