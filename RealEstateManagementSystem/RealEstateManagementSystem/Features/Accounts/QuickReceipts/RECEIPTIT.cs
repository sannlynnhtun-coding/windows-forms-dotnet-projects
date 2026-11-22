using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.QuickReceipts;

namespace RealEstateManagementSystem;

public partial class RECEIPTIT : Form
{
    private readonly IServiceProvider services;

    public RECEIPTIT() : this(AppServices.Provider)
    {
    }

    public RECEIPTIT(IServiceProvider services)
    {
        #region Initialize RECEIPTIT

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private int postingId;

    public void Reset()
    {
        #region Clear

        this.ClearInputFields();

        cmbCustomer.Text = "";

        cmbpaymentmode.Text = "Cash";

        btn_save.Enabled = true;

        btn_delete.Enabled = false;

        btn_update.Enabled = false;

        LoadChoices();

        LoadNumber();

        #endregion
    }

    private void btn_new_Click(object sender, EventArgs e) => Reset();

    public void print()
    {
        #region Validate input

        if (postingId <= 0
            || MessageBox.Show("Print this receipt?", "Receipt", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        #endregion

        #region Prepare result

        var result = services.GetRequiredService<QuickReceiptsGetQuickReceiptReportService>().GetQuickReceiptReport(
            new(
            lblpath.Text,
            postingId));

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
            var report = new CrystalReport.QuickReceipt();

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

    private void cmbpaymentmode_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmbpaymentmode Key Down

        if (e.KeyData == Keys.Enter)
            txttotalamount.Focus();

        #endregion
    }

    private void dtpChequeDate_KeyDown(object sender, KeyEventArgs e)
    {
        #region dtp Cheque Date Key Down

        if (e.KeyData == Keys.Enter)
            txtChequeno.Focus();

        #endregion
    }

    private void txtChequeno_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Chequeno Key Down

        if (e.KeyData == Keys.Enter)
            txttotalamount.Focus();

        #endregion
    }

    private void txttotalamount_KeyDown(object sender, KeyEventArgs e)
    {
        #region txttotalamount Key Down

        if (e.KeyData == Keys.Enter)
            txt_extra1.Focus();

        #endregion
    }

    private void txt_extra1_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt extra1 Key Down

        if (e.KeyData == Keys.Enter)
            btn_save.Focus();

        #endregion
    }
}
