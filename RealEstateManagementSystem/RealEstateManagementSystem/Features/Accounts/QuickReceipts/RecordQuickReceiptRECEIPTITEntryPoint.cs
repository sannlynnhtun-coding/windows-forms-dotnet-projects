using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.QuickReceipts;

namespace RealEstateManagementSystem;

public partial class RECEIPTIT
{
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        var result = services.GetRequiredService<QuickReceiptsRecordQuickReceiptService>().RecordQuickReceipt(
            new(
            lblpath.Text,
            cmbCustomer.Text,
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

            print();

            Reset();
        }

        #endregion
    }
}
