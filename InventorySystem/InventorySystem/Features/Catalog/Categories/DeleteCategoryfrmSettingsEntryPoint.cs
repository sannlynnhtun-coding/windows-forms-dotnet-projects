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
    private void btncdel_Click(object sender, EventArgs e)
    {
        #region btncdel Click

        var result = services.GetRequiredService<CategoriesDeleteCategoryService>().DeleteCategory(new(typeid));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btntypeLoad_Click(sender, e);

        #endregion
    }
}
