using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.DeleteUnit;

namespace InventorySystem;

public partial class frmSettings
{
    private void btnunit_Click(object sender, EventArgs e)
    {
        #region btnunit Click

        var result = services.GetRequiredService<DeleteUnitService>().Execute(new(unitid));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnuload_Click(sender, e);

        #endregion
    }
}
