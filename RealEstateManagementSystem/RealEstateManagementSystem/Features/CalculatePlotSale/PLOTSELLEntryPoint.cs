using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.CalculatePlotSale;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void Calculate()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<CalculatePlotSaleService>().Execute(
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

        #region Apply operation changes

        txttotalamount.Text = result.Data.Total.ToString();

        txttotalpaidamount.Text = result.Data.Paid.ToString();

        txtbalanceamount.Text = result.Data.Balance.ToString();

        #endregion
    }
}
