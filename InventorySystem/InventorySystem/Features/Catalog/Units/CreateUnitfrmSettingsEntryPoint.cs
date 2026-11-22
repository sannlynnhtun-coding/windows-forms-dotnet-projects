using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Catalog.Units;

namespace InventorySystem;

public partial class frmSettings
{
    private void btnusave_Click(object sender, EventArgs e)
    {
        #region btnusave Click

        var result = services.GetRequiredService<UnitsCreateUnitService>().CreateUnit(new(txtunit.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnuload_Click(sender, e);

        #endregion
    }
}
