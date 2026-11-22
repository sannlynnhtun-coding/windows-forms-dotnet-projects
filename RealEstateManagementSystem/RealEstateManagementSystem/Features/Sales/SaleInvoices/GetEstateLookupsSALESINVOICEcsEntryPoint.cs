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

public partial class SALESINVOICEcs
{
    private void LoadChoices()
    {
        #region Prepare result

        var result = services.GetRequiredService<CatalogLookupsGetEstateLookupsService>().GetEstateLookups(
            new(
            lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Choices

        cmbCustomer.LoadChoices(result.Data.Accounts, "cmbCustomerNAME");

        cmbitemname.LoadChoices(result.Data.Items, "ITEMNAME");

        #endregion
    }
}
