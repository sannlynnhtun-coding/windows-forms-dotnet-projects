using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.UpdateProduct;

namespace BakeryInventorySystem;

public partial class frmEditProduct
{
    private void BTNSAVE_Click(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = services.GetRequiredService<UpdateProductService>().Execute(
            new(
            txtPROCODE.Text,
            TXTPRONAME.Text,
            TXTDESC.Text,
            cboCateg.Text,
            TXTPRICE.Text));

        #endregion

        #region Apply operation changes

        MessageBox.Show(result.Message);

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            parent?.refresh();

        #endregion
    }
}
