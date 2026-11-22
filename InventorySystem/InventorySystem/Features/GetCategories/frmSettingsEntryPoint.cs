using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetCategories;

namespace InventorySystem;

public partial class frmSettings
{
    private void btntypeLoad_Click(object sender, EventArgs e)
    {
        #region btntype Load Click

        var result = services.GetRequiredService<GetCategoriesService>().Execute(new());

        if (result.IsSuccess)
        {
            FormUi.Bind(dtgtypelist, result.Data.Table);

            FormUi.Hide(dtgtypelist, 0);

            txtCategory.Clear();

            typeid = "";
        }
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
