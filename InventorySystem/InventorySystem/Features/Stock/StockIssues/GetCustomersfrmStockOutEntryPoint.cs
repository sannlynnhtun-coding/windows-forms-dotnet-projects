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
    private void frmStockOut_Load(object sender, EventArgs e)
    {
        #region frm Stock Out Load

        dtCus_addedlist.AllowUserToAddRows = false;

        var result = services.GetRequiredService<StockIssuesGetCustomersService>().GetCustomers(new());

        if (result.IsSuccess)
        {
            var entries = new AutoCompleteStringCollection();

            foreach (DataRow row in result.Data.Table.Rows)
                entries.Add(Convert.ToString(row[0]));

            txt_cusid.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txt_cusid.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txt_cusid.AutoCompleteCustomSource = entries;
        }
        else
            MessageBox.Show(result.Message);

        txtsearch_TextChanged(sender, e);

        #endregion
    }
}
