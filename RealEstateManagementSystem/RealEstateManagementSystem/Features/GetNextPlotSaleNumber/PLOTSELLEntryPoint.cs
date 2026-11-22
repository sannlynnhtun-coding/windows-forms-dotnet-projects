using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetNextPlotSaleNumber;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void LoadNumber()
    {
        #region Prepare result

        var result = services.GetRequiredService<GetNextPlotSaleNumberService>().Execute(new(lblpath.Text));

        #endregion

        #region Configure lblplotsell

        lblplotsell.Text = result.IsSuccess ? result.Data.Id.ToString() : "";

        #endregion

        #region Process conditional steps

        if (result.IsError)
            MessageBox.Show(result.Message);

        #endregion
    }
}
