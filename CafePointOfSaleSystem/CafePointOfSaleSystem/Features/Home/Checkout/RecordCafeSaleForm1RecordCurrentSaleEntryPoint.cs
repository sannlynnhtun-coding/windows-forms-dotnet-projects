using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.Sales.Checkout;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class Form1
{
    private bool RecordCurrentSale()
    {
        #region Prepare result

        var result = recordSale.RecordCafeSale(
            new(
            cart
            .Items
            .Select(line => new RecordCafeSaleItem(line.ProductId))
            .ToList()));

        #endregion

        #region Process conditional steps

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return false;
        }

        #endregion

        #region Apply operation changes

        Print();

        cart.Items.Clear();

        txtTotal.Text = "Total";

        #endregion

        #region Return operation result

        return true;

        #endregion
    }
}
