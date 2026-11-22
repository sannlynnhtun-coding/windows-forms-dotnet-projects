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
    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        var lines = draft
            .Select(
                x => new CreatePurchaseInvoiceLine(
                x.ItemId,
                x.Quantity,
                x.Rate,
                x.DiscountPercent,
                x.Serial,
                x.Model))
            .ToArray();
        var result = services.GetRequiredService<PurchaseInvoicesCreatePurchaseInvoiceService>().CreatePurchaseInvoice(
            new(
            lblpath.Text,
            cmbSupplier.Text,
            dtpDate.Value,
            dtpCreditDate.Value,
            txtlrno.Text,
            txttransport.Text,
            dtpInvoiceDate.Value,
            txtinvoiceno.Text,
            lines));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            lastSaved = result.Data.Id;

            Reset();
        }

        #endregion
    }
}
