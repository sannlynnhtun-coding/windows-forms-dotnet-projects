using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmStockOut : Form
{
    private readonly IServiceProvider services;

    public frmStockOut() : this(AppServices.Provider)
    {
    }

    public frmStockOut(IServiceProvider services)
    {
        #region Initialize frm Stock Out

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public frmStockOut(string customer) : this(AppServices.Provider)
    {
        #region Initialize frm Stock Out

        txt_cusid.Text = customer;

        #endregion
    }

    private void dtgCus_itemlist_DoubleClick(object sender, EventArgs e)
    {
        #region dtg Cus itemlist Double Click

        var row = dtgCus_itemlist.CurrentRow;

        if (row is null)
            return;

        string id = Convert.ToString(row.Cells[0].Value);

        if (dtCus_addedlist.Rows.Cast<DataGridViewRow>().Any(r => Convert.ToString(r.Cells[0].Value) == id))
        {
            MessageBox.Show("Item is already in the cart.");

            return;
        }

        dtCus_addedlist.Rows.Add(id, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, 1, row.Cells[3].Value);

        #endregion
    }

    private void dtCus_addedlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        #region dt Cus addedlist Cell End Edit

        if (e.RowIndex < 0)
            return;

        var row = dtCus_addedlist.Rows[e.RowIndex];

        if (int.TryParse(Convert.ToString(row.Cells[4].Value), out int qty)
            && decimal.TryParse(Convert.ToString(row.Cells[3].Value), out decimal price))
        {
            try
            {
                row.Cells[5].Value = checked(qty * price);
            }
            catch (OverflowException)
            {
                row.Cells[5].Value = "";
            }
        }

        #endregion
    }

    private void btnCus_Remove_Click(object sender, EventArgs e)
    {
        #region btn Cus Remove Click

        if (dtCus_addedlist.CurrentRow is not null)
            dtCus_addedlist.Rows.Remove(dtCus_addedlist.CurrentRow);

        #endregion
    }

    private void btnCus_clear_Click(object sender, EventArgs e) => dtCus_addedlist.Rows.Clear();

    private void Button2_Click(object sender, EventArgs e) => Close();

    private void btnviewStockout_Click(object sender, EventArgs e) => services
        .GetRequiredService<frmListStockout>()
        .Show(this);
}
