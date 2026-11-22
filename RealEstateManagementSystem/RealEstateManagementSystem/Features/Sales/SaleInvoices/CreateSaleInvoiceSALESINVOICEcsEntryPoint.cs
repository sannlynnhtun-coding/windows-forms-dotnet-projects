using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Sales.SaleInvoices;

namespace RealEstateManagementSystem;

public partial class SALESINVOICEcs
{
    private void btnSave_Click(object sender, EventArgs e)
    {
        #region btn Save Click

        var lines = draft
            .Select(x => new CreateSaleInvoiceLine(x.ItemId, x.Quantity, x.Rate, x.DiscountPercent, x.Serial, x.Model))
            .ToArray();
        var result = services.GetRequiredService<SaleInvoicesCreateSaleInvoiceService>().CreateSaleInvoice(
            new(
            lblpath.Text,
            cmbCustomer.Text,
            dtpDate.Value,
            dtpCreditDate.Value,
            txtlrno.Text,
            txttransport.Text,
            txtTotalPayment.Text,
            lines));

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
