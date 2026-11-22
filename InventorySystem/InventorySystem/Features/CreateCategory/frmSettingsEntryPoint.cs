using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.CreateCategory;

namespace InventorySystem;

public partial class frmSettings
{
    private void btnTypesave_Click(object sender, EventArgs e)
    {
        #region btn Typesave Click

        var result = services.GetRequiredService<CreateCategoryService>().Execute(new(txtCategory.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btntypeLoad_Click(sender, e);

        #endregion
    }
}
