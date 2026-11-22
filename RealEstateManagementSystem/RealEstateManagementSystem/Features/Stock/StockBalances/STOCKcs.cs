using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Stock.StockBalances;

namespace RealEstateManagementSystem;

public partial class STOCKcs : Form
{
    private readonly IServiceProvider services;

    public STOCKcs() : this(AppServices.Provider)
    {
    }

    public STOCKcs(IServiceProvider services)
    {
        #region Initialize STOCKcs

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void loadgrid()
    {
        #region Prepare result

        var result = services.GetRequiredService<StockBalancesGetEstateStockService>().GetEstateStock(new(lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dgvinstallment.LoadRows(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }

    private void btnView_Click(object sender, EventArgs e) => loadgrid();

    private void STOCKcs_Load(object sender, EventArgs e)
    {
    }

    private void btn_close_Click(object sender, EventArgs e)
    {
        #region btn close Click

        Close();

        #endregion
    }
}
