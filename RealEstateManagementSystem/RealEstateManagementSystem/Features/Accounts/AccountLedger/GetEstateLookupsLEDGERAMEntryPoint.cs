using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.CatalogLookups;

namespace RealEstateManagementSystem;

public partial class LEDGERAM
{
    private void btn_new_Click(object sender, EventArgs e)
    {
        #region btn new Click

        var result = services.GetRequiredService<CatalogLookupsGetEstateLookupsService>().GetEstateLookups(
            new(
            lblpath.Text));

        if (result.IsSuccess)
            cmbCustomer.LoadChoices(result.Data.Accounts, "ACCOUNTNAME");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
