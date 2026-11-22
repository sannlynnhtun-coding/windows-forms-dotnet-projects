using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using BakeryInventorySystem.Features.GetStockIssueReport;

namespace BakeryInventorySystem;

public partial class frmInventoryReports
{
    private void LoadIssues()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetStockIssueReportService>().Execute(
            new(
            period,
            cboCateg.Text,
            txtSearch.Text,
            dtpFrom.Value,
            dtpTo.Value));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            Display(result.Data.Table, result.Data.Template);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
