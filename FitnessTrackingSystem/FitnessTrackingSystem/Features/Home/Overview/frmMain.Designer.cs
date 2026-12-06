namespace FitnessTrackingApp
{
    partial class frmMain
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();

            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblCalories = new System.Windows.Forms.Label();
            this.mnuStrip = new System.Windows.Forms.MenuStrip();
            this.mainMenuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setGoalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.recordActivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblGoal = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chartCaloriesBurned = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCaloriesBurned2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblEmptyState = new System.Windows.Forms.Label();

            this.mnuStrip.SuspendLayout();

            this.panel1.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartCaloriesBurned)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)(this.chartCaloriesBurned2)).BeginInit();

            this.SuspendLayout();
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(24, 21);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(55, 13);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome ";
            //
            // lblCalories
            //
            this.lblCalories.AutoSize = true;
            this.lblCalories.Location = new System.Drawing.Point(24, 93);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(44, 13);
            this.lblCalories.TabIndex = 1;
            this.lblCalories.Text = "Calories";
            //
            // mnuStrip
            //
            this.mnuStrip.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
            this.mainMenuToolStripMenuItem,
            this.settingToolStripMenuItem});

            this.mnuStrip.Location = new System.Drawing.Point(0, 0);
            this.mnuStrip.Name = "mnuStrip";
            this.mnuStrip.Size = new System.Drawing.Size(910, 24);
            this.mnuStrip.TabIndex = 2;
            this.mnuStrip.Text = "menuStrip1";
            //
            // mainMenuToolStripMenuItem
            //
            this.mainMenuToolStripMenuItem.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
            this.setGoalToolStripMenuItem,
            this.recordActivityToolStripMenuItem,
            this.reportToolStripMenuItem});

            this.mainMenuToolStripMenuItem.Name = "mainMenuToolStripMenuItem";
            this.mainMenuToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.mainMenuToolStripMenuItem.Text = "Main Menu";
            //
            // setGoalToolStripMenuItem
            //
            this.setGoalToolStripMenuItem.Name = "setGoalToolStripMenuItem";
            this.setGoalToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.setGoalToolStripMenuItem.Text = "Set Goal";
            this.setGoalToolStripMenuItem.Click += new System.EventHandler(this.setGoalToolStripMenuItem_Click);
            //
            // recordActivityToolStripMenuItem
            //
            this.recordActivityToolStripMenuItem.Name = "recordActivityToolStripMenuItem";
            this.recordActivityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.recordActivityToolStripMenuItem.Text = "Record Activity";
            this.recordActivityToolStripMenuItem.Click += new System.EventHandler(
                this.recordActivityToolStripMenuItem_Click);
            //
            // reportToolStripMenuItem
            //
            this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
            this.reportToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.reportToolStripMenuItem.Text = "Report";
            this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
            //
            // settingToolStripMenuItem
            //
            this.settingToolStripMenuItem.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[] {
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});

            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.settingToolStripMenuItem.Text = "Setting";
            //
            // logoutToolStripMenuItem
            //
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            //
            // exitToolStripMenuItem
            //
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            //
            // lblGoal
            //
            this.lblGoal.AutoSize = true;
            this.lblGoal.Location = new System.Drawing.Point(24, 56);
            this.lblGoal.Name = "lblGoal";
            this.lblGoal.Size = new System.Drawing.Size(29, 13);
            this.lblGoal.TabIndex = 3;
            this.lblGoal.Text = "Goal";
            //
            // panel1
            //
            this.panel1.Controls.Add(this.lblWelcome);
            this.panel1.Controls.Add(this.lblGoal);
            this.panel1.Controls.Add(this.lblCalories);

            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(910, 127);
            this.panel1.TabIndex = 4;
            //
            // chartCaloriesBurned
            //
            chartArea1.Name = "ChartArea1";

            this.chartCaloriesBurned.ChartAreas.Add(chartArea1);

            this.chartCaloriesBurned.Dock = System.Windows.Forms.DockStyle.Left;

            legend1.Name = "Legend1";

            this.chartCaloriesBurned.Legends.Add(legend1);

            this.chartCaloriesBurned.Location = new System.Drawing.Point(0, 151);
            this.chartCaloriesBurned.Name = "chartCaloriesBurned";
            this.chartCaloriesBurned.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;

            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";

            this.chartCaloriesBurned.Series.Add(series1);

            this.chartCaloriesBurned.Size = new System.Drawing.Size(446, 357);
            this.chartCaloriesBurned.TabIndex = 5;
            this.chartCaloriesBurned.Text = "chart1";
            //
            // chartCaloriesBurned2
            //
            chartArea2.Name = "ChartArea1";

            this.chartCaloriesBurned2.ChartAreas.Add(chartArea2);

            this.chartCaloriesBurned2.Dock = System.Windows.Forms.DockStyle.Left;

            legend2.Name = "Legend1";

            this.chartCaloriesBurned2.Legends.Add(legend2);

            this.chartCaloriesBurned2.Location = new System.Drawing.Point(446, 151);
            this.chartCaloriesBurned2.Name = "chartCaloriesBurned2";
            this.chartCaloriesBurned2.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;

            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";

            this.chartCaloriesBurned2.Series.Add(series2);

            this.chartCaloriesBurned2.Size = new System.Drawing.Size(446, 357);
            this.chartCaloriesBurned2.TabIndex = 6;
            this.chartCaloriesBurned2.Text = "chart1";
            //
            // lblEmptyState
            //
            this.lblEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyState.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                11F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.lblEmptyState.Location = new System.Drawing.Point(892, 151);
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.Size = new System.Drawing.Size(18, 357);
            this.lblEmptyState.TabIndex = 7;
            this.lblEmptyState.Text = "No activities for this period yet. Record an activity to see progress.";
            this.lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyState.Visible = false;
            //
            // frmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(910, 508);

            this.Controls.Add(this.lblEmptyState);
            this.Controls.Add(this.chartCaloriesBurned2);
            this.Controls.Add(this.chartCaloriesBurned);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.mnuStrip);

            this.MainMenuStrip = this.mnuStrip;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Form";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);

            this.mnuStrip.ResumeLayout(false);

            this.mnuStrip.PerformLayout();

            this.panel1.ResumeLayout(false);

            this.panel1.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.chartCaloriesBurned)).EndInit();

            ((System.ComponentModel.ISupportInitialize)(this.chartCaloriesBurned2)).EndInit();

            this.ResumeLayout(false);

            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;

        private System.Windows.Forms.Label lblCalories;

        private System.Windows.Forms.MenuStrip mnuStrip;

        private System.Windows.Forms.ToolStripMenuItem mainMenuToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem setGoalToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem recordActivityToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;

        private System.Windows.Forms.Label lblGoal;

        private System.Windows.Forms.Panel panel1;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartCaloriesBurned;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartCaloriesBurned2;

        private System.Windows.Forms.Label lblEmptyState;
    }
}
