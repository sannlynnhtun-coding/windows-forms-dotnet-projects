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
    private void btnStockOut_Click(object sender, EventArgs e)
    {
        #region btn Stock Out Click

        var result = services.GetRequiredService<InventoryReportsGetStockOutReportService>().GetStockOutReport(
            new(
            cbooption.Text));

        if (result.IsSuccess)
            Render(result.Data.Table, "soldList");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
