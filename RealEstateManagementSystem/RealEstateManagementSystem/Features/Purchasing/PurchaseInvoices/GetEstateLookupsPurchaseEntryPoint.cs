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

public partial class Purchase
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

        cmbSupplier.LoadChoices(result.Data.Accounts, "cmbSupplierNAME");

        cmbitemname.LoadChoices(result.Data.Items, "ITEMNAME");

        #endregion
    }
}
