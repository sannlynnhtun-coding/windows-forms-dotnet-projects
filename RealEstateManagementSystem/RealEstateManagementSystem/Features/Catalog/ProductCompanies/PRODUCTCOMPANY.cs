using Shared;
using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
using RealEstateManagementSystem.Features.Catalog.ProductCompanies;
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
    public partial class PRODUCTCOMPANY : Form
    {
        PRODUCTCREATION ths;

        private readonly IServiceProvider services;

        public PRODUCTCOMPANY(PRODUCTCREATION frm) : this(frm, AppServices.Provider)
        {
        }

        public PRODUCTCOMPANY(PRODUCTCREATION frm, IServiceProvider services)
        {
            #region Initialize PRODUCTCOMPANY

            this.services = services;

            InitializeComponent();

            ths = frm;

            lblpath.Text = ths.lblpath.Text;

            #endregion
        }

        public void Reset()
        {
            #region Prepare result

            var result = services
                .GetRequiredService<ProductCompaniesGetProductCompanyEditorService>()
                .GetProductCompanyEditor(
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

            lblcompanyid.Text = result.Data.NextId;

            dgwCompany.Rows.Clear();

            #endregion

            #region Process items

            foreach (System.Data.DataRow row in result.Data.Table.Rows)
                dgwCompany.Rows.Add(row.ItemArray);

            #endregion

            #region Configure btn save

            btnSave.Enabled = true;

            btnUpdate.Enabled = false;

            btnDelete.Enabled = false;

            #endregion
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            #region btn New Click

            Reset();

            #endregion
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            #region btn Close Click

            this.Close();

            #endregion
        }

        private void dgwCompany_MouseClick(object sender, MouseEventArgs e)
        {
            #region dgw Company Mouse Click

            try
            {
                lblcompanyid.Text = dgwCompany.SelectedRows[0].Cells[0].Value.ToString();

                txtCompanyName.Text = dgwCompany.SelectedRows[0].Cells[1].Value.ToString();

                btnDelete.Enabled = true;

                btnUpdate.Enabled = true;

                btnSave.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            #endregion
        }

        private void PRODUCTCOMPANY_FormClosed(object sender, FormClosedEventArgs e)
        {
            #region Prepare fc

            Form fc = Application.OpenForms["PRODUCTCREATION"];

            #endregion

            #region Process conditional steps

            if (fc != null)
            {
                ths.productcompanyresete();

                ths.cmbCompany.Focus();
            }

            #endregion
        }
    }
}
