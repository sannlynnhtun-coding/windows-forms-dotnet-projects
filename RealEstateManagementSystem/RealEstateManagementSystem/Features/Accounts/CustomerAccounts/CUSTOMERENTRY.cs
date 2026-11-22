using Shared;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.CustomerAccounts;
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
    public partial class CUSTOMERENTRY : Form
    {
        private readonly IServiceProvider services;

        public CUSTOMERENTRY() : this(AppServices.Provider)
        {
        }

        public CUSTOMERENTRY(IServiceProvider services)
        {
            #region Initialize CUSTOMERENTRY

            this.services = services;

            InitializeComponent();

            #endregion
        }

        public void Reset()
        {
            #region Prepare result

            var result = services
                .GetRequiredService<CustomerAccountsGetCustomerAccountEditorService>()
                .GetCustomerAccountEditor(
                new(
                lblpath.Text));

            #endregion

            #region Process conditional steps

            if (result.IsError)
            {
                MessageBox.Show(result.Message);

                return;
            }

            #endregion

            #region Clear

            this.ClearInputFields();

            txtcustid.Text = result.Data.NextId;

            btn_save.Enabled = true;

            btn_update.Enabled = false;

            btn_delete.Enabled = false;

            #endregion
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            #region btn new Click

            Reset();

            #endregion
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            #region btn close Click

            this.Close();

            #endregion
        }
    }
}
