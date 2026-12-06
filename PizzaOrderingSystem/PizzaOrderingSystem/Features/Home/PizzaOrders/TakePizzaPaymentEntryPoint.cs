using System;
using System.Windows.Forms;

namespace PizzaOrderingSystem;

public partial class Form1
{
    private void button7_Click(object sender, EventArgs e)
    {
        #region button7 Click

        var result = takePizzaPayment.TakePizzaPayment(
            new(
            textBox11.Text,
            textBox12.Text,
            textBox13.Text,
            textBox15.Text,
            comboBox2.Text,
            textBox19.Text,
            textBox20.Text));

        button8.Enabled = result.IsSuccess;

        if (result.Data != null)
            textBox21.Text = result.Data.Change.ToString("C2");

        if (!result.IsSuccess)
            MessageBox.Show(result.Message);

        #endregion
    }
}
