using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Features.AuthenticateUser;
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
        private readonly AuthenticateUserService authenticateUser;

        private readonly RealEstateManagementSystem.Features.CheckApplicationLicense.CheckApplicationLicenseService license;

        public Login() : this(
            Shared.AppServices.Provider.GetRequiredService<AuthenticateUserService>(),
            Shared.AppServices.Provider.GetRequiredService<RealEstateManagementSystem.Features.CheckApplicationLicense.CheckApplicationLicenseService>())
        {
        }

        public Login(
            AuthenticateUserService authenticateUser,
            RealEstateManagementSystem.Features.CheckApplicationLicense.CheckApplicationLicenseService license)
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
