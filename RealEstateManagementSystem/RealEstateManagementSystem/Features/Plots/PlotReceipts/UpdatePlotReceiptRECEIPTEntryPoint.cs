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
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        int.TryParse(cmbPlotSellId.Text, out int plot);

        int.TryParse(cmbInstallmentNo.Text, out int number);

        int.TryParse(txtReceiptNo.Text, out int id);

        var result = services.GetRequiredService<PlotReceiptsUpdatePlotReceiptService>().UpdatePlotReceipt(
            new(
            lblpath.Text,
            id,
            plot,
            number,
            txttotalamount.Text,
            dtpReceiptDate.Value,
            cmbpaymentmode.Text,
            txtChequeno.Text,
            dtpChequeDate.Value,
            txt_extra1.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            lastSaved = result.Data.Id;

            print();

            Reset();
        }

        #endregion
    }
}
