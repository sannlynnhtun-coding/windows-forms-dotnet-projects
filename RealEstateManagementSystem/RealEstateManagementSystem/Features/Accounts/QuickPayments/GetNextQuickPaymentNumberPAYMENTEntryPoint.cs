using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.QuickPayments;

namespace RealEstateManagementSystem;

public partial class PAYMENT
{
    private void LoadNumber()
    {
        #region Prepare result

        var result = services
            .GetRequiredService<QuickPaymentsGetNextQuickPaymentNumberService>()
            .GetNextQuickPaymentNumber(
            new(
            lblpath.Text));

        #endregion

        #region Configure txt receipt no

        txtReceiptNo.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
