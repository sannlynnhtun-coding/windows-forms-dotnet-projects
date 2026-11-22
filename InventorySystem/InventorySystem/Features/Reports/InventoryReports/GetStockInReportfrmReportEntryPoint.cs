using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Reports.InventoryReports;

namespace InventorySystem;

public partial class frmReport
{
    private void btnListStockin_Click(object sender, EventArgs e)
    {
        #region btn List Stockin Click

        var result = services.GetRequiredService<InventoryReportsGetStockInReportService>().GetStockInReport(
            new(
            cbooption.Text));

        if (result.IsSuccess)
            Render(result.Data.Table, "itemlist");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
