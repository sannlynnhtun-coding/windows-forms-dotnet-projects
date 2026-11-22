using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Catalog.Categories;

namespace InventorySystem;

public partial class frmSettings
{
    private void btntypeupdate_Click(object sender, EventArgs e)
    {
        #region btntypeupdate Click

        var result = services.GetRequiredService<CategoriesUpdateCategoryService>().UpdateCategory(
            new(
            typeid,
            txtCategory.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btntypeLoad_Click(sender, e);

        #endregion
    }
}
