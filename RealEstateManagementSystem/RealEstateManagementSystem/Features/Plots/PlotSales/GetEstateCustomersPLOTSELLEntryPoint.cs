using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.PlotLookups;

namespace RealEstateManagementSystem;

public partial class PLOTSELL
{
    private void LoadCustomers()
    {
        #region Prepare result

        var result = services.GetRequiredService<PlotLookupsGetEstateCustomersService>().GetEstateCustomers(
            new(
            lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            cmbCustomer.LoadChoices(result.Data.Table, "CUSTOMERNAME");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
