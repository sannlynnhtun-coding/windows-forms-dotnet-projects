using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.GetItemDetails;

namespace InventorySystem;

public partial class frmItems
{
    private void dtglist_Click(object sender, EventArgs e)
    {
        #region dtglist Click

        var result = services.GetRequiredService<GetItemDetailsService>().Execute(
            new(
            Convert.ToString(
            dtglist.CurrentRow?.Cells[0].Value) ?? ""));

        if (result.IsSuccess)
            Render(result.Data.Table.Rows[0]);
        else if (!result.IsNotFound)
            MessageBox.Show(result.Message);

        #endregion
    }
}
