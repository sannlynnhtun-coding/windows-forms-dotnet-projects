using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using InventorySystem.Features.Stock.StockReturnHistory;

namespace InventorySystem;

public partial class frmListReturned : Form
{
    private readonly IServiceProvider services;

    public frmListReturned() : this(AppServices.Provider)
    {
    }

    public frmListReturned(IServiceProvider services)
    {
        #region Initialize frm List Returned

        this.services = services;

        InitializeComponent();

        #endregion
    }

    private void frmListReturned_Load(object sender, EventArgs e) => txtsearch_TextChanged(sender, e);

    private void txtsearch_TextChanged(object sender, EventArgs e)
    {
        #region txtsearch Text Changed

        var result = services
            .GetRequiredService<StockReturnHistoryGetReturnedStockHistoryService>()
            .GetReturnedStockHistory(
            new(
            txtsearch.Text));

        if (result.IsSuccess)
            dtglist.BindTable(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
