using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using PizzaOrderingSystem.Features.Ordering.PizzaOrders;

namespace PizzaOrderingSystem;

public partial class Form1
{
    private void button1_Click_1(object sender, EventArgs e)
    {
        #region button1 Click 1

        int? size = radioButton1.Checked ? 0 : radioButton2.Checked ? 1 : radioButton3.Checked ? 2 : radioButton4.Checked ? 3 : null;
        string crust = radioButton5.Checked ? "Normal Crust" : radioButton6.Checked ? "Cheesy Crust" : radioButton7.Checked ? "Sausage Crust" : null;
        var toppings = new List<string>();
        var drinks = new List<QuotePizzaOrderDrink>();
        var extras = new List<string>();

        if (checkBox1.Checked)
            toppings.Add("  Pepperoni Toppings");

        if (checkBox2.Checked)
            toppings.Add("  Extra Cheese Toppings");

        if (checkBox3.Checked)
            toppings.Add("  Mushroom Toppings");

        if (checkBox4.Checked)
            toppings.Add("  Ham Toppings");

        if (checkBox5.Checked)
            toppings.Add("  Bacon Toppings");

        if (checkBox6.Checked)
            toppings.Add("  Ground Beef Toppings");

        if (checkBox7.Checked)
            toppings.Add("  Jalapeno Toppings");

        if (checkBox8.Checked)
            toppings.Add("  Pineapple Toppings");

        if (checkBox9.Checked)
            toppings.Add("  Dried Shrimps Toppings");

        if (checkBox10.Checked)
            toppings.Add("  Anchovies Toppings");

        if (checkBox11.Checked)
            toppings.Add("  Sun Dried Tomatoes Toppings");

        if (checkBox12.Checked)
            toppings.Add("  Spinach Toppings");

        if (checkBox13.Checked)
            toppings.Add("  Roasted Garlic Toppings");

        if (checkBox14.Checked)
            toppings.Add("  Shredded Chicken Toppings");

        if (checkBox15.Checked)
            drinks.Add(new("Coke - Can", textBox1.Text));
        else
            textBox1.Clear();

        if (checkBox16.Checked)
            drinks.Add(new("Diet Coke - Can", textBox2.Text));
        else
            textBox2.Clear();

        if (checkBox17.Checked)
            drinks.Add(new("Iced Tea - Can", textBox3.Text));
        else
            textBox3.Clear();

        if (checkBox18.Checked)
            drinks.Add(new("Ginger Ale - Can", textBox4.Text));
        else
            textBox4.Clear();

        if (checkBox19.Checked)
            drinks.Add(new("Sprite - Can", textBox5.Text));
        else
            textBox5.Clear();

        if (checkBox20.Checked)
            drinks.Add(new("Root Beer - Can", textBox6.Text));
        else
            textBox6.Clear();

        if (checkBox21.Checked)
            drinks.Add(new("Bottled Water", textBox7.Text));
        else
            textBox7.Clear();

        if (checkBox22.Checked)
            extras.Add("Chicken Wings");

        if (checkBox23.Checked)
            extras.Add("Poutine");

        if (checkBox24.Checked)
            extras.Add("Onion Rings");

        if (checkBox25.Checked)
            extras.Add("Cheesy Garlic Bread");

        if (checkBox26.Checked)
            extras.Add("Garlic Dip");

        if (checkBox27.Checked)
            extras.Add("BBQ Dip");

        if (checkBox28.Checked)
            extras.Add("Sour Cream Dip");

        var existing = new List<QuotePizzaOrderExistingLine>();

        foreach (ListViewItem item in listView1.Items)
            existing.Add(new(item.Text, item.SubItems[1].Text, item.SubItems[2].Text));

        var result = quotePizzaOrder.QuotePizzaOrder(new(size, crust, toppings, drinks, extras, existing));

        if (!result.IsSuccess)
        {
            MessageBox.Show(result.Message);

            return;
        }

        listView1.Items.Clear();

        foreach (var line in result.Data.Items)
        {
            var item = new ListViewItem(line.Description);

            item.SubItems.Add(line.Quantity);
            item.SubItems.Add(line.Price.ToString(CultureInfo.CurrentCulture));

            listView1.Items.Add(item);
        }

        textBox8.Text = result.Data.SubTotal.ToString("C2");

        textBox9.Text = result.Data.Tax.ToString("C2");

        textBox10.Text = result.Data.Total.ToString("C2");

        tabControl1.SelectTab("tabPage2");

        #endregion
    }
}
