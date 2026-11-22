namespace HumanResourceManagementSystem
{
    partial class Payment_Details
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

            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(
                typeof(Payment_Details));

            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtapp = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txttot = new System.Windows.Forms.TextBox();
            this.txtincentive = new System.Windows.Forms.TextBox();
            this.txtbasic = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.cmemp = new System.Windows.Forms.ComboBox();
            this.txtpayid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnfind = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtfind = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.txtempname = new System.Windows.Forms.TextBox();
            this.btncheck = new System.Windows.Forms.Button();
            this.header1 = new HumanResourceManagementSystem.UserControls.Header();
            this.txtdesig = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();

            this.groupBox1.SuspendLayout();

            this.groupBox3.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();

            this.SuspendLayout();

            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtdesig);
            this.groupBox1.Controls.Add(this.btncheck);
            this.groupBox1.Controls.Add(this.txtempname);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtapp);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txttot);
            this.groupBox1.Controls.Add(this.txtincentive);
            this.groupBox1.Controls.Add(this.txtbasic);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.cmemp);
            this.groupBox1.Controls.Add(this.txtpayid);
            this.groupBox1.Controls.Add(this.label1);

            this.groupBox1.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 51);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(570, 230);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;

            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(351, 81);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 17);
            this.label8.TabIndex = 17;
            this.label8.Text = "Appraisal";

            // 
            // txtapp
            // 
            this.txtapp.Location = new System.Drawing.Point(441, 75);
            this.txtapp.Name = "txtapp";
            this.txtapp.Size = new System.Drawing.Size(126, 23);
            this.txtapp.TabIndex = 5;
            this.txtapp.TextChanged += new System.EventHandler(this.txtapp_TextChanged);

            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(351, 108);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 17);
            this.label6.TabIndex = 15;
            this.label6.Text = "Total Salary";

            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(2, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 17);
            this.label5.TabIndex = 14;
            this.label5.Text = "Basic Salary";

            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(351, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Incenitives";

            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = "Salary Date";

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Employee ID";

            // 
            // txttot
            // 
            this.txttot.Enabled = false;
            this.txttot.Location = new System.Drawing.Point(441, 102);
            this.txttot.Name = "txttot";
            this.txttot.Size = new System.Drawing.Size(126, 23);
            this.txttot.TabIndex = 6;

            // 
            // txtincentive
            // 
            this.txtincentive.Location = new System.Drawing.Point(441, 48);
            this.txtincentive.Name = "txtincentive";
            this.txtincentive.Size = new System.Drawing.Size(126, 23);
            this.txtincentive.TabIndex = 4;
            this.txtincentive.TextChanged += new System.EventHandler(this.txtincentive_TextChanged);

            // 
            // txtbasic
            // 
            this.txtbasic.Location = new System.Drawing.Point(120, 161);
            this.txtbasic.Name = "txtbasic";
            this.txtbasic.Size = new System.Drawing.Size(180, 23);
            this.txtbasic.TabIndex = 3;
            this.txtbasic.TextChanged += new System.EventHandler(this.txtbasic_TextChanged);

            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd-MM-yyyy";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(120, 132);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(180, 23);
            this.dateTimePicker1.TabIndex = 2;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);

            // 
            // cmemp
            // 
            this.cmemp.FormattingEnabled = true;
            this.cmemp.Location = new System.Drawing.Point(120, 49);
            this.cmemp.Name = "cmemp";
            this.cmemp.Size = new System.Drawing.Size(180, 24);
            this.cmemp.TabIndex = 1;

            // 
            // txtpayid
            // 
            this.txtpayid.Location = new System.Drawing.Point(120, 21);
            this.txtpayid.Name = "txtpayid";
            this.txtpayid.Size = new System.Drawing.Size(180, 23);
            this.txtpayid.TabIndex = 0;

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 17);
            this.label1.TabIndex = 4;
            this.label1.Text = "Payment ID";

            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Silver;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Location = new System.Drawing.Point(601, 78);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(81, 32);
            this.btnadd.TabIndex = 0;
            this.btnadd.Text = "ADD";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);

            // 
            // btnfind
            // 
            this.btnfind.BackColor = System.Drawing.Color.Silver;
            this.btnfind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnfind.Location = new System.Drawing.Point(601, 121);
            this.btnfind.Name = "btnfind";
            this.btnfind.Size = new System.Drawing.Size(81, 32);
            this.btnfind.TabIndex = 1;
            this.btnfind.Text = "FIND";
            this.btnfind.UseVisualStyleBackColor = false;
            this.btnfind.Click += new System.EventHandler(this.btnfind_Click);

            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Silver;
            this.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdate.Location = new System.Drawing.Point(601, 164);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(81, 32);
            this.btnupdate.TabIndex = 2;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);

            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Silver;
            this.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndelete.Location = new System.Drawing.Point(601, 207);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(81, 32);
            this.btndelete.TabIndex = 3;
            this.btndelete.Text = "DELETE";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);

            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.Silver;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclear.Location = new System.Drawing.Point(601, 250);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(81, 32);
            this.btnclear.TabIndex = 4;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);

            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Silver;
            this.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclose.Location = new System.Drawing.Point(601, 293);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(81, 32);
            this.btnclose.TabIndex = 5;
            this.btnclose.Text = "CLOSE";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);

            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(591, 54);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(103, 283);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "OPTION";

            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtfind);
            this.groupBox3.Controls.Add(this.dataGridView1);

            this.groupBox3.Location = new System.Drawing.Point(12, 287);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(570, 177);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;

            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(17, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 17);
            this.label7.TabIndex = 17;
            this.label7.Text = "Find Payment ID";

            // 
            // txtfind
            // 
            this.txtfind.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.txtfind.Location = new System.Drawing.Point(134, 27);
            this.txtfind.Name = "txtfind";
            this.txtfind.Size = new System.Drawing.Size(166, 23);
            this.txtfind.TabIndex = 16;
            this.txtfind.TextChanged += new System.EventHandler(this.txtfind_TextChanged);

            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(18, 57);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(546, 113);
            this.dataGridView1.TabIndex = 0;

            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(2, 81);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 17);
            this.label9.TabIndex = 18;
            this.label9.Text = "Employee Name";

            // 
            // txtempname
            // 
            this.txtempname.Enabled = false;
            this.txtempname.Location = new System.Drawing.Point(120, 78);
            this.txtempname.Name = "txtempname";
            this.txtempname.Size = new System.Drawing.Size(180, 23);
            this.txtempname.TabIndex = 19;

            // 
            // btncheck
            // 
            this.btncheck.Location = new System.Drawing.Point(306, 52);
            this.btncheck.Name = "btncheck";
            this.btncheck.Size = new System.Drawing.Size(39, 23);
            this.btncheck.TabIndex = 11;
            this.btncheck.Text = "CH";
            this.btncheck.UseVisualStyleBackColor = true;
            this.btncheck.Click += new System.EventHandler(this.btncheck_Click);

            // 
            // header1
            // 
            this.header1.BackColor = System.Drawing.Color.White;
            this.header1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("header1.BackgroundImage")));
            this.header1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.header1.Description = "";
            this.header1.Location = new System.Drawing.Point(0, 0);
            this.header1.Name = "header1";
            this.header1.Size = new System.Drawing.Size(697, 54);
            this.header1.TabIndex = 0;
            this.header1.Title = "Payment details";

            // 
            // txtdesig
            // 
            this.txtdesig.Location = new System.Drawing.Point(120, 105);
            this.txtdesig.Name = "txtdesig";
            this.txtdesig.Size = new System.Drawing.Size(180, 23);
            this.txtdesig.TabIndex = 20;

            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(2, 108);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 17);
            this.label10.TabIndex = 21;
            this.label10.Text = "Designation";

            // 
            // Payment_Details
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(697, 466);

            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnfind);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.header1);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.groupBox2);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Payment_Details";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Payment_Details";
            this.Load += new System.EventHandler(this.Payment_Details_Load);

            this.groupBox1.ResumeLayout(false);

            this.groupBox1.PerformLayout();

            this.groupBox3.ResumeLayout(false);

            this.groupBox3.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();

            this.ResumeLayout(false);

            #endregion
        }

        #endregion
        private HumanResourceManagementSystem.UserControls.Header header1;

        private System.Windows.Forms.GroupBox groupBox1;

        private System.Windows.Forms.Label label6;

        private System.Windows.Forms.Label label5;

        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.Label label2;

        private System.Windows.Forms.TextBox txttot;

        private System.Windows.Forms.TextBox txtincentive;

        private System.Windows.Forms.TextBox txtbasic;

        private System.Windows.Forms.DateTimePicker dateTimePicker1;

        private System.Windows.Forms.ComboBox cmemp;

        private System.Windows.Forms.TextBox txtpayid;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Button btnadd;

        private System.Windows.Forms.Button btnfind;

        private System.Windows.Forms.Button btnupdate;

        private System.Windows.Forms.Button btndelete;

        private System.Windows.Forms.Button btnclear;

        private System.Windows.Forms.Button btnclose;

        private System.Windows.Forms.GroupBox groupBox2;

        private System.Windows.Forms.GroupBox groupBox3;

        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.Label label7;

        private System.Windows.Forms.TextBox txtfind;

        private System.Windows.Forms.Label label8;

        private System.Windows.Forms.TextBox txtapp;

        private System.Windows.Forms.TextBox txtempname;

        private System.Windows.Forms.Label label9;

        private System.Windows.Forms.Button btncheck;

        private System.Windows.Forms.Label label10;

        private System.Windows.Forms.TextBox txtdesig;
    }
}
