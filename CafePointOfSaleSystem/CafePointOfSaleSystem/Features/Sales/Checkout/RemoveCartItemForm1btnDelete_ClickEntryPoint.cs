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
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = removeCartItem.RemoveCartItem(new(lbProductsToBuy.SelectedIndex));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        txtTotal.Text = result.Data.Total.ToString("C");

        #endregion
    }
}
