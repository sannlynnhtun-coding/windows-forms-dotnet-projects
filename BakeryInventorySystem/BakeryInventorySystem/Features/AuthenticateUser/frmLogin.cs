using Microsoft.Extensions.DependencyInjection;
using BakeryInventorySystem.Features.AuthenticateUser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BakeryInventorySystem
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

        private void frmLogin_Load(object sender, EventArgs e)
        {
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            #region Cancel Click

            this.Close();

            #endregion
        }
    }
}
