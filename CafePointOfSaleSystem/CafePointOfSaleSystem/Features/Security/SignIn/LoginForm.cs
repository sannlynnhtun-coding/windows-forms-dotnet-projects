using Microsoft.Extensions.DependencyInjection;
using CafePointOfSaleSystem.Features.Security.SignIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafePointOfSaleSystem
{
    public partial class LoginForm : Form
    {
        private readonly SignInAuthenticateUserService authenticateUser;

        public LoginForm() : this(Shared.AppServices.Provider.GetRequiredService<SignInAuthenticateUserService>())
        {
        }

        public LoginForm(SignInAuthenticateUserService authenticateUser)
        {
            #region Initialize Login Form

            this.authenticateUser = authenticateUser;

            InitializeComponent();

            #endregion
        }

        private void llblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            #region llbl Register Link Clicked

            RegisterForm rf1 = new RegisterForm();

            rf1.Show();

            #endregion
        }
    }
}
