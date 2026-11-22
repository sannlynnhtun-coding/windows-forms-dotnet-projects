using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.CreateProduct;

namespace BakeryInventorySystem;

public partial class frmProduct
{
    private void BTNSAVE_Click(object sender, EventArgs e)
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CreateProductService>().Execute(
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
            Button1_Click(sender, e);

        #endregion
    }
}
