namespace HumanResourceManagementSystem
{
    partial class JobHistoryDetails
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
                typeof(JobHistoryDetails));

            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbfind = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbemp = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtjbtitle = new System.Windows.Forms.TextBox();
            this.datejbhresign = new System.Windows.Forms.DateTimePicker();
            this.datejbhjoing = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtjbhid = new System.Windows.Forms.TextBox();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnfind = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.GridView1 = new System.Windows.Forms.DataGridView();
            this.btnclear = new System.Windows.Forms.Button();
            this.btclose = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.header1 = new HumanResourceManagementSystem.UserControls.Header();
            this.label7 = new System.Windows.Forms.Label();
            this.txtcomment = new System.Windows.Forms.TextBox();

            this.groupBox1.SuspendLayout();

            this.groupBox2.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.GridView1)).BeginInit();

            this.SuspendLayout();

            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtcomment);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.cmbemp);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtjbtitle);
            this.groupBox1.Controls.Add(this.datejbhresign);
            this.groupBox1.Controls.Add(this.datejbhjoing);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtjbhid);

            this.groupBox1.Font = new System.Drawing.Font(
                "Microsoft Sans Serif",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 50);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(416, 342);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;

            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbfind);
            this.groupBox2.Controls.Add(this.label6);

            this.groupBox2.ForeColor = System.Drawing.Color.SteelBlue;
            this.groupBox2.Location = new System.Drawing.Point(129, 269);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(281, 70);
            this.groupBox2.TabIndex = 21;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "FIND";

            // 
            // cmbfind
            // 
            this.cmbfind.FormattingEnabled = true;
            this.cmbfind.Location = new System.Drawing.Point(99, 31);
            this.cmbfind.Name = "cmbfind";
            this.cmbfind.Size = new System.Drawing.Size(167, 24);
            this.cmbfind.TabIndex = 13;

            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 17);
            this.label6.TabIndex = 12;
            this.label6.Text = "Employee ID";

            // 
            // cmbemp
            // 
            this.cmbemp.FormattingEnabled = true;
            this.cmbemp.Location = new System.Drawing.Point(129, 50);
            this.cmbemp.Name = "cmbemp";
            this.cmbemp.Size = new System.Drawing.Size(200, 24);
            this.cmbemp.TabIndex = 12;

            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 17);
            this.label5.TabIndex = 11;
            this.label5.Text = "Job Title";

            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 17);
            this.label4.TabIndex = 10;
            this.label4.Text = "Resign Date";

            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 9;
            this.label3.Text = "Joing Date";

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 17);
            this.label2.TabIndex = 8;
            this.label2.Text = "Employee  ID";

            // 
            // txtjbtitle
            // 
            this.txtjbtitle.Location = new System.Drawing.Point(129, 144);
            this.txtjbtitle.Multiline = true;
            this.txtjbtitle.Name = "txtjbtitle";
            this.txtjbtitle.Size = new System.Drawing.Size(200, 63);
            this.txtjbtitle.TabIndex = 7;

            // 
            // datejbhresign
            // 
            this.datejbhresign.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datejbhresign.Location = new System.Drawing.Point(129, 113);
            this.datejbhresign.Name = "datejbhresign";
            this.datejbhresign.Size = new System.Drawing.Size(200, 23);
            this.datejbhresign.TabIndex = 6;

            // 
            // datejbhjoing
            // 
            this.datejbhjoing.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datejbhjoing.Location = new System.Drawing.Point(129, 82);
            this.datejbhjoing.Name = "datejbhjoing";
            this.datejbhjoing.Size = new System.Drawing.Size(200, 23);
            this.datejbhjoing.TabIndex = 5;

            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Job Profile  ID";

            // 
            // txtjbhid
            // 
            this.txtjbhid.Location = new System.Drawing.Point(129, 18);
            this.txtjbhid.Name = "txtjbhid";
            this.txtjbhid.Size = new System.Drawing.Size(200, 23);
            this.txtjbhid.TabIndex = 2;

            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.Silver;
            this.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnadd.Location = new System.Drawing.Point(539, 76);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(81, 34);
            this.btnadd.TabIndex = 1;
            this.btnadd.Text = "ADD";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);

            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Silver;
            this.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnupdate.Location = new System.Drawing.Point(539, 169);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(81, 34);
            this.btnupdate.TabIndex = 19;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);

            // 
            // btnfind
            // 
            this.btnfind.BackColor = System.Drawing.Color.Silver;
            this.btnfind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnfind.Location = new System.Drawing.Point(539, 123);
            this.btnfind.Name = "btnfind";
            this.btnfind.Size = new System.Drawing.Size(81, 34);
            this.btnfind.TabIndex = 20;
            this.btnfind.Text = "FIND";
            this.btnfind.UseVisualStyleBackColor = false;
            this.btnfind.Click += new System.EventHandler(this.btnfind_Click);

            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Silver;
            this.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndelete.Location = new System.Drawing.Point(539, 215);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(81, 34);
            this.btndelete.TabIndex = 21;
            this.btndelete.Text = "DELETE";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);

            // 
            // GridView1
            // 
            this.GridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView1.Location = new System.Drawing.Point(59, 398);
            this.GridView1.Name = "GridView1";
            this.GridView1.Size = new System.Drawing.Size(546, 115);
            this.GridView1.TabIndex = 22;

            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.Silver;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclear.Location = new System.Drawing.Point(539, 262);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(81, 34);
            this.btnclear.TabIndex = 23;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);

            // 
            // btclose
            // 
            this.btclose.BackColor = System.Drawing.Color.Silver;
            this.btclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btclose.Location = new System.Drawing.Point(539, 308);
            this.btclose.Name = "btclose";
            this.btclose.Size = new System.Drawing.Size(81, 34);
            this.btclose.TabIndex = 24;
            this.btclose.Text = "CLOSE";
            this.btclose.UseVisualStyleBackColor = false;
            this.btclose.Click += new System.EventHandler(this.btclose_Click);

            // 
            // groupBox3
            // 
            this.groupBox3.Font = new System.Drawing.Font(
                "Arial",
                8.25F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(520, 57);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(118, 299);
            this.groupBox3.TabIndex = 25;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "OPTION";

            // 
            // header1
            // 
            this.header1.BackColor = System.Drawing.Color.White;
            this.header1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("header1.BackgroundImage")));
            this.header1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.header1.Description = "";
            this.header1.Location = new System.Drawing.Point(0, 0);
            this.header1.Name = "header1";
            this.header1.Size = new System.Drawing.Size(672, 54);
            this.header1.TabIndex = 18;
            this.header1.Title = "Job Profile";

            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 237);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 17);
            this.label7.TabIndex = 23;
            this.label7.Text = "Comments";

            // 
            // txtcomment
            // 
            this.txtcomment.Location = new System.Drawing.Point(129, 214);
            this.txtcomment.Multiline = true;
            this.txtcomment.Name = "txtcomment";
            this.txtcomment.Size = new System.Drawing.Size(200, 52);
            this.txtcomment.TabIndex = 22;

            // 
            // JobHistoryDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(672, 515);

            this.Controls.Add(this.btclose);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.GridView1);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnfind);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.header1);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);

            this.Font = new System.Drawing.Font(
                "Arial",
                8.25F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "JobHistoryDetails";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.JobHistoryDetails_Load);

            this.groupBox1.ResumeLayout(false);

            this.groupBox1.PerformLayout();

            this.groupBox2.ResumeLayout(false);

            this.groupBox2.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.GridView1)).EndInit();

            this.ResumeLayout(false);

            #endregion
        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;

        private System.Windows.Forms.TextBox txtjbtitle;

        private System.Windows.Forms.DateTimePicker datejbhresign;

        private System.Windows.Forms.DateTimePicker datejbhjoing;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.TextBox txtjbhid;

        private System.Windows.Forms.Button btnadd;

        private System.Windows.Forms.Label label5;

        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.Label label2;

        private HumanResourceManagementSystem.UserControls.Header header1;

        private System.Windows.Forms.ComboBox cmbemp;

        private System.Windows.Forms.Button btnupdate;

        private System.Windows.Forms.GroupBox groupBox2;

        private System.Windows.Forms.ComboBox cmbfind;

        private System.Windows.Forms.Label label6;

        private System.Windows.Forms.Button btnfind;

        private System.Windows.Forms.Button btndelete;

        private System.Windows.Forms.DataGridView GridView1;

        private System.Windows.Forms.Button btnclear;

        private System.Windows.Forms.Button btclose;

        private System.Windows.Forms.GroupBox groupBox3;

        private System.Windows.Forms.Label label7;

        private System.Windows.Forms.TextBox txtcomment;
    }
}
