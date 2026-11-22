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
    private void btnreturn_save_Click(object sender, EventArgs e)
    {
        #region btnreturn save Click

        var lines = new List<ReturnStockLine>();

        foreach (DataGridViewRow row in dtCus_addedlist.Rows)
        {
            int.TryParse(Convert.ToString(row.Cells[4].Value), out int qty);

            lines.Add(new(Convert.ToString(row.Cells[6].Value), qty));
        }

        var result = services.GetRequiredService<StockReturnsReturnStockService>().ReturnStock(
            new(
            txttransactionid.Text,
            lines));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            dtCus_addedlist.Rows.Clear();

            txttransactionid_TextChanged(sender, e);
        }

        #endregion
    }
}
