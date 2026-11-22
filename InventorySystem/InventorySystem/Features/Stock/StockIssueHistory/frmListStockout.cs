using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockIssueHistory;

namespace InventorySystem;

public partial class frmListStockout : Form
{
    private readonly IServiceProvider services;

    public frmListStockout() : this(AppServices.Provider)
    {
    }

    public frmListStockout(IServiceProvider services)
    {
        #region Initialize frm List Stockout

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListStockout_Load(object sender, EventArgs e) => txtsearch_TextChanged(sender, e);

    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services.GetRequiredService<StockIssueHistoryGetStockOutHistoryService>().GetStockOutHistory(
            new(
            txtsearch.Text));

        if (result.IsSuccess)
            dtglist.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
