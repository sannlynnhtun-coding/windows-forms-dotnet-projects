using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetNextStockNumber;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void LoadNumber()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetNextStockNumberService>().Execute(new());

        #endregion

        #region Apply operation changes

        LBLTRANSNUM.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
