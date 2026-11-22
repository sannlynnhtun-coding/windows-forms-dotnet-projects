using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetStockIssues;

namespace BakeryInventorySystem;

public partial class frmListStockout
{
    private void btnRefresh_Click(object sender, EventArgs e)
    {
        #region btn Refresh Click

        var result = services.GetRequiredService<GetStockIssuesService>().Execute(new(TXTSEARCH.Text));

        if (result.IsSuccess)
            FormUi.Bind(DTGLIST, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
