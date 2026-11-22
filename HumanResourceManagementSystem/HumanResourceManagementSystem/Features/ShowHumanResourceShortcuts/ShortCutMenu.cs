using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
using HumanResourceManagementSystem.Features.GetDashboardStatistics;
using HumanResourceManagementSystem.Features.BackupDatabase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace HumanResourceManagementSystem
{
    public partial class ShortCutMenu : Form
    {
        private readonly IServiceProvider services;

        public ShortCutMenu() : this(AppServices.Provider)
        {
        }

        public ShortCutMenu(IServiceProvider services)
        {
            #region Initialize Short Cut Menu

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            #region Execute operation and handle failures

            try
            {
                setWebTotals();
                // lbldatetime.Text = DateTime.Now.ToLongTimeString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            //listView1.Location.X = 0;
            //listView1.Location.Y = 10;

            #endregion

            #region Apply operation changes

            Commoncls.setListview(lvShortcuts, "Employee Data", 0, i64x64);

            Commoncls.setListview(lvShortcuts, "Department", 1, i64x64);

            Commoncls.setListview(lvShortcuts, "Job Profile", 2, i64x64);

            Commoncls.setListview(lvShortcuts, "Attendance Management", 3, i64x64);

            Commoncls.setListview(lvShortcuts, "Leave Management", 4, i64x64);

            Commoncls.setListview(lvShortcuts, "Payment", 5, i64x64);

            Commoncls.setListview(lvShortcuts, "User Account", 6, i64x64);

            Commoncls.setListview(lvShortcuts, "MS Excel", 7, i64x64);

            Commoncls.setListview(lvShortcuts, "Internet", 8, i64x64);

            Commoncls.setListview(lvShortcuts, "DB Backup", 9, i64x64);

            Commoncls.setListview(lvShortcuts, "Exit the System", 10, i64x64);

            Commoncls.setCreateDirectory("Errors", AppDomain.CurrentDomain.BaseDirectory);

            #endregion
            // Class1
        }

        public void setWebTotals()
        {
            #region Prepare operation data

            var result = services.GetRequiredService<GetDashboardStatisticsService>().Execute(new());

            #endregion

            #region Process conditional steps

            if (result.IsError)
            {
                MessageBox.Show(result.Message);

                return;
            }

            #endregion

            #region Prepare operation data

            var data = result.Data;

            #endregion

            #region Apply operation changes

            wbInformation.DocumentText = $"<html><body style='background:#f4f4f4;font:11px Arial'>Department: {data.Departments} &lt;&lt;&gt;&gt; Total Employees: {data.Employees} &lt;&lt;&gt;&gt; Male: {data.Male} &lt;&lt;&gt;&gt; Female: {data.Female} &lt;&lt;&gt;&gt; Today Active: {data.Active} &lt;&lt;&gt;&gt; Today Leave: {data.OnLeave}</body></html>";

            #endregion
        }

        private void Form2_Resize(object sender, EventArgs e)
        {
            #region Form2 Resize

            ControlBox = false;

            #endregion
        }

        private void lvShortcuts_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lvShortcuts_DoubleClick(object sender, EventArgs e)
        {
            #region lv Shortcuts Double Click

            switch (lvShortcuts.Items[lvShortcuts.FocusedItem.Index].SubItems[0].Text)
            {
                case "Employee Data":
                    cmsemp_det_Click(sender, e);
                    break;

                case "Department":
                    cmsF1_Click(sender, e);
                    break;

                case "Job Profile":
                    cmsF3_Click(sender, e);
                    break;

                case "Attendance Management":
                    cmsF4_Click(sender, e);
                    break;

                case "Leave Management":
                    cmsF5_Click(sender, e);
                    break;

                case "Payment":
                    cmsF6_Click(sender, e);
                    break;

                case "User Account":
                    cmsF8_Click(sender, e);
                    break;

                case "MS Excel":
                    cmsFex_Click(sender, e);
                    break;

                case "Internet":
                    cmsFIn_Click(sender, e);
                    break;

                case "DB Backup":
                    cmsback_Click(sender, e);
                    break;

                case "Windows Wordpad":
                    // cmsCtrlF6_Click(sender, e);
                    break;

                case "Exit the System":
                    cmsF7_Click(sender, e);
                    break;
            }

            #endregion
        }

        private void cmsemp_det_Click(object sender, EventArgs e)
        {
            #region cmsemp det Click

            Employee_Details Details = services.GetRequiredService<Employee_Details>();

            Details.ShowDialog();

            #endregion
        }

        private void cmsF1_Click(object sender, EventArgs e)
        {
            #region cms F1 Click

            DepartmentDetails dd = services.GetRequiredService<DepartmentDetails>();

            dd.ShowDialog();

            #endregion
            //  clsSettings.setMDIChild(DepartmentDetails.Instance(), MainMenu.publicMDIParent); 
        }

        private void cmsF3_Click(object sender, EventArgs e)
        {
            #region cms F3 Click

            JobHistoryDetails jbhd = services.GetRequiredService<JobHistoryDetails>();

            jbhd.ShowDialog();

            #endregion
        }

        private void cmsF4_Click(object sender, EventArgs e)
        {
            #region cms F4 Click

            Attendance_Details att = services.GetRequiredService<Attendance_Details>();

            att.ShowDialog();

            #endregion
        }

        private void cmsF5_Click(object sender, EventArgs e)
        {
            #region cms F5 Click

            Leave_Details leave = services.GetRequiredService<Leave_Details>();

            leave.ShowDialog();

            #endregion
        }

        private void cmsF6_Click(object sender, EventArgs e)
        {
            #region cms F6 Click

            Payment_Details pay = services.GetRequiredService<Payment_Details>();

            pay.ShowDialog();

            #endregion
        }

        private void cmsF8_Click(object sender, EventArgs e)
        {
            #region cms F8 Click

            Users user = services.GetRequiredService<Users>();

            user.ShowDialog();

            #endregion
        }

        private void cmsFex_Click(object sender, EventArgs e)
        {
            #region cms Fex Click

            System.Diagnostics.Process.Start("excel.exe");

            #endregion
        }

        private void cmsFIn_Click(object sender, EventArgs e)
        {
            #region cms FIn Click

            System.Diagnostics.Process.Start("www.google.lk");

            #endregion
        }

        private void cmsback_Click(object sender, EventArgs e)
        {
            #region cmsback Click

            var result = services.GetRequiredService<BackupDatabaseService>().Execute(new(@"E:\BackupSqlDataBase"));

            MessageBox.Show(result.Message);

            #endregion
        }

        private void cmsF7_Click(object sender, EventArgs e)
        {
            #region cms F7 Click

            Application.Exit();

            #endregion
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            #region timer1 Tick

            try
            {
                setWebTotals();
                // lbldatetime.Text = DateTime.Now.ToLongTimeString();
            }
            catch (System.IO.IOException exp)
            {
                MessageBox.Show(exp.ToString());
            }

            #endregion
        }

        //private void CenterControlInParent(Control ctrlToCenter)
        //{
        //    //ctrlToCenter.Left = (ctrlToCenter.Parent.Width - ctrlToCenter.Width)/4;
        //    ctrlToCenter.Top = (ctrlToCenter.Parent.Height - ctrlToCenter.Height)/2;
        //}
        private void ShortCutMenu_SizeChanged(object sender, EventArgs e)
        {
        }
    }
}
