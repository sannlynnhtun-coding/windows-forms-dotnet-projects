using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.AccountLookups;

namespace RealEstateManagementSystem;

public partial class CALLRECORDER
{
    private void cmbCustomer_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Customer Key Down

        if (e.KeyData != Keys.Enter)
            return;

        var result = services.GetRequiredService<AccountLookupsGetEstateAccountDetailsService>().GetEstateAccountDetails(
            new(
            lblpath.Text,
            cmbCustomer.Text));

        if (result.IsError)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var row = result.Data.Table.Rows[0];

        lblcustid.Text = Convert.ToString(row["ACCOUNTID"]);

        txtAddress.Text = Convert.ToString(row["ADDRESS"]);

        txtMobileNo.Text = Convert.ToString(row["PHONE"]);

        txtConcernPerson.Focus();

        #endregion
    }

    private void cmbEmployeeName_KeyDown(object sender, KeyEventArgs e)
    {
        #region cmb Employee Name Key Down

        if (e.KeyData != Keys.Enter)
            return;

        var result = services.GetRequiredService<AccountLookupsGetEstateAccountDetailsService>().GetEstateAccountDetails(
            new(
            lblpath.Text,
            cmbEmployeeName.Text));

        if (result.IsSuccess)
            lblEmployeeid.Text = Convert.ToString(result.Data.Table.Rows[0]["ACCOUNTID"]);
        else
            MessageBox.Show(result.Message);

        dtpVisitDate.Focus();

        #endregion
    }
}
