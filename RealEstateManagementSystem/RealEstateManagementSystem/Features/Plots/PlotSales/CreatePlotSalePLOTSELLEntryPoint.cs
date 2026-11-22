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
    private void btn_save_Click(object sender, EventArgs e)
    {
        #region btn save Click

        var entries = schedule.Select(x => new CreatePlotSaleInstallment(x.Number, x.Date, x.Amount)).ToArray();
        var result = services.GetRequiredService<PlotSalesCreatePlotSaleService>().CreatePlotSale(
            new(
            lblpath.Text,
            cmbCustomer.Text,
            txtplotno.Text,
            txtsurveyno.Text,
            txtplotsize.Text,
            txtrate.Text,
            txtbookingamout.Text,
            txtagreementamount.Text,
            txtextradetail.Text,
            dtpDate.Value,
            entries));

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
        {
            lastSaved = result.Data.Id;

            PrintSale();

            Reset();
        }

        #endregion
    }
}
