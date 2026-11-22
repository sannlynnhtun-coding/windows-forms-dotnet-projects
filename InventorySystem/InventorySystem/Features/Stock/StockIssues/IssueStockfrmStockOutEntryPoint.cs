using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockIssues;

namespace InventorySystem;

public partial class frmStockOut
{
    private void btnCus_save_Click(object sender, EventArgs e)
    {
        #region btn Cus save Click

        var lines = new List<IssueStockLine>();

        foreach (DataGridViewRow row in dtCus_addedlist.Rows)
        {
            int.TryParse(Convert.ToString(row.Cells[4].Value), out int qty);

            lines.Add(new(Convert.ToString(row.Cells[0].Value), qty));
        }

        var result = services.GetRequiredService<StockIssuesIssueStockService>().IssueStock(new(txt_cusid.Text, lines));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            dtCus_addedlist.Rows.Clear();

            Panel1.ClearInputFields();

            txtsearch_TextChanged(sender, e);
        }

        #endregion
    }
}
