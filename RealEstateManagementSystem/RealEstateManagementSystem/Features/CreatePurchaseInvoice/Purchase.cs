using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;

namespace RealEstateManagementSystem;

public partial class Purchase : Form
{
    private readonly IServiceProvider services;

    public Purchase() : this(AppServices.Provider)
    {
    }

    public Purchase(IServiceProvider services)
    {
        #region Initialize Purchase

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private sealed record DraftLine(
        int ItemId,
        string Name,
        string Serial,
        string Model,
        string Quantity,
        string Rate,
        string TaxPercent,
        string DiscountPercent,
        decimal Basic,
        decimal Tax,
        decimal Net,
        decimal Discount,
        decimal Amount);

    private readonly List<DraftLine> draft = new();

    private string taxPercent = "0";

    private bool rendering;

    private int lastSaved;

    public void itemresete() => LoadChoices();

    public void supplierresete() => LoadChoices();

    public void Reset()
    {
        #region Apply operation changes

        draft.Clear();

        FormUi.Clear(this);

        txtqty.Text = "1";

        txtdiscper.Text = "0";

        txtdiscount.Text = "0";

        LoadChoices();

        LoadNumber();

        GetData();

        btnSave.Enabled = true;

        btnDelete.Enabled = false;

        btnUpdate.Enabled = false;

        #endregion
    }

    public void GetData()
    {
        #region Validate input

        if (rendering)
            return;

        #endregion

        #region Apply operation changes

        rendering = true;

        #endregion

        #region Execute operation and handle failures

        try
        {
            dgwSales.AllowUserToAddRows = false;
            dgwSales.ReadOnly = true;

            dgwSales.Rows.Clear();

            int index = 0;

            foreach (var line in draft)
                dgwSales.Rows.Add(
                    ++index,
                    line.ItemId,
                    line.Name,
                    line.Serial,
                    line.Model,
                    line.Quantity,
                    line.Rate,
                    line.Basic,
                    line.Tax,
                    line.Net,
                    line.Discount,
                    line.Amount);

            RefreshTotals();
        }
        finally
        {
            rendering = false;
        }

        #endregion
    }

    private void btnNew_Click(object sender, EventArgs e) => Reset();

    private void cmbitemname_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmbitemname Key Down

        if (e.KeyData == Keys.Enter)
        {
            LoadSelectedItem();

            txtSerialNo.Focus();
        }

        #endregion
    }

    private void txtprice_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtprice Key Down

        if (e.KeyData == Keys.Enter)
        {
            RecalculateLine();

            txtdiscount.Focus();
        }

        #endregion
    }

    private void txtdiscount_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtdiscount Key Down

        if (e.KeyData == Keys.Enter)
            AddLine();

        #endregion
    }

    private void txtdiscount_TextChanged(object sender, EventArgs e) => RecalculateLine();

    private void txtdiscper_TextChanged(object sender, EventArgs e) => RecalculateLine();

    private void btnAd_Click(object sender, EventArgs e)
    {
        #region btn Ad Click

        var screen = services.GetRequiredService<PRODUCTCREATION>();

        screen.lblpath.Text = lblpath.Text;

        screen.Show(this);

        screen.Reset();

        #endregion
    }

    private void txtitemno_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtitemno Key Down

        if (e.KeyData == Keys.Enter)
            cmbitemname.Focus();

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
            txtqty.Focus();

        #endregion
    }

    private void txtqty_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtqty Key Down

        if (e.KeyData == Keys.Enter)
            txtprice.Focus();

        #endregion
    }

    private void dtpCreditDate_KeyDown(object sender, KeyEventArgs e)
    {
        #region dtp Credit Date Key Down

        if (e.KeyData == Keys.Enter)
            btnSave.Focus();

        #endregion
    }

    private void txtdiscper_KeyDown(object sender, KeyEventArgs e)
    {
        #region txtdiscper Key Down

        if (e.KeyData == Keys.Enter)
            txtdiscount.Focus();

        #endregion
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        #region btn Close Click

        Close();

        #endregion
    }

    private void lblchange_TextChanged(object sender, EventArgs e)
    {
    }
}
