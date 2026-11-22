using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Shared.StockCalculations;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void TXTQTY_TextChanged(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<StockCalculationsCalculateStockTotalService>().CalculateStockTotal(
            new(
            TXTPRICE.Text,
            TXTQTY.Text,
            TXTAVAILQTY.Text));

        #endregion

        #region Configure txttot

        TXTTOT.Text = result.IsSuccess ? result.Data.Total.ToString() : "";

        TXTREMAINQTY.Text = result.IsSuccess ? result.Data.Remaining?.ToString() ?? "" : "";

        #endregion
    }
}
