using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmOverdue
{
    private void btnPSave_Click(object sender, EventArgs e)
    {
        #region btn PSave Click

        var result = settle.SettleOverdueLoan(new(selectedLoan, txthours.Text, txtamount.Text, txttenderedAmount.Text));

        if (result.Data != null)
        {
            txtTotPay.Text = result.Data.Total.ToString();

            txtChange.Text = result.Data.Change.ToString();
        }

        MessageBox.Show(result.Message);

        if (result.IsSuccess)
            btnPenNew_Click(sender, e);

        #endregion
    }
}
