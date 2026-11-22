using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Stock.StockIssues;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void BTNSAVE_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<StockIssuesIssueStockService>().IssueStock(
            new(
            txtPROCODE.Text,
            TXTQTY.Text,
            DTPTRANSDATE.Value,
            LBLUNIT.Text));

        #endregion

        #region Configure lblmsg

        LBLMSG.Text = result.Message;

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            BTNNEW_Click(sender, e);

        #endregion
    }
}
