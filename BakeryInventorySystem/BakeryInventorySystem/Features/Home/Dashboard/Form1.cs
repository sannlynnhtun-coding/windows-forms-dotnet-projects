using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BakeryInventorySystem.Properties;

namespace BakeryInventorySystem
{
    public partial class Form1 : Form
    {
        private readonly IServiceProvider services;

        public Form1() : this(AppServices.Provider)
        {
        }

        public Form1(IServiceProvider services)
        {
            #region Initialize Form1

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private void shwfrm(Form frm)
        {
            #region Shwfrm

            using (frm)
                frm.ShowDialog(this);

            #endregion
        }

        public void enable_menu()
        {
            #region enable menu

            tsBread.Enabled = true;

            tsListofProducts.Enabled = true;

            tsLogin.Text = "Logout";
            tsLogin.Image = Properties.Resources.logout;

            tsReport.Enabled = true;

            tsStockin.Enabled = true;

            tsStockout.Enabled = true;

            tsUser.Enabled = true;

            #endregion
        }

        private void disable_menu()
        {
            #region disable menu

            tsBread.Enabled = false;

            tsListofProducts.Enabled = false;

            tsLogin.Text = "Login";
            tsLogin.Image = Properties.Resources.login;

            tsReport.Enabled = false;

            tsStockin.Enabled = false;

            tsStockout.Enabled = false;

            tsUser.Enabled = false;

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Form1 Load

            disable_menu();

            #endregion
        }

        private void tsBread_Click(object sender, EventArgs e)
        {
            #region ts Bread Click

            shwfrm(services.GetRequiredService<frmProduct>());

            #endregion
        }

        private void tsListofProducts_Click(object sender, EventArgs e)
        {
            #region ts Listof Products Click

            shwfrm(services.GetRequiredService<frmListofProducts>());

            #endregion
        }

        private void tsStockin_Click(object sender, EventArgs e)
        {
            #region ts Stockin Click

            shwfrm(services.GetRequiredService<frmStockin>());

            #endregion
        }

        private void tsStockout_Click(object sender, EventArgs e)
        {
            #region ts Stockout Click

            shwfrm(services.GetRequiredService<frmStockout>());

            #endregion
        }

        private void tsUser_Click(object sender, EventArgs e)
        {
            #region ts User Click

            shwfrm(services.GetRequiredService<frmUser>());

            #endregion
        }

        private void tsReport_Click(object sender, EventArgs e)
        {
            #region ts Report Click

            shwfrm(services.GetRequiredService<frmInventoryReports>());

            #endregion
        }

        private void tsLogin_Click(object sender, EventArgs e)
        {
            #region ts Login Click

            if (tsLogin.Text == "Login")
            {
                shwfrm(new frmLogin(this));
            }
            else
            {
                disable_menu();
            }

            #endregion
        }
    }
}
