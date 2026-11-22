using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventorySystem.Properties;

namespace InventorySystem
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

        public void closeForm()
        {
            #region Close Form

            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            #endregion
        }

        public void enabled_menu()
        {
            #region enabled menu

            ts_ManageUsers.Enabled = true;

            ts_Report.Enabled = true;

            ts_Return.Enabled = true;

            ts_StockOut.Enabled = true;

            ts_stocks.Enabled = true;

            ts_Login.Text = "Logout";
            ts_Login.Image = Resources.lock_open;

            ts_settings.Enabled = true;

            #endregion
        }

        public void disabled_menu()
        {
            #region disabled menu

            ts_ManageUsers.Enabled = false;

            ts_Report.Enabled = false;

            ts_Return.Enabled = false;

            ts_StockOut.Enabled = false;

            ts_stocks.Enabled = false;

            ts_Login.Image = Resources.login;

            ts_settings.Enabled = false;

            #endregion
        }

        public void showFrm(Form frm)
        {
            #region Apply operation changes

            this.IsMdiContainer = true;

            frm.MdiParent = this;

            frm.Show();

            #endregion
        }

        private void ts_stocks_Click(object sender, EventArgs e)
        {
            #region ts stocks Click

            closeForm();

            showFrm(services.GetRequiredService<frmItems>());

            #endregion
        }

        private void ts_StockOut_Click(object sender, EventArgs e)
        {
            #region ts Stock Out Click

            closeForm();

            showFrm(services.GetRequiredService<frmStockOut>());

            #endregion
        }

        private void ts_Return_Click(object sender, EventArgs e)
        {
            #region ts Return Click

            closeForm();

            showFrm(services.GetRequiredService<frmReturn>());

            #endregion
        }

        private void ts_ManageUsers_Click(object sender, EventArgs e)
        {
            #region ts Manage Users Click

            closeForm();

            showFrm(services.GetRequiredService<frmUsers>());

            #endregion
        }

        private void ts_Report_Click(object sender, EventArgs e)
        {
            #region ts Report Click

            closeForm();

            showFrm(services.GetRequiredService<frmReport>());

            #endregion
        }

        private void ts_Login_Click(object sender, EventArgs e)
        {
            #region ts Login Click

            if (ts_Login.Text == "Login")
            {
                closeForm();

                showFrm(new frmLogin(this));
            }
            else
            {
                closeForm();

                disabled_menu();

                ts_Login.Text = "Login";
            }

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Form1 Load

            disabled_menu();

            #endregion
        }

        private void ts_settings_Click(object sender, EventArgs e)
        {
            #region ts settings Click

            closeForm();

            showFrm(services.GetRequiredService<frmSettings>());

            #endregion
        }
    }
}
