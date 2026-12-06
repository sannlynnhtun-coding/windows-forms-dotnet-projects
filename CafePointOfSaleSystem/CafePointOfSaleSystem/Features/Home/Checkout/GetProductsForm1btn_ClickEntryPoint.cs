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
    private void btn_Click(object sender, EventArgs e)
    {
        #region btn Click

        var result = getProducts.GetProducts(new((int)((Button)sender).Tag));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        ClearButtons(flpProducts);

        foreach (var product in result.Data.Products)
        {
            var button = MakeButton(product.Name, product.Image);
            button.Tag = new CatalogProduct(product.Id, product.Name, product.Price);
            button.Click += btn_Click2;

            flpProducts.Controls.Add(button);
        }

        #endregion
    }
}
