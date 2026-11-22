using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Shared.CatalogLookups;

namespace InventorySystem;

public partial class frmSettings
{
    private void btntypeLoad_Click(object sender, EventArgs e)
    {
        #region btntype Load Click

        var result = services.GetRequiredService<CatalogLookupsGetCategoriesService>().GetCategories(new());

        if (result.IsSuccess)
        {
            dtgtypelist.BindTable(result.Data.Table);

            dtgtypelist.HideColumns(0);

            txtCategory.Clear();

            typeid = "";
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
