using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetEstateLookups;

namespace RealEstateManagementSystem;

public partial class SALESINVOICEcs
{
    private void LoadChoices()
    {
        #region Prepare operation data

        var result = services.GetRequiredService<GetEstateLookupsService>().Execute(new(lblpath.Text));

        #endregion

        #region Process conditional steps

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        #endregion

        #region Apply operation changes

        FormUi.Choices(cmbCustomer, result.Data.Accounts, "cmbCustomerNAME");

        FormUi.Choices(cmbitemname, result.Data.Items, "ITEMNAME");

        #endregion
    }
}
