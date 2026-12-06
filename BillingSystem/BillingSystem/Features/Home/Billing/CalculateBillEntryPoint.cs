using System;
using System.Globalization;
using System.Windows.Forms;

namespace BillingSystem;

public partial class Form1
{
    private void button1_Click(object sender, EventArgs e)
    {
        #region button1 Click

        var result = calculateBill.CalculateBill(
            new(
            txtLatte.Text,
            txtMocha.Text,
            txtEspresso.Text,
            txtValeCoffee.Text,
            txtCappu.Text,
            txtAfricanCoffee.Text,
            txtMilkTea.Text,
            txtChineseTea.Text,
            txtCoffeCake.Text,
            txtRedValvetCake.Text,
            txtBlackForestCake.Text,
            txtBostonCream.Text,
            txtLagosChoco.Text,
            txtKillburnChoco.Text,
            txtCheeseCake.Text,
            txtRainbowCake.Text,
            lblSvcCharge.Text));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        var bill = result.Data;
        var currency = CultureInfo.GetCultureInfo("en-US");

        lblDrinkCost.Text = bill.DrinkCost.ToString("C", currency);

        lblCakeCost.Text = bill.CakeCost.ToString("C", currency);

        lblSvcCharge.Text = bill.ServiceCharge.ToString("C", currency);

        lblSubTotal.Text = bill.SubTotal.ToString("C", currency);

        lblTax.Text = bill.Tax.ToString("C", currency);

        lblTotal.Text = bill.Total.ToString("C", currency);

        #endregion
    }
}
