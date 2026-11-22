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
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        int.TryParse(cmbPlotSellId.Text, out int plot);

        int.TryParse(cmbInstallmentNo.Text, out int number);

        var result = services.GetRequiredService<PlotReceiptsRecordPlotReceiptService>().RecordPlotReceipt(
            new(
            lblpath.Text,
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
