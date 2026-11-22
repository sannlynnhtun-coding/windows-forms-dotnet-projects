using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Shared.AccountLookups;

namespace RealEstateManagementSystem;

public partial class RECEIPTIT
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

        if (result.IsSuccess)
            lblcustid.Text = Convert.ToString(result.Data.Table.Rows[0]["ACCOUNTID"]);
        else
            MessageBox.Show(result.Message);

        cmbpaymentmode.Focus();

        #endregion
    }
}
