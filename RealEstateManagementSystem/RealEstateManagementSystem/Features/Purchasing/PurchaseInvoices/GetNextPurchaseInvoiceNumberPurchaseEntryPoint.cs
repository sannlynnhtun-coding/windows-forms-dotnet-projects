using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Purchasing.PurchaseInvoices;

namespace RealEstateManagementSystem;

public partial class Purchase
{
    private void LoadNumber()
    {
        #region Prepare result

        var result = services
            .GetRequiredService<PurchaseInvoicesGetNextPurchaseInvoiceNumberService>()
            .GetNextPurchaseInvoiceNumber(
            new(
            lblpath.Text));

        #endregion

        #region Configure txtinvoiceno

        txtinvoiceno.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
