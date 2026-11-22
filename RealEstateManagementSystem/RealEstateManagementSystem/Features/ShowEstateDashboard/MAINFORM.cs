using Microsoft.Extensions.DependencyInjection;
using RealEstateManagementSystem.Shared;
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
    public partial class MAINFORM : Form
    {
        private readonly IServiceProvider services;

        public MAINFORM() : this(AppServices.Provider)
        {
        }

        public MAINFORM(IServiceProvider services)
        {
            #region Initialize MAINFORM

            this.services = services;

            InitializeComponent();

            #endregion
        }

        private void Login()
        {
            #region Prepare operation data

            Login frm = services.GetRequiredService<Login>();

            #endregion

            #region Apply operation changes

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            #endregion
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region customer Tool Strip Menu Item Click

            CUSTOMER frm = services.GetRequiredService<CUSTOMER>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            #endregion
        }

        private void companyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region company Tool Strip Menu Item Click

            COMPANY frm = services.GetRequiredService<COMPANY>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            #endregion
        }

        private void plotSellToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region plot Sell Tool Strip Menu Item Click

            PLOTSELL frm = services.GetRequiredService<PLOTSELL>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void receiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region receipt Tool Strip Menu Item Click

            RECEIPT frm = services.GetRequiredService<RECEIPT>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void plotSellDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region plot Sell Detail Tool Strip Menu Item Click

            PLOTSELLDETAIL frm = services.GetRequiredService<PLOTSELLDETAIL>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.loadgrid();

            #endregion
        }

        private void receiptDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region receipt Detail Tool Strip Menu Item Click

            RECEIPTDETAIL frm = services.GetRequiredService<RECEIPTDETAIL>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.loadgrid();

            #endregion
        }

        private void ledgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region ledger Tool Strip Menu Item Click

            Ledger frm = services.GetRequiredService<Ledger>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.reset();

            #endregion
        }

        private void lblcompanypath_TextChanged(object sender, EventArgs e)
        {
        }

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region e XITTool Strip Menu Item Click

            DialogResult result1 = MessageBox.Show(
                "DO YOU WANT TO TAKE BACKUP?",
                "Account Management",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result1 == DialogResult.Yes)
            {
                frmBackup FRM = services.GetRequiredService<frmBackup>();

                FRM.MdiParent = this;

                FRM.lblpath.Text = lblcompanypath.Text;

                FRM.lblcompanyname.Text = lblcompanyname.Text;

                FRM.Show();
            }
            else
            {
                this.Close();
            }

            #endregion
        }

        private void itemMasterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region item Master Tool Strip Menu Item Click

            var screen = services.GetRequiredService<PRODUCTCREATION>();

            screen.MdiParent = this;

            screen.lblpath.Text = lblcompanypath.Text;

            screen.Show();

            screen.Reset();

            #endregion
        }

        private void salesInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region sales Invoice Tool Strip Menu Item Click

            SALESINVOICEcs frm = services.GetRequiredService<SALESINVOICEcs>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void quickReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region quick Receipt Tool Strip Menu Item Click

            RECEIPTIT frm = services.GetRequiredService<RECEIPTIT>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void purchaseInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region purchase Invoice Tool Strip Menu Item Click

            Purchase frm = services.GetRequiredService<Purchase>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void quickPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region quick Payment Tool Strip Menu Item Click

            PAYMENT frm = services.GetRequiredService<PAYMENT>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void stockReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region stock Report Tool Strip Menu Item Click

            STOCKcs frm = services.GetRequiredService<STOCKcs>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.loadgrid();

            #endregion
        }

        private void customerLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region customer Ledger Tool Strip Menu Item Click

            LEDGERAM frm = services.GetRequiredService<LEDGERAM>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            #endregion
        }

        private void callRecorderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            #region call Recorder Tool Strip Menu Item Click

            CALLRECORDER frm = services.GetRequiredService<CALLRECORDER>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.Reset();

            #endregion
        }

        private void callRecorderToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            #region call Recorder Tool Strip Menu Item1 Click

            CallRecorderReport frm = services.GetRequiredService<CallRecorderReport>();

            frm.MdiParent = this;

            frm.lblpath.Text = lblcompanypath.Text;

            frm.Show();

            frm.loadgrid();

            #endregion
        }

        private void reportToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
    }
}
