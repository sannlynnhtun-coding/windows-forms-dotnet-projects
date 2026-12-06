namespace FitnessTrackingApp
{
    partial class frmActivity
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
            this.btnRecordActivity = new System.Windows.Forms.Button();
            this.lblMetric2 = new System.Windows.Forms.Label();
            this.txtMetric2 = new System.Windows.Forms.TextBox();
            this.lblMetric3 = new System.Windows.Forms.Label();
            this.txtMetric3 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.groupActivity = new System.Windows.Forms.GroupBox();
            this.rbWalking = new System.Windows.Forms.RadioButton();
            this.rbRunning = new System.Windows.Forms.RadioButton();
            this.rbSwimming = new System.Windows.Forms.RadioButton();
            this.rbDancing = new System.Windows.Forms.RadioButton();
            this.rbRopeJump = new System.Windows.Forms.RadioButton();
            this.rbBicycling = new System.Windows.Forms.RadioButton();
            this.groupIntensity = new System.Windows.Forms.GroupBox();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.rbModerate = new System.Windows.Forms.RadioButton();
            this.rbIntense = new System.Windows.Forms.RadioButton();

            this.groupActivity.SuspendLayout();

            this.groupIntensity.SuspendLayout();

            this.SuspendLayout();
            //
            // btnRecordActivity
            //
            this.btnRecordActivity.Location = new System.Drawing.Point(162, 276);
            this.btnRecordActivity.Name = "btnRecordActivity";
            this.btnRecordActivity.Size = new System.Drawing.Size(153, 23);
            this.btnRecordActivity.TabIndex = 2;
            this.btnRecordActivity.Text = "&Save";
            this.btnRecordActivity.UseVisualStyleBackColor = true;
            this.btnRecordActivity.Click += new System.EventHandler(this.btnRecordActivity_Click);
            //
            // lblMetric2
            //
            this.lblMetric2.AutoSize = true;
            this.lblMetric2.Location = new System.Drawing.Point(91, 198);
            this.lblMetric2.Name = "lblMetric2";
            this.lblMetric2.Size = new System.Drawing.Size(46, 13);
            this.lblMetric2.TabIndex = 6;
            this.lblMetric2.Text = "Walking";
            //
            // txtMetric2
            //
            this.txtMetric2.Location = new System.Drawing.Point(162, 195);
            this.txtMetric2.Name = "txtMetric2";
            this.txtMetric2.Size = new System.Drawing.Size(153, 20);
            this.txtMetric2.TabIndex = 5;
            //
            // lblMetric3
            //
            this.lblMetric3.AutoSize = true;
            this.lblMetric3.Location = new System.Drawing.Point(88, 235);
            this.lblMetric3.Name = "lblMetric3";
            this.lblMetric3.Size = new System.Drawing.Size(64, 13);
            this.lblMetric3.TabIndex = 8;
            this.lblMetric3.Text = "Time Taken";
            //
            // txtMetric3
            //
            this.txtMetric3.Location = new System.Drawing.Point(162, 232);
            this.txtMetric3.Name = "txtMetric3";
            this.txtMetric3.Size = new System.Drawing.Size(153, 20);
            this.txtMetric3.TabIndex = 7;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(321, 235);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "min";
            //
            // lblUnit
            //
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(321, 198);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(32, 13);
            this.lblUnit.TabIndex = 11;
            this.lblUnit.Text = "steps";
            //
            // groupActivity
            //
            this.groupActivity.Controls.Add(this.rbBicycling);
            this.groupActivity.Controls.Add(this.rbRunning);
            this.groupActivity.Controls.Add(this.rbWalking);
            this.groupActivity.Controls.Add(this.rbSwimming);
            this.groupActivity.Controls.Add(this.rbDancing);
            this.groupActivity.Controls.Add(this.rbRopeJump);

            this.groupActivity.Location = new System.Drawing.Point(12, 12);
            this.groupActivity.Name = "groupActivity";
            this.groupActivity.Size = new System.Drawing.Size(479, 75);
            this.groupActivity.TabIndex = 0;
            this.groupActivity.TabStop = false;
            this.groupActivity.Text = "Choose Activity";
            //
            // rbWalking
            //
            this.rbWalking.Location = new System.Drawing.Point(6, 31);
            this.rbWalking.Name = "rbWalking";
            this.rbWalking.Size = new System.Drawing.Size(70, 24);
            this.rbWalking.TabIndex = 0;
            this.rbWalking.Text = "Walking";
            //
            // rbRunning
            //
            this.rbRunning.Location = new System.Drawing.Point(82, 31);
            this.rbRunning.Name = "rbRunning";
            this.rbRunning.Size = new System.Drawing.Size(65, 24);
            this.rbRunning.TabIndex = 1;
            this.rbRunning.Text = "Running";
            //
            // rbSwimming
            //
            this.rbSwimming.Location = new System.Drawing.Point(153, 31);
            this.rbSwimming.Name = "rbSwimming";
            this.rbSwimming.Size = new System.Drawing.Size(76, 24);
            this.rbSwimming.TabIndex = 2;
            this.rbSwimming.Text = "Swimming";
            //
            // rbDancing
            //
            this.rbDancing.Location = new System.Drawing.Point(235, 31);
            this.rbDancing.Name = "rbDancing";
            this.rbDancing.Size = new System.Drawing.Size(68, 24);
            this.rbDancing.TabIndex = 3;
            this.rbDancing.Text = "Dancing";
            //
            // rbRopeJump
            //
            this.rbRopeJump.Location = new System.Drawing.Point(309, 31);
            this.rbRopeJump.Name = "rbRopeJump";
            this.rbRopeJump.Size = new System.Drawing.Size(80, 24);
            this.rbRopeJump.TabIndex = 4;
            this.rbRopeJump.Text = "Rope Jump";
            //
            // rbBicycling
            //
            this.rbBicycling.Location = new System.Drawing.Point(395, 31);
            this.rbBicycling.Name = "rbBicycling";
            this.rbBicycling.Size = new System.Drawing.Size(75, 24);
            this.rbBicycling.TabIndex = 5;
            this.rbBicycling.Text = "Bicycling";
            //
            // groupIntensity
            //
            this.groupIntensity.Controls.Add(this.rbIntense);
            this.groupIntensity.Controls.Add(this.rbNormal);
            this.groupIntensity.Controls.Add(this.rbModerate);

            this.groupIntensity.Location = new System.Drawing.Point(12, 93);
            this.groupIntensity.Name = "groupIntensity";
            this.groupIntensity.Size = new System.Drawing.Size(479, 76);
            this.groupIntensity.TabIndex = 0;
            this.groupIntensity.TabStop = false;
            this.groupIntensity.Text = "Choose Intensity";
            //
            // rbNormal
            //
            this.rbNormal.Location = new System.Drawing.Point(121, 30);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(70, 24);
            this.rbNormal.TabIndex = 0;
            this.rbNormal.Text = "Normal";
            //
            // rbModerate
            //
            this.rbModerate.Location = new System.Drawing.Point(197, 30);
            this.rbModerate.Name = "rbModerate";
            this.rbModerate.Size = new System.Drawing.Size(74, 24);
            this.rbModerate.TabIndex = 1;
            this.rbModerate.Text = "Moderate";
            //
            // rbIntense
            //
            this.rbIntense.Location = new System.Drawing.Point(277, 30);
            this.rbIntense.Name = "rbIntense";
            this.rbIntense.Size = new System.Drawing.Size(67, 24);
            this.rbIntense.TabIndex = 2;
            this.rbIntense.Text = "Intense";
            //
            // frmActivity
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 333);

            this.Controls.Add(this.lblUnit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblMetric3);
            this.Controls.Add(this.txtMetric3);
            this.Controls.Add(this.lblMetric2);
            this.Controls.Add(this.groupIntensity);
            this.Controls.Add(this.txtMetric2);
            this.Controls.Add(this.btnRecordActivity);
            this.Controls.Add(this.groupActivity);

            this.Name = "frmActivity";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Record Activity";

            this.groupActivity.ResumeLayout(false);

            this.groupIntensity.ResumeLayout(false);

            this.ResumeLayout(false);

            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnRecordActivity;

        private System.Windows.Forms.Label lblMetric2;

        private System.Windows.Forms.TextBox txtMetric2;

        private System.Windows.Forms.Label lblMetric3;

        private System.Windows.Forms.TextBox txtMetric3;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Label lblUnit;

        private System.Windows.Forms.GroupBox groupActivity;

        private System.Windows.Forms.RadioButton rbWalking;

        private System.Windows.Forms.RadioButton rbRunning;

        private System.Windows.Forms.RadioButton rbSwimming;

        private System.Windows.Forms.RadioButton rbDancing;

        private System.Windows.Forms.RadioButton rbRopeJump;

        private System.Windows.Forms.RadioButton rbBicycling;

        private System.Windows.Forms.GroupBox groupIntensity;

        private System.Windows.Forms.RadioButton rbNormal;

        private System.Windows.Forms.RadioButton rbModerate;

        private System.Windows.Forms.RadioButton rbIntense;

    }
}
