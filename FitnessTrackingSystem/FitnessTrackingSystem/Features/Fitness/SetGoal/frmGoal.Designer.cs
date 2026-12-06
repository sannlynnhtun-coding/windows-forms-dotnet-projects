namespace FitnessTrackingApp
{
    partial class frmGoal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtGoal = new System.Windows.Forms.TextBox();
            this.btnSaveGoal = new System.Windows.Forms.Button();
            this.lblGoal = new System.Windows.Forms.Label();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.cboGoalPeriod = new System.Windows.Forms.ComboBox();

            this.SuspendLayout();
            //
            // cboGoalPeriod
            //
            this.cboGoalPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGoalPeriod.FormattingEnabled = true;
            this.cboGoalPeriod.Location = new System.Drawing.Point(194, 37);
            this.cboGoalPeriod.Name = "cboGoalPeriod";
            this.cboGoalPeriod.Size = new System.Drawing.Size(152, 21);
            this.cboGoalPeriod.TabIndex = 0;
            //
            // lblPeriod
            //
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(128, 40);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(37, 13);
            this.lblPeriod.TabIndex = 3;
            this.lblPeriod.Text = "Period";
            //
            // txtGoal
            //
            this.txtGoal.Location = new System.Drawing.Point(194, 76);
            this.txtGoal.Name = "txtGoal";
            this.txtGoal.Size = new System.Drawing.Size(152, 20);
            this.txtGoal.TabIndex = 1;
            //
            // btnSaveGoal
            //
            this.btnSaveGoal.Location = new System.Drawing.Point(271, 119);
            this.btnSaveGoal.Name = "btnSaveGoal";
            this.btnSaveGoal.Size = new System.Drawing.Size(75, 23);
            this.btnSaveGoal.TabIndex = 2;
            this.btnSaveGoal.Text = "Save";
            this.btnSaveGoal.UseVisualStyleBackColor = true;
            this.btnSaveGoal.Click += new System.EventHandler(this.btnSaveGoal_Click);
            //
            // lblGoal
            //
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new System.Drawing.Point(128, 79);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(63, 13);
            this.lblGoal.TabIndex = 2;
            this.lblGoal.Text = "Calorie Goal";
            //
            // frmGoal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(442, 190);

            this.Controls.Add(this.cboGoalPeriod);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.lblGoal);
            this.Controls.Add(this.btnSaveGoal);
            this.Controls.Add(this.txtGoal);

            this.Name = "frmGoal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Goal Form";

            this.ResumeLayout(false);

            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtGoal;

        private System.Windows.Forms.Button btnSaveGoal;

        private System.Windows.Forms.Label lblGoal;

        private System.Windows.Forms.Label lblPeriod;

        private System.Windows.Forms.ComboBox cboGoalPeriod;
    }
}
