using Microsoft.Extensions.DependencyInjection;
using EnrollmentSystem.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnrollmentSystem
{
    public partial class Form1 : Form
    {
        private readonly IServiceProvider services;

        public Form1() : this(AppServices.Provider)
        {
        }

        public Form1(IServiceProvider services)
        {
            #region Initialize Form1

            this.services = services;

            InitializeComponent();

            #endregion
        }

        public void closeForm()
        {
            #region Close Form

            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            #endregion
        }

        public void enabled_menu()
        {
            #region enabled menu

            ts_Enrollment.Enabled = true;

            ts_Maintenance.Enabled = true;

            ts_students.Enabled = true;

            ts_Subject.Enabled = true;

            ts_User.Enabled = true;

            ts_Reports.Enabled = true;

            ts_Login.Text = "Logout";

            #endregion
        }

        public void disabled_menu()
        {
            #region disabled menu

            ts_Enrollment.Enabled = false;

            ts_Maintenance.Enabled = false;

            ts_students.Enabled = false;

            ts_Subject.Enabled = false;

            ts_User.Enabled = false;

            ts_Reports.Enabled = false;

            #endregion
        }

        public void showForm(Form frm)
        {
            #region Apply operation changes

            closeForm();

            this.IsMdiContainer = true;

            frm.MdiParent = this;

            frm.Show();

            #endregion
        }

        private void registerNewStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region register New Students Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmAddStudent>();

            showForm(frm);

            #endregion
        }

        private void listOfStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region list Of Students Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmListofStudents>();

            showForm(frm);

            #endregion
        }

        private void enrollmentFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region enrollment Form Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmEnrollStudents>();

            showForm(frm);

            #endregion
        }

        private void listOfEnrolledStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region list Of Enrolled Students Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmEnrolledStudents>();

            showForm(frm);

            #endregion
        }

        private void registerNewSubjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region register New Subjects Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmSubjects>();

            showForm(frm);

            #endregion
        }

        private void listOfSubjectsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region list Of Subjects Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmListofSubject>();

            showForm(frm);

            #endregion
        }

        private void manageAcademicYearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Academic Year Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmSy>();

            showForm(frm);

            #endregion
        }

        private void manageGradeLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Grade Level Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmLevel>();

            showForm(frm);

            #endregion
        }

        private void manageSectionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region manage Sections Tool Strip Menu Item Click

            Form frm = services.GetRequiredService<frmSection>();

            showForm(frm);

            #endregion
        }

        private void ts_Reports_Click(object sender, EventArgs e)
        {
            #region ts Reports Click

            Form frm = services.GetRequiredService<frmReports>();

            showForm(frm);

            #endregion
        }

        private void ts_User_Click(object sender, EventArgs e)
        {
            #region ts User Click

            Form frm = services.GetRequiredService<frmUser>();

            showForm(frm);

            #endregion
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region exit Tool Strip Menu Item Click

            this.Close();

            #endregion
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            #region Form1 Load

            disabled_menu();

            #endregion
        }

        private void ts_Login_Click(object sender, EventArgs e)
        {
            #region ts Login Click

            if (ts_Login.Text == "Login")
            {
                Form frm = new frmLogin(this);

                frm.ShowDialog();
            }
            else
            {
                disabled_menu();

                ts_Login.Text = "Login";

                closeForm();
            }

            #endregion
        }
    }
}
