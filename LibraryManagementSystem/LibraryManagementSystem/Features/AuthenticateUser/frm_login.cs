using Microsoft.Extensions.DependencyInjection;
using LibraryManagementSystem.Features.AuthenticateUser;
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
        private readonly AuthenticateUserService authenticateUser;

        public frm_login() : this(Shared.AppServices.Provider.GetRequiredService<AuthenticateUserService>())
        {
        }

        public frm_login(AuthenticateUserService authenticateUser)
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
