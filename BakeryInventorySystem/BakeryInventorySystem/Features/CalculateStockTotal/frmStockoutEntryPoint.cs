using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.CalculateStockTotal;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void TXTQTY_TextChanged(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CalculateStockTotalService>().Execute(
            new(
            TXTPRICE.Text,
            TXTQTY.Text,
            TXTAVAILQTY.Text));

        #endregion

        #region Apply operation changes

        TXTTOT.Text = result.IsSuccess ? result.Data.Total.ToString() : "";

        TXTREMAINQTY.Text = result.IsSuccess ? result.Data.Remaining?.ToString() ?? "" : "";

        #endregion
    }
}
