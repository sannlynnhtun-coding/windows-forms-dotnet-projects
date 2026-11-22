using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmItems : Form
{
    private readonly IServiceProvider services;

    public frmItems() : this(AppServices.Provider)
    {
    }

    public frmItems(IServiceProvider services)
    {
        #region Initialize frm Items

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private DataTable items = new();

    private int inc;

    private void frmItems_Load(object sender, EventArgs e) => btnnew_Click(sender, e);

    private void btnnew_Click(object sender, EventArgs e)
    {
        #region btnnew Click

        pnl_stockmaster.ClearInputFields();

        txtitemid.Clear();

        btnadd.Visible = false;

        inc = 0;

        txtsearch_TextChanged(sender, e);

        LoadChoices();

        #endregion
    }

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void cbotype_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void txtitemid_TextChanged(object sender, EventArgs e)
    {
    }

    private void Render(DataRow r)
    {
        #region Configure txtitemid

        txtitemid.Text = Convert.ToString(r["ITEMID"]);

        txtname.Text = Convert.ToString(r["NAME"]);

        txtdescription.Text = Convert.ToString(r["DESCRIPTION"]);

        txtprice.Text = Convert.ToString(r["PRICE"]);

        cbotype.Text = Convert.ToString(r["TYPE"]);

        txtqty.Text = Convert.ToString(r["QTY"]);

        cbounit.Text = Convert.ToString(r["UNIT"]);

        #endregion
    }

    public void navigate_records(int index)
    {
        #region navigate records

        if (items.Rows.Count == 0)
            return;

        inc = Math.Clamp(index, 0, items.Rows.Count - 1);

        Render(items.Rows[inc]);

        lblinc.Text = (inc + 1).ToString();

        #endregion
    }

    private void btnfirst_Click(object sender, EventArgs e) => navigate_records(0);

    private void btnlast_Click(object sender, EventArgs e) => navigate_records(items.Rows.Count - 1);

    private void btnprev_Click(object sender, EventArgs e) => navigate_records(inc - 1);

    private void btnnext_Click(object sender, EventArgs e) => navigate_records(inc + 1);
}
