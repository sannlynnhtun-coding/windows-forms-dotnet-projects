using Microsoft.Extensions.DependencyInjection;
using InventorySystem.Features.AuthenticateUser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventorySystem
{
    public partial class frmLogin : Form
    {
        Form1 frm;

        private readonly AuthenticateUserService authenticateUser;

        public frmLogin(Form1 frm) : this(
            frm,
            Shared.AppServices.Provider.GetRequiredService<AuthenticateUserService>())
        {
        }

        public frmLogin(Form1 frm, AuthenticateUserService authenticateUser)
        {
            #region Initialize frm Login

            this.authenticateUser = authenticateUser;

            InitializeComponent();

            this.frm = frm;

            #endregion
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            #region Timer1 Tick

            lbltime.Text = DateTime.Now.ToShortTimeString();

            lbldate.Text = DateTime.Now.ToShortDateString();

            #endregion
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            #region frm Login Load

            Timer1.Start();

            #endregion
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            #region Apply operation changes

            txtpass.Clear();

            txtusername.Clear();

            txtusername.Focus();

            #endregion
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            #region Button3 Click

            this.Close();

            #endregion
        }
    }
}
