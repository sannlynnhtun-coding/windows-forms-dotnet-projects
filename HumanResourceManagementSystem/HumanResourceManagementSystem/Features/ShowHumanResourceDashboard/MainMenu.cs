using Microsoft.Extensions.DependencyInjection;
using HumanResourceManagementSystem.Shared;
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
    public partial class MainMenu : Form
    {
        public MainMenu() : this(AppServices.Provider)
        {
        }

        public MainMenu(IServiceProvider services)
        {
            #region Initialize Main Menu

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private readonly IServiceProvider services;

        public static MainMenu publicMDIParent;

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Prepare operation data

            ShortCutMenu sForm = services.GetRequiredService<ShortCutMenu>();

            #endregion

            #region Apply operation changes

            sForm.MdiParent = this;

            sForm.Show();

            //try
            //{
            //    setWebTotals();
            //   // lbldatetime.Text = DateTime.Now.ToLongTimeString();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
            publicMDIParent = this;

            #endregion
        }

        //public void setWebTotals()
        //{
        //    wbInformation.Navigate("");
        //    cls.setWebInfo_Remove();
        //    cls.setWebInfo_Create();
        //    wbInformation.Navigate(Path.GetTempPath().ToString() + @"hrmsinfo.htm");
        //}
        private void panelBOTTOM_Paint(object sender, PaintEventArgs e)
        {
        }

        private void picBOTTOM_LEFT_Click(object sender, EventArgs e)
        {
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region exit Tool Strip Menu Item Click

            Application.Exit();

            #endregion
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            #region timer1 Tick

            try
            {
                refreshToolStripMenuItem.Enabled = true;
                //setWebTotals();
            }
            catch (Exception ex)
            {
                ex.ToString();
            }

            #endregion
            //lbltime.Text = DateTime.Now.ToLongTimeString();
            //lbldate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region refresh Tool Strip Menu Item Click

            try
            {
                //setWebTotals();
                refreshToolStripMenuItem.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            #endregion
        }

        private void employeeDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region employee Detail Tool Strip Menu Item Click

            Emp_RPT emprpt = services.GetRequiredService<Emp_RPT>();

            emprpt.ShowDialog();

            #endregion
        }

        private void salaryReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region salary Report Tool Strip Menu Item Click

            Pay_RPT par = services.GetRequiredService<Pay_RPT>();

            par.ShowDialog();

            #endregion
        }
    }
}
