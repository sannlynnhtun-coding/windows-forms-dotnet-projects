using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER : Form
{
    private readonly IServiceProvider services;

    public CALLRECORDER() : this(AppServices.Provider)
    {
    }

    public CALLRECORDER(IServiceProvider services)
    {
        #region Initialize CALLRECORDER

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void Reset()
    {
        #region Clear

        this.ClearInputFields();

        lblcustid.Text = "0";

        lblEmployeeid.Text = "0";

        btnSave.Enabled = true;

        btnUpdate.Enabled = false;

        btnDelete.Enabled = false;

        LoadNumber();

        LoadChoices();

        #endregion
    }

    private void btnNew_Click(object sender, EventArgs e) => Reset();

    private void btnClose_Click(object sender, EventArgs e)
    {
        #region btn Close Click

        Close();

        #endregion
    }

    private void CALLRECORDER_Load(object sender, EventArgs e)
    {
    }

    private void cmbcalltype_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmbcalltype Key Down

        if (e.KeyData == Keys.Enter)
            cmbWarantyStatus.Focus();

        #endregion
    }

    private void cmbWarantyStatus_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Waranty Status Key Down

        if (e.KeyData == Keys.Enter)
            cmbCallOf.Focus();

        #endregion
    }

    private void cmbCallOf_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Call Of Key Down

        if (e.KeyData == Keys.Enter)
            cmbCustomer.Focus();

        #endregion
    }

    private void txtConcernPerson_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Concern Person Key Down

        if (e.KeyData == Keys.Enter)
            txtSite.Focus();

        #endregion
    }

    private void txtSite_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Site Key Down

        if (e.KeyData == Keys.Enter)
            txtMobileNo1.Focus();

        #endregion
    }

    private void txtMobileNo1_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Mobile No1 Key Down

        if (e.KeyData == Keys.Enter)
            txtitemno.Focus();

        #endregion
    }

    private void txtitemno_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtitemno Key Down

        if (e.KeyData == Keys.Enter)
            cmbItemName.Focus();

        #endregion
    }

    private void txtSerialNo_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Serial No Key Down

        if (e.KeyData == Keys.Enter)
            txtModelNo.Focus();

        #endregion
    }

    private void txtModelNo_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Model No Key Down

        if (e.KeyData == Keys.Enter)
            txtOtherDetail.Focus();

        #endregion
    }

    private void txtOtherDetail_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Other Detail Key Down

        if (e.KeyData == Keys.Enter)
            txtProblem.Focus();

        #endregion
    }

    private void txtProblem_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Problem Key Down

        if (e.KeyData == Keys.Enter)
            cmbEmployeeName.Focus();

        #endregion
    }

    private void dtpVisitDate_KeyDown(object sender, KeyEventArgs e)
    {
        #region dtp Visit Date Key Down

        if (e.KeyData == Keys.Enter)
            dtpVisitTime.Focus();

        #endregion
    }

    private void dtpVisitTime_KeyDown(object sender, KeyEventArgs e)
    {
        #region dtp Visit Time Key Down

        if (e.KeyData == Keys.Enter)
            cmbCallStatus.Focus();

        #endregion
    }

    private void cmbCallStatus_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Call Status Key Down

        if (e.KeyData == Keys.Enter)
            txtProblemFound.Focus();

        #endregion
    }

    private void txtProblemFound_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Problem Found Key Down

        if (e.KeyData == Keys.Enter)
            txtCharges.Focus();

        #endregion
    }

    private void txtCharges_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Charges Key Down

        if (e.KeyData == Keys.Enter)
            txtAgainstBillNo.Focus();

        #endregion
    }

    private void txtAgainstBillNo_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Against Bill No Key Down

        if (e.KeyData == Keys.Enter)
            txtBillAmount.Focus();

        #endregion
    }

    private void txtBillAmount_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Bill Amount Key Down

        if (e.KeyData == Keys.Enter)
            txtPaidAmount.Focus();

        #endregion
    }

    private void txtApproExpences_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Appro Expences Key Down

        if (e.KeyData == Keys.Enter)
            txtRepairDetail.Focus();

        #endregion
    }

    private void txtRepairDetail_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Repair Detail Key Down

        if (e.KeyData == Keys.Enter)
            txtRemarks.Focus();

        #endregion
    }

    private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Remarks Key Down

        if (e.KeyData == Keys.Enter)
            btnSave.Focus();

        #endregion
    }

    private void txtPaidAmount_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Paid Amount Key Down

        if (e.KeyData == Keys.Enter)
            txtApproExpences.Focus();

        #endregion
    }
}
