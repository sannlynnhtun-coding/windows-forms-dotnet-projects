using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BillingSystem
{
    public partial class Form1 : Form
    {
        private readonly BillingSystem.Features.Sales.Billing.BillingCalculateBillService calculateBill;

        public Form1() : this(
            Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<BillingSystem.Features.Sales.Billing.BillingCalculateBillService>(
            Shared.AppServices.Provider))
        {
        }

        public Form1(BillingSystem.Features.Sales.Billing.BillingCalculateBillService calculateBill)
        {
            #region Initialize Form1

            this.calculateBill = calculateBill;

            InitializeComponent();

            #endregion
            //test
        }

        private void button3_Click(object sender, EventArgs e)
        { //btnReset

            #region button3 Click

            txtLatte.Text = "0";

            txtEspresso.Text = "0";

            txtMocha.Text = "0";

            txtValeCoffee.Text = "0";

            txtCappu.Text = "0";

            txtAfricanCoffee.Text = "0";

            txtMilkTea.Text = "0";

            txtChineseTea.Text = "0";

            txtCoffeCake.Text = "0";

            txtRedValvetCake.Text = "0";

            txtBlackForestCake.Text = "0";

            txtBostonCream.Text = "0";

            txtLagosChoco.Text = "0";

            txtKillburnChoco.Text = "0";

            txtCheeseCake.Text = "0";

            txtRainbowCake.Text = "0";

            lblCakeCost.Text = "0";

            lblDrinkCost.Text = "0";

            lblSvcCharge.Text = "2.50";

            lblTax.Text = "0";

            lblSubTotal.Text = "0";

            lblTotal.Text = "0";

            chkLatte.Checked = false;

            chkEspresso.Checked = false;

            chkMocha.Checked = false;

            chkValeCoffee.Checked = false;

            chkCappucino.Checked = false;

            chkAfricanCoffe.Checked = false;

            chkMilkTea.Checked = false;

            chkChineseTea.Checked = false;

            chkRedValvet.Checked = false;

            chkCoffe.Checked = false;

            chkBlackForest.Checked = false;

            chkBostonCream.Checked = false;

            checkBox13.Checked = false;

            chkKilburnChoco.Checked = false;

            chkCheese.Checked = false;

            chkRainbowCake.Checked = false;

            #endregion
        }

        private void button2_Click(object sender, EventArgs e)
        {
            #region button2 Click

            //btnReceipt
            rtfReceipt.Clear();

            // rtfReceipt.AppendText(Environment.NewLine);
            rtfReceipt.AppendText("-------------------------------------------------------------" + Environment.NewLine);

            rtfReceipt.AppendText("\t\t" + "Cafe Mercedez" + Environment.NewLine);

            rtfReceipt.AppendText("-------------------------------------------------------------" + Environment.NewLine);

            rtfReceipt.AppendText("Latte \t\t\t\t" + txtLatte.Text + Environment.NewLine);

            rtfReceipt.AppendText("Espresso \t\t\t" + txtEspresso.Text + Environment.NewLine);

            rtfReceipt.AppendText("Mocha \t\t\t\t" + txtMocha.Text + Environment.NewLine);

            rtfReceipt.AppendText("ValeCoffe \t\t\t" + txtValeCoffee.Text + Environment.NewLine);

            rtfReceipt.AppendText("Capuucino \t\t\t" + txtCappu.Text + Environment.NewLine);

            rtfReceipt.AppendText("African Coffee \t\t\t" + txtAfricanCoffee.Text + Environment.NewLine);

            rtfReceipt.AppendText("Milk Tea \t\t\t" + txtMilkTea.Text + Environment.NewLine);

            rtfReceipt.AppendText("Chinese Tea \t\t\t" + txtChineseTea.Text + Environment.NewLine);

            rtfReceipt.AppendText("Coffee Cake \t\t\t" + txtCoffeCake.Text + Environment.NewLine);

            rtfReceipt.AppendText("Red Valvet Cake \t\t" + txtRedValvetCake.Text + Environment.NewLine);

            rtfReceipt.AppendText("Black Forest Cake \t\t" + txtBlackForestCake.Text + Environment.NewLine);

            rtfReceipt.AppendText("Boston Cream Cake \t\t" + txtBostonCream.Text + Environment.NewLine);

            rtfReceipt.AppendText("Lagos Chocolate Cake \t\t" + txtLagosChoco.Text + Environment.NewLine);

            rtfReceipt.AppendText("Kilburn Chocolate Cake \t\t" + txtKillburnChoco.Text + Environment.NewLine);

            rtfReceipt.AppendText("Cheese Cake \t\t\t" + txtCheeseCake.Text + Environment.NewLine);

            rtfReceipt.AppendText("Rainbow Cake \t\t\t" + txtRainbowCake.Text + Environment.NewLine);

            rtfReceipt.AppendText("-------------------------------------------------------------" + Environment.NewLine);

            rtfReceipt.AppendText("Service Charge \t\t" + lblSvcCharge.Text + Environment.NewLine);

            rtfReceipt.AppendText("-------------------------------------------------------------" + Environment.NewLine);

            rtfReceipt.AppendText("Tax \t\t\t\t" + lblTax.Text + Environment.NewLine);

            rtfReceipt.AppendText("Sub Total \t\t\t" + lblSubTotal.Text + Environment.NewLine);

            rtfReceipt.AppendText("Total Cost \t\t\t" + lblTotal.Text + Environment.NewLine);

            rtfReceipt.AppendText("-------------------------------------------------------------" + Environment.NewLine);

            rtfReceipt.AppendText(lblTimer.Text + "\t" + lblDate.Text);

            #endregion
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            #region btn Exit Click

            Application.Exit();

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Configure lbl date

            lblDate.Text = DateTime.Now.ToShortDateString();

            timer1.Start();

            txtLatte.Text = "0";

            txtEspresso.Text = "0";

            txtMocha.Text = "0";

            txtValeCoffee.Text = "0";

            txtCappu.Text = "0";

            txtAfricanCoffee.Text = "0";

            txtMilkTea.Text = "0";

            txtChineseTea.Text = "0";

            txtCoffeCake.Text = "0";

            txtRedValvetCake.Text = "0";

            txtBlackForestCake.Text = "0";

            txtBostonCream.Text = "0";

            txtLagosChoco.Text = "0";

            txtKillburnChoco.Text = "0";

            txtCheeseCake.Text = "0";

            txtRainbowCake.Text = "0";

            lblCakeCost.Text = "0";

            lblDrinkCost.Text = "0";

            lblSvcCharge.Text = "2.50";

            lblSubTotal.Text = "0";

            lblTax.Text = "0";

            lblTotal.Text = "0";

            txtLatte.Enabled = false;

            txtEspresso.Enabled = false;

            ;

            txtMocha.Enabled = false;

            txtValeCoffee.Enabled = false;

            txtCappu.Enabled = false;

            txtAfricanCoffee.Enabled = false;

            txtMilkTea.Enabled = false;

            txtChineseTea.Enabled = false;

            txtCoffeCake.Enabled = false;

            txtRedValvetCake.Enabled = false;

            txtBlackForestCake.Enabled = false;

            txtBostonCream.Enabled = false;

            txtLagosChoco.Enabled = false;

            txtKillburnChoco.Enabled = false;

            txtCheeseCake.Enabled = false;

            txtRainbowCake.Enabled = false;

            chkLatte.Checked = false;

            chkEspresso.Checked = false;

            chkMocha.Checked = false;

            chkValeCoffee.Checked = false;

            chkCappucino.Checked = false;

            chkAfricanCoffe.Checked = false;

            chkMilkTea.Checked = false;

            chkChineseTea.Checked = false;

            chkRedValvet.Checked = false;

            chkCoffe.Checked = false;

            chkBlackForest.Checked = false;

            chkBostonCream.Checked = false;

            checkBox13.Checked = false;

            chkKilburnChoco.Checked = false;

            chkCheese.Checked = false;

            chkRainbowCake.Checked = false;

            rtfReceipt.Clear();

            #endregion
        }

        private void chkLatte_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Latte Checked Changed

            if (chkLatte.Checked == true)
            {
                txtLatte.Enabled = true;
            }
            else
            {
                txtLatte.Enabled = false;
                txtLatte.Text = "0";
            }

            #endregion
        }

        private void txtLatte_Click(object sender, EventArgs e)
        {
            #region txt Latte Click

            txtLatte.Text = "";

            txtLatte.Focus();

            #endregion
        }

        private void chkEspresso_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Espresso Checked Changed

            if (chkEspresso.Checked == true)
            {
                txtEspresso.Enabled = true;
            }
            else
            {
                txtEspresso.Enabled = false;
                txtEspresso.Text = "0";
            }

            #endregion
        }

        private void txtEspresso_Click(object sender, EventArgs e)
        {
            #region txt Espresso Click

            txtEspresso.Text = "";

            txtEspresso.Focus();

            #endregion
        }

        private void chkMocha_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Mocha Checked Changed

            if (chkMocha.Checked == true)
            {
                txtMocha.Enabled = true;
            }
            else
            {
                txtMocha.Enabled = false;
                txtMocha.Text = "0";
            }

            #endregion
        }

        private void txtMocha_Click(object sender, EventArgs e)
        {
            #region txt Mocha Click

            txtMocha.Text = "";

            txtMocha.Focus();

            #endregion
        }

        private void chkValeCoffee_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Vale Coffee Checked Changed

            if (chkValeCoffee.Checked == true)
            {
                txtValeCoffee.Enabled = true;
            }
            else
            {
                txtValeCoffee.Enabled = false;
                txtValeCoffee.Text = "0";
            }

            #endregion
        }

        private void txtValeCoffee_Click(object sender, EventArgs e)
        {
            #region txt Vale Coffee Click

            txtValeCoffee.Text = "";

            txtValeCoffee.Focus();

            #endregion
        }

        private void chkCappucino_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Cappucino Checked Changed

            if (chkCappucino.Checked == true)
            {
                txtCappu.Enabled = true;
            }
            else
            {
                txtCappu.Enabled = false;
                txtCappu.Text = "0";
            }

            #endregion
        }

        private void txtCappu_Click(object sender, EventArgs e)
        {
            #region txt Cappu Click

            txtCappu.Text = "";

            txtCappu.Focus();

            #endregion
        }

        private void chkAfricanCoffe_CheckedChanged(object sender, EventArgs e)
        {
            #region chk African Coffe Checked Changed

            if (chkAfricanCoffe.Checked == true)
            {
                txtAfricanCoffee.Enabled = true;
            }
            else
            {
                txtAfricanCoffee.Enabled = false;
                txtAfricanCoffee.Text = "0";
            }

            #endregion
        }

        private void txtAfricanCoffee_Click(object sender, EventArgs e)
        {
            #region txt African Coffee Click

            txtAfricanCoffee.Text = "";

            txtAfricanCoffee.Focus();

            #endregion
        }

        private void chkMilkTea_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Milk Tea Checked Changed

            if (chkMilkTea.Checked == true)
            {
                txtMilkTea.Enabled = true;
            }
            else
            {
                txtMilkTea.Enabled = false;
                txtMilkTea.Text = "0";
            }

            #endregion
        }

        private void txtMilkTea_Click(object sender, EventArgs e)
        {
            #region txt Milk Tea Click

            txtMilkTea.Text = "";

            txtMilkTea.Focus();

            #endregion
        }

        private void chkChineseTea_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Chinese Tea Checked Changed

            if (chkChineseTea.Checked == true)
            {
                txtChineseTea.Enabled = true;
            }
            else
            {
                txtChineseTea.Enabled = false;
                txtChineseTea.Text = "0";
            }

            #endregion
        }

        private void txtChineseTea_Click(object sender, EventArgs e)
        {
            #region txt Chinese Tea Click

            txtChineseTea.Text = "";

            txtChineseTea.Focus();

            #endregion
        }

        private void chkCoffe_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Coffe Checked Changed

            if (chkCoffe.Checked == true)
            {
                txtCoffeCake.Enabled = true;
            }
            else
            {
                txtCoffeCake.Enabled = false;
                txtCoffeCake.Text = "0";
            }

            #endregion
        }

        private void txtCoffeCake_Click(object sender, EventArgs e)
        {
            #region txt Coffe Cake Click

            txtCoffeCake.Text = "";

            txtCoffeCake.Focus();

            #endregion
        }

        private void chkRedValvet_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Red Valvet Checked Changed

            if (chkRedValvet.Checked == true)
            {
                txtRedValvetCake.Enabled = true;
            }
            else
            {
                txtRedValvetCake.Enabled = false;
                txtRedValvetCake.Text = "0";
            }

            #endregion
        }

        private void txtRedValvetCake_Click(object sender, EventArgs e)
        {
            #region txt Red Valvet Cake Click

            txtRedValvetCake.Text = "";

            txtRedValvetCake.Focus();

            #endregion
        }

        private void chkBlackForest_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Black Forest Checked Changed

            if (chkBlackForest.Checked == true)
            {
                txtBlackForestCake.Enabled = true;
            }
            else
            {
                txtBlackForestCake.Enabled = false;
                txtBlackForestCake.Text = "0";
            }

            #endregion
        }

        private void txtBlackForestCake_Click(object sender, EventArgs e)
        {
            #region txt Black Forest Cake Click

            txtBlackForestCake.Text = "";

            txtBlackForestCake.Focus();

            #endregion
        }

        private void chkBostonCream_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Boston Cream Checked Changed

            if (chkBostonCream.Checked == true)
            {
                txtBostonCream.Enabled = true;
            }
            else
            {
                txtBostonCream.Enabled = false;
                txtBostonCream.Text = "0";
            }

            #endregion
        }

        private void txtBostonCream_Click(object sender, EventArgs e)
        {
            #region txt Boston Cream Click

            txtBostonCream.Text = "";

            txtBostonCream.Focus();

            #endregion
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            #region check Box13 Checked Changed

            if (checkBox13.Checked == true)
            {
                txtLagosChoco.Enabled = true;
            }
            else
            {
                txtLagosChoco.Enabled = false;
                txtLagosChoco.Text = "0";
            }

            #endregion
        }

        private void txtLagosChoco_Click(object sender, EventArgs e)
        {
            #region txt Lagos Choco Click

            txtLagosChoco.Text = "";

            txtLagosChoco.Focus();

            #endregion
        }

        private void chkKilburnChoco_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Kilburn Choco Checked Changed

            if (chkKilburnChoco.Checked == true)
            {
                txtKillburnChoco.Enabled = true;
            }
            else
            {
                txtKillburnChoco.Enabled = false;
                txtKillburnChoco.Text = "0";
            }

            #endregion
        }

        private void txtKillburnChoco_Click(object sender, EventArgs e)
        {
            #region txt Killburn Choco Click

            txtKillburnChoco.Text = "";

            txtKillburnChoco.Focus();

            #endregion
        }

        private void chkCheese_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Cheese Checked Changed

            if (chkCheese.Checked == true)
            {
                txtCheeseCake.Enabled = true;
            }
            else
            {
                txtCheeseCake.Enabled = false;
                txtCheeseCake.Text = "0";
            }

            #endregion
        }

        private void txtCheeseCake_Click(object sender, EventArgs e)
        {
            #region txt Cheese Cake Click

            txtCheeseCake.Text = "";

            txtCheeseCake.Focus();

            #endregion
        }

        private void chkRainbowCake_CheckedChanged(object sender, EventArgs e)
        {
            #region chk Rainbow Cake Checked Changed

            if (chkRainbowCake.Checked == true)
            {
                txtRainbowCake.Enabled = true;
            }
            else
            {
                txtRainbowCake.Enabled = false;
                txtRainbowCake.Text = "0";
            }

            #endregion
        }

        private void txtRainbowCake_Click(object sender, EventArgs e)
        {
            #region txt Rainbow Cake Click

            txtRainbowCake.Text = "";

            txtRainbowCake.Focus();

            #endregion
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            #region timer1 Tick

            lblTimer.Text = DateTime.Now.ToLongTimeString();

            #endregion
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region print Document1 Print Page

            e.Graphics.DrawString(rtfReceipt.Text, new Font("Arial", 14, FontStyle.Regular), Brushes.Black, 120, 120);

            #endregion
        }

        private void printToolStripButton_Click(object sender, EventArgs e)
        {
            #region print Tool Strip Button Click

            printPreviewDialog1.Document = printDocument1;

            printPreviewDialog1.ShowDialog();

            #endregion
        }

        private void newToolStripButton_Click(object sender, EventArgs e)
        {
            #region new Tool Strip Button Click

            rtfReceipt.Clear();

            #endregion
        }

        private void cutToolStripButton_Click(object sender, EventArgs e)
        {
            #region cut Tool Strip Button Click

            rtfReceipt.Cut();

            #endregion
        }

        private void copyToolStripButton_Click(object sender, EventArgs e)
        {
            #region copy Tool Strip Button Click

            rtfReceipt.Copy();

            #endregion
        }

        private void pasteToolStripButton_Click(object sender, EventArgs e)
        {
            #region paste Tool Strip Button Click

            rtfReceipt.Paste();

            #endregion
        }

        private void openToolStripButton_Click(object sender, EventArgs e)
        {
            #region open Tool Strip Button Click

            //this code will open text files
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Text Files (*.txt)|*.txt|All files (*.*)|*.*";

            if (openFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                rtfReceipt.LoadFile(openFile.FileName, RichTextBoxStreamType.PlainText);
            }

            #endregion
        }

        private void saveToolStripButton_Click(object sender, EventArgs e)
        {
            #region save Tool Strip Button Click

            //this code will save text files
            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.FileName = "Notepad Text";
            saveFile.Filter = "Text Files (*.txt)|*.txt|All files (*.*)|*.*";

            if (saveFile.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveFile.FileName))
                    sw.WriteLine(rtfReceipt.Text);
            }

            #endregion
        }
    }
}
