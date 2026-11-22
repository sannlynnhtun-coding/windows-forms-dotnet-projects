using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Plots.PlotSales;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void PrintSale()
    {
        #region Validate input

        if (lastSaved <= 0
            || MessageBox.Show("Print plot sale details?", "Plot sale", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        #endregion

        #region Prepare result

        var result = services.GetRequiredService<PlotSalesGetPlotSaleReportService>().GetPlotSaleReport(
            new(
            lblpath.Text,
            lastSaved));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Execute operation and handle failures

        try
        {
            var report = new rptInvoice();

            report.SetDataSource(result.Data.Data);

            var screen = services.GetRequiredService<frmReport>();

            screen.crystalReportViewer1.ReportSource = report;

            screen.Show(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        #endregion
    }
}
