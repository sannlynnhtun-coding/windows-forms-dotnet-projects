using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetInventoryReport;

namespace InventorySystem;

public partial class frmReport
{
    private void button1_Click(object sender, EventArgs e)
    {
        #region button1 Click

        var result = services.GetRequiredService<GetInventoryReportService>().Execute(new(dptfrom.Value, dtpto.Value));

        if (result.IsSuccess)
            Render(result.Data.Table, "inventory");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
