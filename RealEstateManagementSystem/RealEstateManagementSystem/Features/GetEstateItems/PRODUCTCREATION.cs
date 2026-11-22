using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class PRODUCTCREATION : Form
{
    private readonly IServiceProvider services;

    public PRODUCTCREATION() : this(AppServices.Provider)
    {
    }

    public PRODUCTCREATION(IServiceProvider services)
    {
        #region Initialize PRODUCTCREATION

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private static void Fill(ComboBox control, DataTable table, int column)
    {
        #region Prepare operation data

        string selected = control.Text;

        #endregion

        #region Apply operation changes

        control.Items.Clear();

        #endregion

        #region Process items

        foreach (DataRow row in table.Rows)
            control.Items.Add(Convert.ToString(row[column]));

        #endregion

        #region Apply operation changes

        control.Text = selected;

        #endregion
    }

    public void group() => LoadLookups();

    public void taxresete() => LoadLookups();

    public void productcompanyresete() => LoadLookups();

    public void unitresete() => LoadLookups();

    public void batch()
    {
    }

    public void Reset()
    {
        #region Apply operation changes

        FormUi.Clear(this);

        checkBox1.Checked = false;

        txtOpStock.Text = "0";

        txtOpStockValue.Text = "0";

        txtMinimumQty.Text = "0";

        txtConversionFactor.Text = "0";

        LoadLookups();

        LoadNumber();

        GRIDFILL();

        btnSave.Enabled = true;

        btnUpdate.Enabled = false;

        btnDelete.Enabled = false;

        #endregion
    }

    public void GRIDFILL() => btnSearch_Click(this, EventArgs.Empty);

    private void btnNew_Click(object sender, EventArgs e) => Reset();

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void btnAu_Click(object sender, EventArgs e)
    {
        #region btn Au Click

        label10.Visible = true;

        label11.Visible = true;

        cmbAltUnit.Visible = true;

        txtConversionFactor.Visible = true;

        #endregion
    }

    private void button3_Click(object sender, EventArgs e)
    {
        #region button3 Click

        new UNIT(this, services).Show(this);

        #endregion
    }

    private void btnAd_Click(object sender, EventArgs e)
    {
    }

    private void button2_Click(object sender, EventArgs e)
    {
        #region button2 Click

        new TAX(this, services).Show(this);

        #endregion
    }

    private void button1_Click(object sender, EventArgs e)
    {
        #region button1 Click

        new PRODUCTCOMPANY(this, services).Show(this);

        #endregion
    }

    private void txtOpStock_Leave(object sender, EventArgs e)
    {
    }

    private void txtItemName_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Item Name Key Down

        if (e.KeyData == Keys.Enter)
            cmbGroup.Focus();

        #endregion
    }

    private void cmbCompany_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Company Key Down

        if (e.KeyData == Keys.Enter)
            cmbTax.Focus();

        #endregion
    }

    private void cmbUnit_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Unit Key Down

        if (e.KeyData == Keys.Enter)
            txtPurchaseRate.Focus();

        #endregion
    }

    private void txtPurchaseRate_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Purchase Rate Key Down

        if (e.KeyData == Keys.Enter)
            txtSaleRate.Focus();

        #endregion
    }

    private void txtSaleRate_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Sale Rate Key Down

        if (e.KeyData == Keys.Enter)
            txtMrp.Focus();

        #endregion
    }

    private void txtMrp_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Mrp Key Down

        if (e.KeyData == Keys.Enter)
            txtMinimumQty.Focus();

        #endregion
    }

    private void txtMinimumQty_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Minimum Qty Key Down

        if (e.KeyData == Keys.Enter)
            txtOpStock.Focus();

        #endregion
    }

    private void txtOpStock_KeyDown(object sender, KeyEventArgs e)
    {
        #region txt Op Stock Key Down

        if (e.KeyData == Keys.Enter)
            btnSave.Focus();

        #endregion
    }

    private void btnAd_Click_1(object sender, EventArgs e)
    {
        #region btn Ad Click 1

        new GROUP(this, services).Show(this);

        #endregion
    }

    private void btnAd_KeyDown(object sender, KeyEventArgs e)
    {
    }

    private void cmbGroup_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Group Key Down

        if (e.KeyData == Keys.Enter)
            cmbCompany.Focus();

        if (e.KeyData == Keys.F3)
            new GROUP(this, services).Show(this);

        #endregion
    }

    private void cmbCompany_KeyDown_1(object sender, KeyEventArgs e)
    {
        #region cmb Company Key Down 1

        if (e.KeyData == Keys.Enter)
            cmbTax.Focus();

        if (e.KeyData == Keys.F3)
            new PRODUCTCOMPANY(this, services).Show(this);

        #endregion
    }

    private void cmbTax_KeyDown_1(object sender, KeyEventArgs e)
    {
        #region cmb Tax Key Down 1

        if (e.KeyData == Keys.Enter)
            cmbUnit.Focus();

        if (e.KeyData == Keys.F3)
            new TAX(this, services).Show(this);

        #endregion
    }

    private void cmbUnit_KeyDown_1(object sender, KeyEventArgs e)
    {
        #region cmb Unit Key Down 1

        if (e.KeyData == Keys.Enter)
            txtPurchaseRate.Focus();

        if (e.KeyData == Keys.F3)
            new UNIT(this, services).Show(this);

        #endregion
    }

    private void cmbAltUnit_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Alt Unit Key Down

        if (e.KeyData == Keys.Enter)
            txtPurchaseRate.Focus();

        if (e.KeyData == Keys.F3)
            new UNIT(this, services).Show(this);

        #endregion
    }

    private void PRODUCTCREATION_FormClosed(object sender, FormClosedEventArgs e)
    {
    }
}
