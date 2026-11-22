using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetEstateLookups;

namespace RealEstateManagementSystem;

public partial class RECEIPTIT
{
    private void LoadChoices()
    {
        #region Load Choices

        var result = services.GetRequiredService<GetEstateLookupsService>().Execute(new(lblpath.Text));

        if (result.IsSuccess)
            FormUi.Choices(cmbCustomer, result.Data.Accounts, "ACCOUNTNAME");
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
