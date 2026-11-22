using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Shared;

namespace CafePointOfSaleSystem;

public partial class ViewProductsForm
{
    private void btnAddProduct_Click(object sender, EventArgs e)
    {
        #region btn Add Product Click

        var result = createProduct.CreateProduct(
            new(
            txtProductName.Text,
            txtProductPrice.Text,
            cmbSelectCategoryAddProduct.SelectedValue as int?,
            dataProduct));

        MessageBox.Show(result.Message);

        if (!result.IsSuccess)
            return;

        RefreshProducts();

        AddProductsEvent?.Invoke();

        #endregion
    }
}
