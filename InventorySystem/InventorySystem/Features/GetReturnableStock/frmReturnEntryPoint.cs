using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetReturnableStock;

namespace InventorySystem;

public partial class frmReturn
{
    private void LoadReturnableStock()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetReturnableStockService>().Execute(new(txttransactionid.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
        {
            FormUi.Bind(dtgCus_itemlist, result.Data.Table);

            FormUi.Hide(dtgCus_itemlist, 7);
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
