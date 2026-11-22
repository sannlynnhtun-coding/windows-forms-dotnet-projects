using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetUnits;

namespace InventorySystem;

public partial class frmSettings
{
    private void btnuload_Click(object sender, EventArgs e)
    {
        #region btnuload Click

        var result = services.GetRequiredService<GetUnitsService>().Execute(new());

        if (result.IsSuccess)
        {
            FormUi.Bind(dtgulist, result.Data.Table);

            FormUi.Hide(dtgulist, 0);

            txtunit.Clear();

            unitid = "";
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
