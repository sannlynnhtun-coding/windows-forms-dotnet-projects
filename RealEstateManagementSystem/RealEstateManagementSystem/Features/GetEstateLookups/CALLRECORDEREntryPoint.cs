using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.GetEstateLookups;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER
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

        FormUi.Choices(cmbCustomer, result.Data.Accounts, "ACCOUNTNAME");

        FormUi.Choices(cmbItemName, result.Data.Items, "ITEMNAME");

        cmbEmployeeName.Items.Clear();

        #endregion

        #region Process items

        foreach (DataRow row in result.Data.Accounts.Rows)
            if (Convert.ToString(row["ACCOUNTGROUPNAME"]) == "EMPLOYEE")
                cmbEmployeeName.Items.Add(Convert.ToString(row["ACCOUNTNAME"]));

        #endregion
    }
}
