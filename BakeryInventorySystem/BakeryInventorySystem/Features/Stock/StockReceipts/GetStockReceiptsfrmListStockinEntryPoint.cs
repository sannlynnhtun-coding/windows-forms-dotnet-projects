using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Stock.StockReceipts;

namespace BakeryInventorySystem;

public partial class frmListStockin
{
    private void btnRefresh_Click(object sender, EventArgs e)
    {
        #region btn Refresh Click

        var result = services.GetRequiredService<StockReceiptsGetStockReceiptsService>().GetStockReceipts(
            new(
            TXTSEARCH.Text));

        if (result.IsSuccess)
            DTGLIST.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
