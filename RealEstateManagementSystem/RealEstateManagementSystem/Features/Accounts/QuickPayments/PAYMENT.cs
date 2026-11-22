using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class PAYMENT : Form
{
    private readonly IServiceProvider services;

    public PAYMENT() : this(AppServices.Provider)
    {
    }

    public PAYMENT(IServiceProvider services)
    {
        #region Initialize PAYMENT

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private int postingId;

    public void Reset()
    {
        #region Clear

        this.ClearInputFields();

        cmbSupplier.Text = "";

        cmbpaymentmode.Text = "Cash";

        btn_save.Enabled = true;

        btn_delete.Enabled = false;

        btn_update.Enabled = false;

        LoadChoices();

        LoadNumber();

        #endregion
    }

    private void btn_new_Click(object sender, EventArgs e) => Reset();

    private void dtpReceiptDate_ValueChanged(object sender, EventArgs e)
    {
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
