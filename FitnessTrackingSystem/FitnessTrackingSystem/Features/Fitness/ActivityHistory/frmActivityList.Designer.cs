namespace FitnessTrackingApp
{
    partial class frmActivityList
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colActivityDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActivityName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetric1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetric2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetric3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaloriesBurned = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();

            this.panel1.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();

            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.label1);

            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 100);
            this.panel1.TabIndex = 3;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Goal: ";
            //
            // textBox1
            //
            this.textBox1.Location = new System.Drawing.Point(220, 21);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(120, 20);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // textBox2
            //
            this.textBox2.Location = new System.Drawing.Point(220, 47);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(120, 20);
            this.textBox2.TabIndex = 3;
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Calories Burned:";
            //
            // label3
            //
            this.label3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label3.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(0, 413);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(800, 37);
            this.label3.TabIndex = 5;
            this.label3.Text = "label3";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dataGridView1
            //
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dataGridView1.Columns.AddRange(
                new System.Windows.Forms.DataGridViewColumn[] {
            this.colActivityDate,
            this.colActivityName,
            this.colMetric1,
            this.colMetric2,
            this.colMetric3,
            this.colCaloriesBurned});

            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 100);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(800, 313);
            this.dataGridView1.TabIndex = 6;
            //
            //
            // colActivityDate
            //
            this.colActivityDate.DataPropertyName = "ActivityDate";
            this.colActivityDate.HeaderText = "Activity Date";
            this.colActivityDate.Name = "colActivityDate";
            this.colActivityDate.ReadOnly = true;
            //
            // colActivityName
            //
            this.colActivityName.DataPropertyName = "ActivityName";
            this.colActivityName.HeaderText = "Activity Name";
            this.colActivityName.Name = "colActivityName";
            this.colActivityName.ReadOnly = true;
            //
            // colMetric1
            //
            this.colMetric1.DataPropertyName = "Metric1";
            this.colMetric1.HeaderText = "MET";
            this.colMetric1.Name = "colMetric1";
            this.colMetric1.ReadOnly = true;
            //
            // colMetric2
            //
            this.colMetric2.DataPropertyName = "Metric2";
            this.colMetric2.HeaderText = "Activity Metric";
            this.colMetric2.Name = "colMetric2";
            this.colMetric2.ReadOnly = true;
            //
            // colMetric3
            //
            this.colMetric3.DataPropertyName = "Metric3";
            this.colMetric3.HeaderText = "Duration (min)";
            this.colMetric3.Name = "colMetric3";
            this.colMetric3.ReadOnly = true;
            //
            // colCaloriesBurned
            //
            this.colCaloriesBurned.DataPropertyName = "CaloriesBurned";
            this.colCaloriesBurned.HeaderText = "Calories Burned";
            this.colCaloriesBurned.Name = "colCaloriesBurned";
            this.colCaloriesBurned.ReadOnly = true;
            //
            // button1
            //
            this.button1.Location = new System.Drawing.Point(608, 40);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(165, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Delete All Activity History";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // frmActivityList
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);

            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);

            this.Name = "frmActivityList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Activity List";

            this.panel1.ResumeLayout(false);

            this.panel1.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();

            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;

        private System.Windows.Forms.TextBox textBox2;

        private System.Windows.Forms.Label label2;

        private System.Windows.Forms.TextBox textBox1;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityDate;

        private System.Windows.Forms.DataGridViewTextBoxColumn colActivityName;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMetric1;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMetric2;

        private System.Windows.Forms.DataGridViewTextBoxColumn colMetric3;

        private System.Windows.Forms.DataGridViewTextBoxColumn colCaloriesBurned;

        private System.Windows.Forms.Button button1;
    }
}
