using CafePointOfSaleSystem.Features.Sales.Checkout;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class Form1
{
    private void btn_Click2(object sender, EventArgs e)
    {
        #region btn Click2

        if (((Button)sender).Tag is not CatalogProduct product)
            return;

        var result = addCartItem.AddCartItem(new(product.Id, product.Name, product.Price));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        txtDisplay.Text = product.Name;

        txtTotal.Text = result.Data.Total.ToString("C");

        #endregion
    }
}
