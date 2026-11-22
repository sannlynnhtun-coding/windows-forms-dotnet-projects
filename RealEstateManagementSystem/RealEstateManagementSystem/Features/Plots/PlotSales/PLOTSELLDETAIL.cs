using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotSales;

namespace RealEstateManagementSystem;

public partial class PLOTSELLDETAIL : Form
{
    private readonly IServiceProvider services;

    public PLOTSELLDETAIL() : this(AppServices.Provider)
    {
    }

    public PLOTSELLDETAIL(IServiceProvider services)
    {
        #region Initialize PLOTSELLDETAIL

        this.services = services;

        InitializeComponent();

        #endregion
    }

    public void loadgrid() => LoadRows(false);

    private void btnView_Click(object sender, EventArgs e) => LoadRows(false);

    private void btnSearch_Click(object sender, EventArgs e) => LoadRows(true);

    private void LoadRows(bool dates)
    {
        #region Prepare result

        var result = services.GetRequiredService<PlotSalesGetPlotSalesService>().GetPlotSales(
            new(
            lblpath.Text,
            dates,
            dtpDateFrom.Value,
            dtpDateTo.Value));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            dgvinstallment.LoadRows(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
