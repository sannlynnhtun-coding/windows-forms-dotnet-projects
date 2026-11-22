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
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<StockReceiptsCancelStockReceiptService>().CancelStockReceipt(
            new(
            Convert.ToString(
            DTGLIST.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnRefresh_Click(sender, e);

        #endregion
    }
}
