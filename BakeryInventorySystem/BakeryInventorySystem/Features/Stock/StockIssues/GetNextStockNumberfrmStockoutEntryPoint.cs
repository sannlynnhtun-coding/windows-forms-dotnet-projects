using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Shared.StockLookups;

namespace BakeryInventorySystem;

public partial class frmStockout
{
    private void LoadNumber()
    {
        #region Prepare result

        var result = services.GetRequiredService<StockLookupsGetNextStockNumberService>().GetNextStockNumber(new());

        #endregion

        #region Configure lbltransnum

        LBLTRANSNUM.Text = result.IsSuccess ? result.Data.Id : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
