using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetNextPurchaseInvoiceNumber;

namespace RealEstateManagementSystem;

public partial class Purchase
{
    private void LoadNumber()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetNextPurchaseInvoiceNumberService>().Execute(new(lblpath.Text));

        #endregion

        #region Apply operation changes

        txtinvoiceno.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
