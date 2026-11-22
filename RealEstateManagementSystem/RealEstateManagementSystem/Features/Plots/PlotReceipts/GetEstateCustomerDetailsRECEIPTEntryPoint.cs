using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.PlotLookups;

namespace RealEstateManagementSystem;

public partial class RECEIPT
{
    private void cmbCustomer_Leave(object sender, EventArgs e)
    {
        #region cmb Customer Leave

        var result = services.GetRequiredService<PlotLookupsGetEstateCustomerDetailsService>().GetEstateCustomerDetails(
            new(
            lblpath.Text,
            cmbCustomer.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        lblcustid.Text = Convert.ToString(result.Data.Table.Rows[0]["CUSTOMERID"]);

        LoadPlots();

        #endregion
    }
}
