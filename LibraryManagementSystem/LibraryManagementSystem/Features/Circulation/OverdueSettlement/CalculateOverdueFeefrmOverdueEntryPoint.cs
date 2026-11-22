using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem;

public partial class frmOverdue
{
    private void Recalculate()
    {
        #region Validate input

        if (binding)
            return;

        #endregion

        #region Prepare result

        var result = calculate.CalculateOverdueFee(
            new(
            txttothours.Text,
            txthours.Text,
            txtamount.Text,
            txttenderedAmount.Text));

        #endregion

        #region Process conditional steps

        if (result.IsSuccess)
        {
            txtTotPay.Text = result.Data.Total.ToString();

            txtChange.Text = result.Data.Change.ToString();
        }

        #endregion
    }

    private void txtamount_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txthours_ValueChanged(object sender, EventArgs e) => Recalculate();

    private void txthours_KeyPress(object sender, KeyPressEventArgs e) => Recalculate();

    private void txttenderedAmount_TextChanged(object sender, EventArgs e) => Recalculate();
}
