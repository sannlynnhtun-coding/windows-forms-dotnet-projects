using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockReturns;

namespace InventorySystem;

public partial class frmReturn
{
    private void txttransactionid_TextChanged(object sender, EventArgs e)
    {
        #region txttransactionid Text Changed

        dtCus_addedlist.Rows.Clear();

        txtreturn_name.Clear();

        txtreturn_address.Clear();

        dtgCus_itemlist.DataSource = null;

        var customer = services.GetRequiredService<StockReturnsGetReturnCustomerService>().GetReturnCustomer(
            new(
            txttransactionid.Text));

        if (customer.IsError)
        {
            if (customer.IsSystemError)
                MessageBox.Show(customer.Message);

            return;
        }

        var row = customer.Data.Table.Rows[0];

        txtreturn_name.Text = Convert.ToString(row["FIRSTNAME"]) + " " + Convert.ToString(row["LASTNAME"]);

        txtreturn_address.Text = Convert.ToString(row["ADDRESS"]);

        LoadReturnableStock();

        #endregion
    }
}
