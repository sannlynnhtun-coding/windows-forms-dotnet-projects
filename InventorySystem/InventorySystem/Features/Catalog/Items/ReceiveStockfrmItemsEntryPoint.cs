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
    private void btnsave_Click(object sender, EventArgs e)
    {
        #region btnsave Click

        var result = services.GetRequiredService<ItemsReceiveStockService>().ReceiveStock(
            new(
            txtitemid.Text,
            txtname.Text,
            txtdescription.Text,
            cbotype.Text,
            txtprice.Text,
            cbounit.Text,
            txtqty.Text));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnnew_Click(sender, e);

        #endregion
    }
}
