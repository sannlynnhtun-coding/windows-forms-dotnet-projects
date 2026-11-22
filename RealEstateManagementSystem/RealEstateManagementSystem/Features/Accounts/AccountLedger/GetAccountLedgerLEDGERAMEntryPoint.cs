using Shared;
using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.AccountLedger;

namespace RealEstateManagementSystem;

public partial class LEDGERAM
{
    private void btnSearch_Click(object sender, EventArgs e)
    {
        #region btn Search Click

        int.TryParse(lblcustid.Text, out int account);

        var result = services.GetRequiredService<AccountLedgerGetAccountLedgerService>().GetAccountLedger(
            new(
            lblpath.Text,
            account));

        if (result.IsSuccess)
            dgvinstallment.LoadRows(result.Data.Table);
        else
            MessageBox.Show(result.Message);

        #endregion
    }
}
