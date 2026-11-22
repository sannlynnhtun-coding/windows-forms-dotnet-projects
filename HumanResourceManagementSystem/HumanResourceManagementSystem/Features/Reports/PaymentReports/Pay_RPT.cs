using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Reports.PaymentReports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HumanResourceManagementSystem
{
    public partial class Pay_RPT : Form
    {
        private readonly IServiceProvider services;

        public Pay_RPT() : this(AppServices.Provider)
        {
        }

        public Pay_RPT(IServiceProvider services)
        {
            #region Initialize Pay RPT

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private void Pay_RPT_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region button1 Click

            var result = services.GetRequiredService<PaymentReportsGetPaymentReportService>().GetPaymentReport(
                new(
                txtempid.Text,
                dateTimePicker1.Value));

            if (result.IsError)
            {
                MessageBox.Show(result.Message);

                return;
            }

            HRMS_DBDataSet1.Pay_Details.Clear();

            HRMS_DBDataSet1.Pay_Details.Merge(result.Data.Table);

            reportViewer1.RefreshReport();

            #endregion
        }

        private void Pay_RPT_FormClosing(object sender, FormClosingEventArgs e)
        {
            #region Pay RPT Form Closing

            reportViewer1.LocalReport.ReleaseSandboxAppDomain();

            #endregion
        }
    }
}
