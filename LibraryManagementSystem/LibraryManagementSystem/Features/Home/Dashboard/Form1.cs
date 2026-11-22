using LibraryManagementSystem.Shared.ActivityLogReads;
using Microsoft.Extensions.DependencyInjection;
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
    public partial class Form1 : Form
    {
        public Form1() : this(Shared.AppServices.Provider)
        {
        }

        public Form1(IServiceProvider services)
        {
            #region Initialize Form1

            logs = services.GetRequiredService<LibraryManagementSystem.Shared.ActivityLogReads.ActivityLogReadsGetActivityLogsReportService>();

            InitializeComponent();

            #endregion
        }

        //public void enabled_menu()
        //{
        //    ts_login.Text = "Logout";
        //    ts_books.Enabled = true;
        //    ts_transaction.Enabled = true;
        //    ts_borrower.Enabled = true;
        //    ts_categories.Enabled = true;
        //    ts_users.Enabled = true;
        //    ts_reports.Enabled = true;
        //    ts_logs.Enabled = true;
        //    ts_login.Image = Properties.Resources.unlock;
        //}
        //public void disabled_menu()
        //{
        //    ts_login.Text = "Login";
        //    ts_books.Enabled = false;
        //    ts_transaction.Enabled = false;
        //    ts_borrower.Enabled = false;
        //    ts_categories.Enabled = false;
        //    ts_users.Enabled = false;
        //    ts_reports.Enabled = false;
        //    ts_logs.Enabled = false;
        //    ts_login.Image = Properties.Resources._lock;
        //}
        private readonly LibraryManagementSystem.Shared.ActivityLogReads.ActivityLogReadsGetActivityLogsReportService logs;

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Prepare result

            var result = logs.GetActivityLogsReport(new());

            #endregion

            #region Process conditional steps

            if (!result.IsSuccess)
                MessageBox.Show(result.Message);
            else
            {
                try
                {
                    var document = new DesktopMigration.Reporting.ReportDocument();

                    document.Load(System.IO.Path.Combine(AppContext.BaseDirectory, "report", "LogsReport.rpt"));

                    document.SetDataSource(result.Data.Table);

                    crystalReportViewer1.ReportSource = document;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            #endregion

            #region Start

            timer1.Start();

            #endregion
        }

        private void ts_books_Click(object sender, EventArgs e)
        {
        }

        private void ts_BorrowItem_Click(object sender, EventArgs e)
        {
        }

        private void ts_returnItem_Click(object sender, EventArgs e)
        {
        }

        private void ts_overdueItem_Click(object sender, EventArgs e)
        {
        }

        private void ts_borrower_Click(object sender, EventArgs e)
        {
        }

        private void ts_categories_Click(object sender, EventArgs e)
        {
        }

        private void ts_users_Click(object sender, EventArgs e)
        {
        }

        private void ts_reports_Click(object sender, EventArgs e)
        {
        }

        private void ts_logs_Click(object sender, EventArgs e)
        {
        }

        private void ts_login_Click(object sender, EventArgs e)
        {
            #region ts login Click

            Form frm = new frmLogin(this);

            #endregion
            //if (ts_login.Text == "Login")
            //{
            //    frm.ShowDialog();
            //}
            //else
            //{
            //    ts_login.Text = "Login";
            //    disabled_menu();
            //}
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            #region timer1 Tick

            DateTime time = DateTime.Today;

            lblTIme.Text = time.ToLongTimeString();

            lblDate.Text = time.ToShortDateString();

            #endregion
        }

        private void manageCategoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Categories Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmCategories>();

            frm.ShowDialog();

            #endregion
        }

        private void manageBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Books Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBooks>();

            frm.ShowDialog();

            #endregion
        }

        private void manageBorowersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Borowers Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBorrower>();

            frm.ShowDialog();

            #endregion
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region reports Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmReport>();

            frm.ShowDialog();

            #endregion
        }

        private void userLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region user Logs Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmLogs>();

            frm.ShowDialog();

            #endregion
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            #region btn Borrow Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBorrow>();

            frm.ShowDialog();

            #endregion
        }

        private void button3_Click(object sender, EventArgs e)
        {
            #region button3 Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmReturned>();

            frm.ShowDialog();

            #endregion
        }

        private void button2_Click(object sender, EventArgs e)
        {
            #region button2 Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmOverdue>();

            frm.ShowDialog();

            #endregion
        }

        private void button4_Click(object sender, EventArgs e)
        {
            #region button4 Click

            Form frm = new frm_login();

            frm.Show();

            this.Close();

            #endregion
        }

        private void manageUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Users Tool Strip Menu Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmUser>();

            frm.ShowDialog();

            #endregion
        }
    }
}
