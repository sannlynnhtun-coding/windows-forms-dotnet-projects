using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetItems;

namespace InventorySystem;

public partial class frmItems
{
    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<GetItemsService>().Execute(new(txtsearch.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        items = result.Data.Table;

        FormUi.Bind(dtglist, items);

        FormUi.Hide(dtglist, dtglist.Columns.Count - 1);

        lblmax.Text = items.Rows.Count.ToString();

        lblinc.Text = "0";

        #endregion
    }
}
