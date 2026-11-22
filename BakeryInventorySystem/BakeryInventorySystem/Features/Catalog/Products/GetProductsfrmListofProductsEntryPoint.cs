using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Catalog.Products;

namespace BakeryInventorySystem;

public partial class frmListofProducts
{
    private void TXTSEARCH_TextChanged(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<ProductsGetProductsService>().GetProducts(new(TXTSEARCH.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            DTGLIST.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
