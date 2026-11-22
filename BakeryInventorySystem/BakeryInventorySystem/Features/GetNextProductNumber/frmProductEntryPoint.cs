using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetNextProductNumber;

namespace BakeryInventorySystem;

public partial class frmProduct
{
    private void Button1_Click(object sender, EventArgs e)
    {
        #region Apply operation changes

        FormUi.Clear(this);

        cboCateg.Text = "Select";

        #endregion

        #region Prepare operation data

        var result = services.GetRequiredService<GetNextProductNumberService>().Execute(new());

        #endregion

        #region Apply operation changes

        txtPROCODE.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
