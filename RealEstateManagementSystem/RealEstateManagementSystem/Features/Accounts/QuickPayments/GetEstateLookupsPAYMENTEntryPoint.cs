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

public partial class PAYMENT
{
    private void LoadChoices()
    {
        #region Prepare result

        var result = services.GetRequiredService<CatalogLookupsGetEstateLookupsService>().GetEstateLookups(
            new(
            lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
            cmbSupplier.LoadChoices(result.Data.Accounts, "ACCOUNTNAME");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
