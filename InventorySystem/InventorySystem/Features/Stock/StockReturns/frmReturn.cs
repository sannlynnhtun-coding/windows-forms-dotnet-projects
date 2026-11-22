using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;

namespace InventorySystem;

public partial class frmReturn : Form
{
    private readonly IServiceProvider services;

    public frmReturn() : this(AppServices.Provider)
    {
    }

    public frmReturn(IServiceProvider services)
    {
        #region Initialize frm Return

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void btnreturnadd_Click(object sender, EventArgs e)
    {
        #region btnreturnadd Click

        var row = dtgCus_itemlist.CurrentRow;

        if (row is null)
            return;

        string id = Convert.ToString(row.Cells[7].Value);

        if (dtCus_addedlist.Rows.Cast<DataGridViewRow>().Any(r => Convert.ToString(r.Cells[6].Value) == id))
        {
            MessageBox.Show("Item is already in the cart.");

            return;
        }

        dtCus_addedlist.Rows.Add(
            row.Cells[0].Value,
            row.Cells[1].Value,
            row.Cells[2].Value,
            row.Cells[3].Value,
            row.Cells[5].Value,
            row.Cells[6].Value,
            row.Cells[7].Value);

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

    private void btnreturn_remove_Click(object sender, EventArgs e)
    {
        #region btnreturn remove Click

        if (dtCus_addedlist.CurrentRow is not null)
            dtCus_addedlist.Rows.Remove(dtCus_addedlist.CurrentRow);

        #endregion
    }

    private void btnreturn_clear_Click(object sender, EventArgs e) => dtCus_addedlist.Rows.Clear();

    private void Button1_Click(object sender, EventArgs e) => Close();

    private void btnvewlreturn_Click(object sender, EventArgs e) => services.GetRequiredService<frmListReturned>().Show(
        this);
}
