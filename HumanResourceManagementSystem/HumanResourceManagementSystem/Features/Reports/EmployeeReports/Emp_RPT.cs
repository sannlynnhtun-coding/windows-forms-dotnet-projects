using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.Reports.EmployeeReports;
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
    public partial class Emp_RPT : Form
    {
        private readonly IServiceProvider services;

        public Emp_RPT() : this(AppServices.Provider)
        {
        }

        public Emp_RPT(IServiceProvider services)
        {
            #region Initialize Emp RPT

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private void Emp_RPT_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region button1 Click

            var result = services.GetRequiredService<EmployeeReportsGetEmployeeReportService>().GetEmployeeReport(
                new(
                txtEmpid.Text));

            if (result.IsError)
            {
                MessageBox.Show(result.Message);

                return;
            }

            HRMS_DBDataSet.Emp_Details.Clear();

            HRMS_DBDataSet.Emp_Details.Merge(result.Data.Table);

            reportViewer1.RefreshReport();

            #endregion
        }

        private void Emp_RPT_FormClosing(object sender, FormClosingEventArgs e)
        {
            #region Emp RPT Form Closing

            reportViewer1.LocalReport.ReleaseSandboxAppDomain();

            #endregion
        }
    }
}
