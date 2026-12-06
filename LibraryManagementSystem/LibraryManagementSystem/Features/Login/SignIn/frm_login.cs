using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Features.Security.SignIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagementSystem.Shared;

namespace LibraryManagementSystem
{
    public partial class frm_login : Form
    {
        private readonly SignInAuthenticateUserService authenticateUser;

        public frm_login() : this(Shared.AppServices.Provider.GetRequiredService<SignInAuthenticateUserService>())
        {
        }

        public frm_login(SignInAuthenticateUserService authenticateUser)
        {
            #region Initialize frm login

            this.authenticateUser = authenticateUser;

            InitializeComponent();

            #endregion
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            #region Cancel Click

            this.Close();

            #endregion
        }
    }
}
