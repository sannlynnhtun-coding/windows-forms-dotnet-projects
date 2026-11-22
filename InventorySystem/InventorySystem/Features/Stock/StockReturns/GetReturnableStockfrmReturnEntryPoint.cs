using Shared;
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
    private void LoadReturnableStock()
    {
        #region Prepare result

        var result = services.GetRequiredService<StockReturnsGetReturnableStockService>().GetReturnableStock(
            new(
            txttransactionid.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
        {
            dtgCus_itemlist.BindTable(result.Data.Table);

            dtgCus_itemlist.HideColumns(7);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
