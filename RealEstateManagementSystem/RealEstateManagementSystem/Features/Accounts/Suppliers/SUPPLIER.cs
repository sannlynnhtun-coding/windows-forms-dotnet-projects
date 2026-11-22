using Shared;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Accounts.Suppliers;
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
    public partial class SUPPLIER : Form
    {
        Purchase ths;

        private readonly IServiceProvider services;

        public SUPPLIER(Purchase frm) : this(frm, AppServices.Provider)
        {
        }

        public SUPPLIER(Purchase frm, IServiceProvider services)
        {
            #region Initialize SUPPLIER

            this.services = services;

            InitializeComponent();

            ths = frm;

            lblpath.Text = ths.lblpath.Text;

            #endregion
        }

        public void Reset()
        {
            #region Prepare result

            var result = services.GetRequiredService<SuppliersGetSupplierEditorService>().GetSupplierEditor(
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

            txtSupplierid.Text = result.Data.NextId;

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

        private void SUPPLIER_FormClosed(object sender, FormClosedEventArgs e)
        {
            #region Prepare fc

            Form fc = Application.OpenForms["Purchase"];

            #endregion

            #region Process conditional steps

            if (fc != null)
            {
                ths.supplierresete();

                ths.cmbSupplier.Focus();
            }

            #endregion
        }
    }
}
