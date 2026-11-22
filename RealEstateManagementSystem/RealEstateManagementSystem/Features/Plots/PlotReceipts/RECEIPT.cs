using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotReceipts;

namespace RealEstateManagementSystem;

public partial class RECEIPT : Form
{
    private readonly IServiceProvider services;

    public RECEIPT() : this(AppServices.Provider)
    {
    }

    public RECEIPT(IServiceProvider services)
    {
        #region Initialize RECEIPT

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private DataTable plotChoices = new();

    private void cmbPlotNo_Leave(object sender, EventArgs e)
    {
        #region cmb Plot No Leave

        cmbSurveyNo.Items.Clear();

        foreach (string value in plotChoices
            .AsEnumerable()
            .Where(row => Convert.ToString(row["PLOTNO"]) == cmbPlotNo.Text)
            .Select(row => Convert.ToString(row["SURVEYNO"]))
            .Distinct())
            cmbSurveyNo.Items.Add(value);

        #endregion
    }

    private void cmbSurveyNo_Leave(object sender, EventArgs e)
    {
        #region cmb Survey No Leave

        cmbPlotSellId.Items.Clear();

        foreach (DataRow row in plotChoices.Rows)
            if (Convert.ToString(row["PLOTNO"]) == cmbPlotNo.Text
                && Convert.ToString(row["SURVEYNO"]) == cmbSurveyNo.Text)
                cmbPlotSellId.Items.Add(Convert.ToString(row["PLOTSELLID"]));

        if (cmbPlotSellId.Items.Count == 1)
            cmbPlotSellId.SelectedIndex = 0;

        #endregion
    }

    private int lastSaved;

    public void Reset()
    {
        #region Clear

        this.ClearInputFields();

        cmbCustomer.Text = "";

        cmbPlotNo.Text = "";

        cmbSurveyNo.Text = "";

        cmbPlotSellId.Text = "";

        cmbInstallmentNo.Text = "";

        cmbpaymentmode.Text = "Cash";

        btn_save.Enabled = true;

        btn_update.Enabled = false;

        btn_delete.Enabled = false;

        LoadCustomers();

        LoadNumber();

        #endregion
    }

    private void btn_new_Click(object sender, EventArgs e) => Reset();

    private void cmbInstallmentNo_Leave(object sender, EventArgs e) => installmentbalamount();

    public void installmentbalamount()
    {
        #region Try parse

        int.TryParse(cmbPlotSellId.Text, out int plot);

        int.TryParse(cmbInstallmentNo.Text, out int number);

        #endregion

        #region Prepare result

        var result = services
            .GetRequiredService<PlotReceiptsGetPlotInstallmentBalanceService>()
            .GetPlotInstallmentBalance(
            new(
            lblpath.Text,
            plot,
            number));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Configure dtpinstallmentdate

        dtpinstallmentdate.Value = result.Data.Date;

        txtinstallmentamount.Text = result.Data.Amount.ToString();

        txtRemainingamount.Text = result.Data.Remaining.ToString();

        #endregion
    }

    private void cmbpaymentmode_Leave(object sender, EventArgs e)
    {
        #region cmbpaymentmode Leave

        bool cheque = cmbpaymentmode.Text == "Cheque";

        label1.Visible = cheque;

        label4.Visible = cheque;

        dtpChequeDate.Visible = cheque;

        txtChequeno.Visible = cheque;

        #endregion
    }

    private void btnAd_Click(object sender, EventArgs e)
    {
        #region btn Ad Click

        var screen = services.GetRequiredService<CUSTOMER>();

        screen.lblpath.Text = lblpath.Text;

        screen.Show(this);

        screen.Reset();

        #endregion
    }

    private void cmbCustomer_KeyUp(object sender, KeyEventArgs e)
    {
        #region cmb Customer Key Up

        if (e.KeyCode == Keys.F3)
            btnAd_Click(sender, e);

        #endregion
    }

    public void print()
    {
        #region Validate input

        if (lastSaved <= 0
            || MessageBox.Show("Print this receipt?", "Receipt", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        #endregion

        #region Prepare result

        var result = services.GetRequiredService<PlotReceiptsGetPlotReceiptReportService>().GetPlotReceiptReport(
            new(
            lblpath.Text,
            lastSaved));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Execute operation and handle failures

        try
        {
            var report = new rptReceipt();

            report.SetDataSource(result.Data.Data);

            var screen = services.GetRequiredService<frmReport>();

            screen.crystalReportViewer1.ReportSource = report;

            screen.Show(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        Close();

        #endregion
    }

    private void RECEIPT_Load(object sender, EventArgs e)
    {
    }

    private void txttotalamount_TextChanged(object sender, EventArgs e)
    {
    }

    private void txttotalamount_Leave(object sender, EventArgs e)
    {
    }
}
