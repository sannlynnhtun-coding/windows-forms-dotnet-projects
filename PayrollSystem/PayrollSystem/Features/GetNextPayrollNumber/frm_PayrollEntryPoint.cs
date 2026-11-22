using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Payroll
{
    private void RefreshPayrollNumber()
    {
        #region Refresh Payroll Number

        var number = nextNumber.Execute(new());

        if (number.IsSuccess)
            txttrancode.Text = number.Data.TransactionId;
        else
            MessageBox.Show(number.Message);

        #endregion
    }
}
