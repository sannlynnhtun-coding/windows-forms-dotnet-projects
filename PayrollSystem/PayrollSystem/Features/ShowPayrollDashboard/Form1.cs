using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            #region Initialize Form1

            InitializeComponent();

            #endregion
        }

        public void enable_menu()
        {
            #region enable menu

            tsLogin.Text = "Logout";
            tsLogin.Image = PayrollSystem.Properties.Resources.logoutCLIP;

            tsEmployee.Enabled = true;

            tsPayroll.Enabled = true;

            tsUser.Enabled = true;

            tsReport.Enabled = true;

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void closeChildForm()
        {
            #region Close Child Form

            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            #endregion
        }

        private void showFrm(Form frm)
        {
            #region Apply operation changes

            this.IsMdiContainer = true;

            frm.MdiParent = this;

            frm.Show();

            #endregion
        }

        private void tsEmployee_Click(object sender, EventArgs e)
        {
            #region ts Employee Click

            closeChildForm();

            showFrm(Shared.AppServices.Provider.GetRequiredService<frm_Employees>());

            #endregion
        }

        private void tsPayroll_Click(object sender, EventArgs e)
        {
            #region ts Payroll Click

            closeChildForm();

            showFrm(Shared.AppServices.Provider.GetRequiredService<frm_Payroll>());

            #endregion
        }

        private void tsUser_Click(object sender, EventArgs e)
        {
            #region ts User Click

            closeChildForm();

            showFrm(Shared.AppServices.Provider.GetRequiredService<frm_user>());

            #endregion
        }

        private void tsReport_Click(object sender, EventArgs e)
        {
            #region ts Report Click

            closeChildForm();

            showFrm(Shared.AppServices.Provider.GetRequiredService<frm_reports>());

            #endregion
        }

        private void tsLogin_Click(object sender, EventArgs e)
        {
            #region ts Login Click

            if (tsLogin.Text == "Login")
            {
                closeChildForm();

                showFrm(new frm_login(this));
            }
            else
            {
                tsLogin.Text = "Login";
                tsLogin.Image = PayrollSystem.Properties.Resources._lock;

                tsEmployee.Enabled = false;

                tsPayroll.Enabled = false;

                tsUser.Enabled = false;

                tsReport.Enabled = false;
            }

            #endregion
        }
    }
}
