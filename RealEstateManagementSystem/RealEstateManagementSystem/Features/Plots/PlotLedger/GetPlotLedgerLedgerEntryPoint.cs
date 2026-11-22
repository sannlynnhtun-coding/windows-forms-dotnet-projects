using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotLedger;

namespace RealEstateManagementSystem;

public partial class Ledger
{
    private void btnSearch_Click(object sender, EventArgs e)
    {
        #region btn Search Click

        int.TryParse(cmbPlotSellId.Text, out int plot);

        var result = services.GetRequiredService<PlotLedgerGetPlotLedgerService>().GetPlotLedger(
            new(lblpath.Text, plot));

        if (result.IsSuccess)
            dgvinstallment.LoadRows(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
