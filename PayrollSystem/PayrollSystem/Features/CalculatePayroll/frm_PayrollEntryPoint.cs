using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Shared.Presentation;
using PayrollSystem.Shared;

namespace PayrollSystem;

public partial class frm_Payroll
{
    private void Recalculate()
    {
        #region Validate input

        if (binding)
            return;

        #endregion

        #region Prepare operation data

        var result = calculate.Execute(
            new(
            txtPRateperday.Text,
            txtPNoDays.Text,
            txtPRegOtHr.Text,
            txtPholPayDay.Text,
            txtpcadvance.Text,
            txtpphic.Text,
            txtppagibig.Text,
            txtpdeduct1.Text,
            txtpdeduct2.Text,
            txtpdeduct3.Text,
            txtpdeduct4.Text));

        #endregion

        #region Check operation result

        if (!result.IsSuccess)
            return;

        #endregion

        #region Prepare operation data

        var amount = result.Data;

        #endregion

        #region Apply operation changes

        txtPrateWage.Text = amount.RateWage.ToString();

        txtPregOt.Text = amount.Overtime.ToString();

        txtPholPay.Text = amount.HolidayPay.ToString();

        txtpgincome.Text = amount.Gross.ToString();

        txtpdeducttot.Text = amount.Deductions.ToString();

        txtpnetincome.Text = amount.Net.ToString();

        #endregion
    }

    private void txtPNoDays_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtPRegOtHr_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtPholPayDay_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpcadvance_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpphic_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtppagibig_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpdeduct1_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpdeduct2_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpdeduct3_TextChanged(object sender, EventArgs e) => Recalculate();

    private void txtpdeduct4_TextChanged(object sender, EventArgs e) => Recalculate();
}
