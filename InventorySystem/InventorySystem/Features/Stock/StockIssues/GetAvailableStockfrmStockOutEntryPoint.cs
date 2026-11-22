using Shared;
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
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<StockIssuesGetAvailableStockService>().GetAvailableStock(
            new(
            txtsearch.Text));

        if (result.IsSuccess)
            dtgCus_itemlist.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
