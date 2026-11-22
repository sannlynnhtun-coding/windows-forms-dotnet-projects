using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Catalog.Items;

namespace InventorySystem;

public partial class frmItems
{
    private void btnupdate_Click(object sender, EventArgs e)
    {
        #region btnupdate Click

        var result = services.GetRequiredService<ItemsUpdateItemService>().UpdateItem(
            new(
            txtitemid.Text,
            txtname.Text,
            txtdescription.Text,
            cbotype.Text,
            txtprice.Text,
            cbounit.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnnew_Click(sender, e);

        #endregion
    }
}
