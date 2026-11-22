using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetStockReceiptReport;

namespace BakeryInventorySystem;

public partial class frmInventoryReports
{
    private void LoadReceipts()
    {
        #region Load Receipts

        var result = services.GetRequiredService<GetStockReceiptReportService>().Execute(
            new(
            period,
            cboCateg.Text,
            txtSearch.Text,
            dtpFrom.Value,
            dtpTo.Value));

        if (result.IsSuccess)
            Display(result.Data.Table, result.Data.Template);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
