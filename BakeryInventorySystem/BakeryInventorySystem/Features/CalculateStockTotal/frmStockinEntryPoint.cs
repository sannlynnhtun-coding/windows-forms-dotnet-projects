using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.CalculateStockTotal;

namespace BakeryInventorySystem;

public partial class frmStockin
{
    private void TXTQTY_TextChanged(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<CalculateStockTotalService>().Execute(new(TXTPRICE.Text, TXTQTY.Text));

        #endregion

        #region Configure txttot

        TXTTOT.Text = result.IsSuccess ? result.Data.Total.ToString() : "";

        #endregion
    }
}
