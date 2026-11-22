using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetProducts;

namespace BakeryInventorySystem;

public partial class frmListofProducts
{
    private void TXTSEARCH_TextChanged(object sender, EventArgs e)
    {
        #region Prepare result

        var result = services.GetRequiredService<GetProductsService>().Execute(new(TXTSEARCH.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            FormUi.Bind(DTGLIST, result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
