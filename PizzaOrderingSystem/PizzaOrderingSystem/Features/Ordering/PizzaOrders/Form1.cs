using Microsoft.Extensions.DependencyInjection;
using PizzaOrderingSystem.Features.Ordering.PizzaOrders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaOrderingSystem
{
    public partial class Form1 : Form
    {
        private readonly PizzaOrdersQuotePizzaOrderService quotePizzaOrder;

        private readonly PizzaOrdersTakePizzaPaymentService takePizzaPayment;

        public Form1() : this(
            Shared.AppServices.Provider.GetRequiredService<PizzaOrdersQuotePizzaOrderService>(),
            Shared.AppServices.Provider.GetRequiredService<PizzaOrdersTakePizzaPaymentService>())
        {
        }

        public Form1(
            PizzaOrdersQuotePizzaOrderService quotePizzaOrder,
            PizzaOrdersTakePizzaPaymentService takePizzaPayment)
        {
            #region Initialize Form1

            this.quotePizzaOrder = quotePizzaOrder;
            this.takePizzaPayment = takePizzaPayment;

            InitializeComponent();

            #endregion
        }

        private void button2_Click(object sender, EventArgs e)
        {
            #region button2 Click

            tabControl1.SelectTab("tabPage1");

            #endregion
        }

        private void button3_Click(object sender, EventArgs e)
        {
            #region button3 Click

            tabControl1.SelectTab("tabPage3");

            textBox19.Text = textBox10.Text;

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Configure radio button1

            radioButton1.Checked = true;

            radioButton5.Checked = true;

            textBox8.Enabled = false;

            textBox9.Enabled = false;

            textBox10.Enabled = false;

            textBox19.Enabled = false;

            textBox21.Enabled = false;

            comboBox1.Items.Add("Alberta");
            comboBox1.Items.Add("British Columbia");
            comboBox1.Items.Add("Manitoba");
            comboBox1.Items.Add("New Brunswick");
            comboBox1.Items.Add("Newfoundland and Labrador");
            comboBox1.Items.Add("Ontario");
            comboBox1.Items.Add("Prince Edward Island");
            comboBox1.Items.Add("Quebec");
            comboBox1.Items.Add("Saskatchewan");

            comboBox2.Items.Add("Cash");
            comboBox2.Items.Add("Credit Card");
            comboBox2.Items.Add("Debit Card");
            comboBox2.Items.Add("Promo Card");

            button8.Enabled = false;

            #endregion
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box1 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box2 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box3 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box4 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box5 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box6 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box7 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            #region button4 Click

            listView1.Items.Clear();

            textBox8.Text = "";

            textBox9.Text = "";

            textBox10.Text = "";

            #endregion
        }

        private void button5_Click(object sender, EventArgs e)
        {
            #region button5 Click

            this.Close();

            #endregion
        }

        private void textBox20_KeyPress(object sender, KeyPressEventArgs e)
        {
            #region text Box20 Key Press

            char q = e.KeyChar;

            if (!Char.IsDigit(q) && q != 8 && q != 46)
            {
                e.Handled = true;
            }

            #endregion
        }

        private void button6_Click(object sender, EventArgs e)
        {
            #region button6 Click

            tabControl1.SelectTab("tabPage2");

            #endregion
        }

        private void button8_Click(object sender, EventArgs e)
        {
            #region button8 Click

            DialogResult dialog = MessageBox.Show(
                "Thanks for ordering at Pizza Express. Your ordered items will be ready and delivered in 30 minutes. Do you want to order some more?",
                "Exit",
                MessageBoxButtons.YesNo);

            if (dialog == DialogResult.Yes)
            {
                //Clearing all data
                checkBox1.Checked = false;

                checkBox2.Checked = false;

                checkBox3.Checked = false;

                checkBox4.Checked = false;

                checkBox5.Checked = false;

                checkBox6.Checked = false;

                checkBox7.Checked = false;

                checkBox8.Checked = false;

                checkBox9.Checked = false;

                checkBox10.Checked = false;

                checkBox11.Checked = false;

                checkBox12.Checked = false;

                checkBox13.Checked = false;

                checkBox14.Checked = false;

                checkBox15.Checked = false;

                checkBox16.Checked = false;

                checkBox17.Checked = false;

                checkBox18.Checked = false;

                checkBox19.Checked = false;

                checkBox20.Checked = false;

                checkBox21.Checked = false;

                checkBox22.Checked = false;

                checkBox23.Checked = false;

                checkBox24.Checked = false;

                checkBox25.Checked = false;

                checkBox26.Checked = false;

                checkBox27.Checked = false;

                checkBox28.Checked = false;

                textBox1.Text = "";

                textBox2.Text = "";

                textBox3.Text = "";

                textBox4.Text = "";

                textBox5.Text = "";

                textBox6.Text = "";

                textBox7.Text = "";

                listView1.Items.Clear();

                textBox8.Text = "";

                textBox9.Text = "";

                textBox10.Text = "";

                textBox11.Text = "";

                textBox12.Text = "";

                textBox13.Text = "";

                textBox14.Text = "";

                textBox15.Text = "";

                textBox16.Text = "";

                textBox17.Text = "";

                textBox18.Text = "";

                textBox19.Text = "";

                textBox20.Text = "";

                textBox21.Text = "";

                comboBox1.Text = "";

                comboBox2.Text = "";

                tabControl1.SelectTab("tabPage1");
            }
            else if (dialog == DialogResult.No)
            {
                this.Close();
            }

            #endregion
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            #region combo Box2 Selected Index Changed

            if (comboBox2.Text == "Cash")
            {
                textBox18.Enabled = false;
            }

            #endregion
        }
    }
}//cpfn
