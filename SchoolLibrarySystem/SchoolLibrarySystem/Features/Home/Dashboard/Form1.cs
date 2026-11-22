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

namespace SchoolLibrarySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            #region Initialize Form1

            InitializeComponent();

            #endregion
        }

        public void enabled_menu()
        {
            #region enabled menu

            ts_login.Text = "Logout";

            ts_books.Enabled = true;

            ts_transaction.Enabled = true;

            ts_borrower.Enabled = true;

            ts_categories.Enabled = true;

            ts_users.Enabled = true;

            ts_reports.Enabled = true;

            ts_logs.Enabled = true;

            ts_login.Image = Properties.Resources.unlock;

            #endregion
        }

        public void disabled_menu()
        {
            #region disabled menu

            ts_login.Text = "Login";

            ts_books.Enabled = false;

            ts_transaction.Enabled = false;

            ts_borrower.Enabled = false;

            ts_categories.Enabled = false;

            ts_users.Enabled = false;

            ts_reports.Enabled = false;

            ts_logs.Enabled = false;

            ts_login.Image = Properties.Resources._lock;

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Form1 Load

            disabled_menu();

            #endregion
        }

        private void ts_books_Click(object sender, EventArgs e)
        {
            #region ts books Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBooks>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_BorrowItem_Click(object sender, EventArgs e)
        {
            #region ts Borrow Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBorrow>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_returnItem_Click(object sender, EventArgs e)
        {
            #region ts return Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmReturned>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_overdueItem_Click(object sender, EventArgs e)
        {
            #region ts overdue Item Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmOverdue>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_borrower_Click(object sender, EventArgs e)
        {
            #region ts borrower Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmBorrower>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_categories_Click(object sender, EventArgs e)
        {
            #region ts categories Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmCategories>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_users_Click(object sender, EventArgs e)
        {
            #region ts users Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmUser>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_reports_Click(object sender, EventArgs e)
        {
            #region ts reports Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmReport>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_logs_Click(object sender, EventArgs e)
        {
            #region ts logs Click

            Form frm = Shared.AppServices.Provider.GetRequiredService<frmLogs>();

            frm.ShowDialog();

            #endregion
        }

        private void ts_login_Click(object sender, EventArgs e)
        {
            #region ts login Click

            Form frm = new frmLogin(this);

            if (ts_login.Text == "Login")
            {
                frm.ShowDialog();
            }
            else
            {
                ts_login.Text = "Login";

                disabled_menu();
            }

            #endregion
        }
    }
}
