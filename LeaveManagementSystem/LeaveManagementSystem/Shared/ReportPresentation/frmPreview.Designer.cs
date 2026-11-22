namespace LeaveManagementSystem
{
    partial class frmPreview
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name = "disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            #region Process conditional steps

            if (disposing && (components != null))
            {
                components.Dispose();
            }

            #endregion

            #region Dispose base

            base.Dispose(disposing);

            #endregion
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            #region Initialize form controls and layout

            this.crystalReportViewer1 = new DesktopMigration.Reporting.ReportViewer();

            this.SuspendLayout();

            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(797, 600);
            this.crystalReportViewer1.TabIndex = 0;

            // 
            // frmPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 600);

            this.Controls.Add(this.crystalReportViewer1);

            this.Name = "frmPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preview";
            this.Load += new System.EventHandler(this.frmPreview_Load);

            this.ResumeLayout(false);

            #endregion
        }

        #endregion
        private DesktopMigration.Reporting.ReportViewer crystalReportViewer1;
    }
}
