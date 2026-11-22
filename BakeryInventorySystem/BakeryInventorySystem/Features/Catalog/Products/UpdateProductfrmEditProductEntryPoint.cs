using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Catalog.Products;

namespace BakeryInventorySystem;

public partial class frmEditProduct
{
    private void BTNSAVE_Click(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<ProductsUpdateProductService>().UpdateProduct(
            new(
            txtPROCODE.Text,
            TXTPRONAME.Text,
            TXTDESC.Text,
            cboCateg.Text,
            TXTPRICE.Text));

        #endregion

        #region Show

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            parent?.refresh();

        #endregion
    }
}
