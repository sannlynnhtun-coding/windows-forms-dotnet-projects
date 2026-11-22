using Shared;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.Catalog.Products;

namespace BakeryInventorySystem;

public partial class frmProduct
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Clear

        this.ClearInputFields();

        cboCateg.Text = "Select";

        #endregion

        #region Prepare result

        var result = services.GetRequiredService<ProductsGetNextProductNumberService>().GetNextProductNumber(new());

        #endregion

        #region Configure txt procode

        txtPROCODE.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
