using Microsoft.Extensions.DependencyInjection;
using PayrollSystem.Features.Security.SignIn;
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
    public partial class frm_login : Form
    {
        private Form1 frm;

        private readonly SignInAuthenticateUserService authenticateUser;

        public frm_login(Form1 frm) : this(
            frm,
            Shared.AppServices.Provider.GetRequiredService<SignInAuthenticateUserService>())
        {
        }

        public frm_login(Form1 frm, SignInAuthenticateUserService authenticateUser)
        {
            #region Initialize frm login

            this.authenticateUser = authenticateUser;

            InitializeComponent();

            this.frm = frm;

            #endregion
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            #region btn cancel Click

            this.Close();

            #endregion
        }
    }
}
