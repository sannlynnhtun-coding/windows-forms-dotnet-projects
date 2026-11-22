using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.CalculateInvoiceTotals;

namespace RealEstateManagementSystem;

public partial class SALESINVOICEcs
{
    private void RefreshTotals()
    {
        #region Prepare operation data

        var lines = draft
            .Select(
                x => new CalculateInvoiceTotalsLine(
                x.Quantity,
                x.Rate,
                x.TaxPercent,
                x.DiscountPercent))
            .ToArray();
        var result = services.GetRequiredService<CalculateInvoiceTotalsService>().Execute(
            new(
            lines,
            txtTotalPayment.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Apply operation changes

        txtTotqty.Text = result.Data.Quantity.ToString();

        txtGrandTotal.Text = result.Data.Total.ToString();

        txttotaltax.Text = result.Data.Tax.ToString();

        txttotdiscount.Text = result.Data.Discount.ToString();

        txtPaymentDue.Text = result.Data.Due.ToString();

        #endregion
    }
}
