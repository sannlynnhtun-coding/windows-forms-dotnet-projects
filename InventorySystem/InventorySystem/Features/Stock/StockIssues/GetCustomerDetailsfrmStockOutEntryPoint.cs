using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockIssues;

namespace InventorySystem;

public partial class frmStockOut
{
    private void txt_cusid_TextChanged(object sender, EventArgs e)
    {
        #region txt cusid Text Changed

        var result = services.GetRequiredService<StockIssuesGetCustomerDetailsService>().GetCustomerDetails(
            new(
            txt_cusid.Text));

        txtCus_fname.Clear();

        txtCus_lname.Clear();

        if (result.IsSuccess)
        {
            var row = result.Data.Table.Rows[0];

            txtCus_fname.Text = Convert.ToString(row["FIRSTNAME"]);

            txtCus_lname.Text = Convert.ToString(row["LASTNAME"]);
        }
        else if (result.IsSystemError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
