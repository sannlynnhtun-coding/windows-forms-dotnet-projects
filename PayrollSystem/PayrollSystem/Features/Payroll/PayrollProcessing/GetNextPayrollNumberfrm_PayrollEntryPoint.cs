using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Payroll
{
    private void RefreshPayrollNumber()
    {
        #region Prepare number

        var number = nextNumber.GetNextPayrollNumber(new());

        #endregion

        #region Process conditional steps

        if (number.IsSuccess)
            txttrancode.Text = number.Data.TransactionId;
        else
            MessageBox.Show(number.Message);

        #endregion
    }
}
