using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Features.Security.SignIn;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstateManagementSystem
{
    public partial class Login : Form
    {
        private readonly SignInAuthenticateUserService authenticateUser;

        private readonly RealEstateManagementSystem.Features.Security.SignIn.SignInCheckApplicationLicenseService license;

        public Login() : this(
            Shared.AppServices.Provider.GetRequiredService<SignInAuthenticateUserService>(),
            Shared.AppServices.Provider.GetRequiredService<RealEstateManagementSystem.Features.Security.SignIn.SignInCheckApplicationLicenseService>())
        {
        }

        public Login(
            SignInAuthenticateUserService authenticateUser,
            RealEstateManagementSystem.Features.Security.SignIn.SignInCheckApplicationLicenseService license)
        {
            #region Initialize Login

            this.authenticateUser = authenticateUser;
            this.license = license;

            InitializeComponent();

            #endregion
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }
    }
}
