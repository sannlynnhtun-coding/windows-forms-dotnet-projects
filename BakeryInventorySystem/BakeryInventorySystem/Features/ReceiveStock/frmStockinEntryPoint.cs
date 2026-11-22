using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.ReceiveStock;

namespace BakeryInventorySystem;

public partial class frmStockin
{
    private void BTNADD_Click(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = services.GetRequiredService<ReceiveStockService>().Execute(
            new(
            txtPROCODE.Text,
            TXTQTY.Text,
            DTPTRANSDATE.Value));

        #endregion

        #region Apply operation changes

        LBLMSG.Text = result.Message;

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            BTNNEW_Click(sender, e);

        #endregion
    }
}
