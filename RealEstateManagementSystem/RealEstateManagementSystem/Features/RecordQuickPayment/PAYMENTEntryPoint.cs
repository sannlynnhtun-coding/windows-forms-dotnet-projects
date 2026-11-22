using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.RecordQuickPayment;

namespace RealEstateManagementSystem;

public partial class PAYMENT
{
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        var result = services.GetRequiredService<RecordQuickPaymentService>().Execute(
            new(
            lblpath.Text,
            cmbSupplier.Text,
            txttotalamount.Text,
            dtpReceiptDate.Value,
            cmbpaymentmode.Text,
            txtChequeno.Text,
            dtpChequeDate.Value));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            postingId = result.Data.PostingId;

            txtReceiptNo.Text = result.Data.VoucherNumber.ToString();

            Reset();
        }

        #endregion
    }
}
