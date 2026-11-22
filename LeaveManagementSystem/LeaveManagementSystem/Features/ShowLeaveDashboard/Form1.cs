using Microsoft.Extensions.DependencyInjection;
using LeaveManagementSystem.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LeaveManagementSystem.Properties;

namespace LeaveManagementSystem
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

        private void showFrm(Form frm)
        {
            #region Show Frm

            using (frm)
                frm.ShowDialog(this);

            #endregion
        }

        public void enabled_menu()
        {
            #region enabled menu

            tsEmployee.Enabled = true;

            tsFind.Enabled = true;

            tsLeave.Enabled = true;

            tsMaintenance.Enabled = true;

            tsReports.Enabled = true;

            tsUser.Enabled = true;

            tsLogin.Text = "Logout";
            tsLogin.Image = Properties.Resources.logout;

            #endregion
        }

        public void disabled_menu()
        {
            #region disabled menu

            tsEmployee.Enabled = false;

            tsFind.Enabled = false;

            tsLeave.Enabled = false;

            tsMaintenance.Enabled = false;

            tsReports.Enabled = false;

            tsUser.Enabled = false;

            tsLogin.Text = "Login";
            tsLogin.Image = Properties.Resources.login;

            #endregion
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            #region timer1 Tick

            label1.Text = DateTime.Now.ToString("hh:mm:ss");

            label2.Text = DateTime.Now.ToString("MM/dd/yyyy");

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Form1 Load

            timer1.Start();

            disabled_menu();

            #endregion
        }

        private void tsEmployee_Click(object sender, EventArgs e)
        {
            #region ts Employee Click

            showFrm(services.GetRequiredService<Func<string, string, frmEmployee>>()("", "Add New Employee"));

            #endregion
        }

        private void tsMaintenance_Click(object sender, EventArgs e)
        {
            #region ts Maintenance Click

            showFrm(services.GetRequiredService<frmMaintenance>());

            #endregion
        }

        private void tsFind_Click(object sender, EventArgs e)
        {
            #region ts Find Click

            showFrm(services.GetRequiredService<frmListofEmployee>());

            #endregion
        }

        private void tsLeave_Click(object sender, EventArgs e)
        {
            #region ts Leave Click

            showFrm(services.GetRequiredService<frmApplyLeave>());

            #endregion
        }

        private void tsUser_Click(object sender, EventArgs e)
        {
            #region ts User Click

            showFrm(services.GetRequiredService<frmUser>());

            #endregion
        }

        private void tsReports_Click(object sender, EventArgs e)
        {
            #region ts Reports Click

            showFrm(services.GetRequiredService<frmReports>());

            #endregion
        }

        private void tsLogin_Click(object sender, EventArgs e)
        {
            #region ts Login Click

            if (tsLogin.Text == "Login")
            {
                showFrm(new frmLogin(this));
            }
            else
            {
                disabled_menu();
            }

            #endregion
        }
    }
}
