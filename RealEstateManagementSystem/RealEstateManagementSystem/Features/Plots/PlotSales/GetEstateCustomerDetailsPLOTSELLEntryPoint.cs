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
    private void cmbCustomer_Leave(object sender, EventArgs e)
    {
        #region cmb Customer Leave

        var result = services.GetRequiredService<PlotLookupsGetEstateCustomerDetailsService>().GetEstateCustomerDetails(
            new(
            lblpath.Text,
            cmbCustomer.Text));

        if (result.IsSuccess)
            lblcustid.Text = Convert.ToString(result.Data.Table.Rows[0]["CUSTOMERID"]);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
