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
    private void btn_update_Click(object sender, EventArgs e)
    {
        #region btn update Click

        var entries = schedule.Select(x => new UpdatePlotSaleInstallment(x.Number, x.Date, x.Amount)).ToArray();

        int.TryParse(lblplotsell.Text, out int id);

        var result = services.GetRequiredService<PlotSalesUpdatePlotSaleService>().UpdatePlotSale(
            new(
            lblpath.Text,
            id,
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
