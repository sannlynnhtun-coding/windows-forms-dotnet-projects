using InventorySystem.Shared.CatalogLookups;
using Shared;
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
    private void btnuload_Click(object sender, EventArgs e)
    {
        #region btnuload Click

        var result = services.GetRequiredService<CatalogLookupsGetUnitsService>().GetUnits(new());

        if (result.IsSuccess)
        {
            dtgulist.BindTable(result.Data.Table);

            dtgulist.HideColumns(0);

            txtunit.Clear();

            unitid = "";
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
