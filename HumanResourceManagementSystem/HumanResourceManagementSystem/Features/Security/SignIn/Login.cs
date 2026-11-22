using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Features.Security.SignIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using HumanResourceManagementSystem;

namespace HumanResourceManagementSystem
{
    public partial class Login : Form
    {
        private readonly SignInAuthenticateUserService authenticateUser;

        public Login() : this(Shared.AppServices.Provider.GetRequiredService<SignInAuthenticateUserService>())
        {
        }

        public Login(SignInAuthenticateUserService authenticateUser)
        {
            #region Initialize Login

            this.authenticateUser = authenticateUser;

            InitializeComponent();

            #endregion
        }

        //Get a coonection
        private void btnexit_Click(object sender, EventArgs e)
        {
            #region btnexit Click

            Application.Exit();

            #endregion
        }
    }
}
