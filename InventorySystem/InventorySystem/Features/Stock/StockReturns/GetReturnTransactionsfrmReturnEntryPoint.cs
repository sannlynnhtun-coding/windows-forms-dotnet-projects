using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockReturns;

namespace InventorySystem;

public partial class frmReturn
{
    private void frmReturn_Load(object sender, EventArgs e)
    {
        #region frm Return Load

        dtCus_addedlist.AllowUserToAddRows = false;

        var result = services.GetRequiredService<StockReturnsGetReturnTransactionsService>().GetReturnTransactions(
            new());

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var entries = new AutoCompleteStringCollection();

        foreach (DataRow row in result.Data.Table.Rows)
            entries.Add(Convert.ToString(row[0]));

        txttransactionid.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        txttransactionid.AutoCompleteSource = AutoCompleteSource.CustomSource;
        txttransactionid.AutoCompleteCustomSource = entries;

        #endregion
    }
}
