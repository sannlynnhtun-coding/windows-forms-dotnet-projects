using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmPrint : Form
{
    public frmPrint()
    {
        #region Initialize frm Print

        InitializeComponent();

        #endregion
    }

    public frmPrint(DataTable table, string template) : this()
    {
        #region Initialize frm Print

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

    private void frmPrint_Load(object sender, EventArgs e)
    {
    }
}
