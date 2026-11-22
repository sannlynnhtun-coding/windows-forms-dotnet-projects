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
    private void btnDelete_Click(object sender, EventArgs e)
    {
        #region btn Delete Click

        var result = services.GetRequiredService<ProductsDeleteProductService>().DeleteProduct(
            new(
            Convert.ToString(
            DTGLIST.CurrentRow?.Cells[0].Value) ?? ""));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            refresh();

        #endregion
    }
}
