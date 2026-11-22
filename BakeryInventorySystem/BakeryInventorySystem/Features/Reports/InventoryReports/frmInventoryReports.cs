using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;

namespace BakeryInventorySystem;

public partial class frmInventoryReports : Form
{
    private readonly IServiceProvider services;

    public frmInventoryReports() : this(AppServices.Provider)
    {
    }

    public frmInventoryReports(IServiceProvider services)
    {
        #region Initialize frm Inventory Reports

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private string period = "All";

    private bool switching;

    private DataTable displayed;

    private string template;

    private void frmInventoryReports_Load(object sender, EventArgs e) => RefreshDisplay();

    private void RefreshDisplay()
    {
        #region Validate input

        if (switching)
            return;

        #endregion

        #region Process conditional steps

        if (rdoProduct.Checked)
            LoadProducts();
        else if (rdoStockIn.Checked)
            LoadReceipts();
        else if (rdoStockOut.Checked)
            LoadIssues();

        #endregion
    }

    private void Display(DataTable table, string report)
    {
        #region Configure displayed

        displayed = table;

        template = report;

        dtglist.BindTable(table);

        LBLLIST.Text = (rdoProduct.Checked ? "Products" : rdoStockIn.Checked ? "Stock-In" : "Sold") + " (" + cboCateg.Text + ") - " + period;

        #endregion
    }

    private void ChooseKind(RadioButton selected)
    {
        #region Validate input

        if (switching || !selected.Checked)
            return;

        #endregion

        #region Configure switching

        switching = true;

        rdoProduct.Checked = selected == rdoProduct;

        rdoStockIn.Checked = selected == rdoStockIn;

        rdoStockOut.Checked = selected == rdoStockOut;

        rdoToday.Checked = false;

        rdoWeekly.Checked = false;

        rdoMonthly.Checked = false;

        period = "All";

        switching = false;

        RefreshDisplay();

        #endregion
    }

    private void rdoProduct_CheckedChanged(object sender, EventArgs e) => ChooseKind(rdoProduct);

    private void rdoStockIn_CheckedChanged(object sender, EventArgs e) => ChooseKind(rdoStockIn);

    private void rdoStockOut_CheckedChanged(object sender, EventArgs e) => ChooseKind(rdoStockOut);

    private void ChoosePeriod(RadioButton selected, string value)
    {
        #region Validate input

        if (switching || !selected.Checked)
            return;

        #endregion

        #region Configure switching

        switching = true;

        rdoToday.Checked = selected == rdoToday;

        rdoWeekly.Checked = selected == rdoWeekly;

        rdoMonthly.Checked = selected == rdoMonthly;

        switching = false;

        period = value;

        RefreshDisplay();

        #endregion
    }

    private void rdoToday_CheckedChanged(object sender, EventArgs e) => ChoosePeriod(rdoToday, "Today");

    private void rdoWeekly_CheckedChanged(object sender, EventArgs e) => ChoosePeriod(rdoWeekly, "Weekly");

    private void rdoMonthly_CheckedChanged(object sender, EventArgs e) => ChoosePeriod(rdoMonthly, "Monthly");

    private void btnSearch_Click(object sender, EventArgs e)
    {
        #region btn Search Click

        if (rdoProduct.Checked)
            rdoStockOut.Checked = true;

        switching = true;

        rdoToday.Checked = false;

        rdoWeekly.Checked = false;

        rdoMonthly.Checked = false;

        switching = false;

        period = "Range";

        RefreshDisplay();

        #endregion
    }

    private void BTNSEARCHGRID_Click(object sender, EventArgs e) => RefreshDisplay();

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void btnpreview_Click(object sender, EventArgs e)
    {
        #region btnpreview Click

        if (displayed is null || template is null)
            return;

        services.GetRequiredService<Func<DataTable, string, frmPrint>>()(displayed.Copy(), template).Show(this);

        #endregion
    }
}
