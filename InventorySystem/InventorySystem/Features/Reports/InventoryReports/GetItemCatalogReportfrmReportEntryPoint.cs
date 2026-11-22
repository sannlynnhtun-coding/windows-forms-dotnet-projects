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
    private void btnitemlisat_Click(object sender, EventArgs e)
    {
        #region btnitemlisat Click

        var result = services.GetRequiredService<InventoryReportsGetItemCatalogReportService>().GetItemCatalogReport(
            new());

        if (result.IsSuccess)
            Render(result.Data.Table, "allitems");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
