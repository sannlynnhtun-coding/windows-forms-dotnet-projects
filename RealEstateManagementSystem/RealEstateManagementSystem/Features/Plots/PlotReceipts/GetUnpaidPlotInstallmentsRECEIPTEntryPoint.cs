using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotReceipts;

namespace RealEstateManagementSystem;

public partial class RECEIPT
{
    private void cmbPlotSellId_Leave(object sender, EventArgs e)
    {
        #region cmb Plot Sell Id Leave

        int.TryParse(cmbPlotSellId.Text, out int id);

        var result = services
            .GetRequiredService<PlotReceiptsGetUnpaidPlotInstallmentsService>()
            .GetUnpaidPlotInstallments(
            new(
            lblpath.Text,
            id));

        if (result.IsSuccess)
            cmbInstallmentNo.LoadChoices(result.Data.Table, "INSTALLMENTNO");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
