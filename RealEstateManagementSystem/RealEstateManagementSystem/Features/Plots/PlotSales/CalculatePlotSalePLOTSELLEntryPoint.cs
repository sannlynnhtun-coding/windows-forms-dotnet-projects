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
    private void Calculate()
    {
        #region Prepare result

        var result = services.GetRequiredService<PlotSalesCalculatePlotSaleService>().CalculatePlotSale(
            new(
            txtplotsize.Text,
            txtrate.Text,
            txtbookingamout.Text,
            txtagreementamount.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            txttotalamount.Clear();

            txttotalpaidamount.Clear();

            txtbalanceamount.Clear();

            return;
        }

        #endregion

        #region Configure txttotalamount

        txttotalamount.Text = result.Data.Total.ToString();

        txttotalpaidamount.Text = result.Data.Paid.ToString();

        txtbalanceamount.Text = result.Data.Balance.ToString();

        #endregion
    }
}
