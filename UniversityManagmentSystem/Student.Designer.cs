namespace UniversityManagmentSystem
{
    partial class Student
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
            System.Windows.Forms.Button BtnDepart;
            System.Windows.Forms.Button BtnStd;
            System.Windows.Forms.Button BtnTeacher;
            System.Windows.Forms.Button BtnCourse;
            System.Windows.Forms.Button BtnEnroll;
            System.Windows.Forms.Button BtnResult;
            System.Windows.Forms.Button BtnPay;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Student));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblUniver = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.tableStudent = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            BtnDepart = new System.Windows.Forms.Button();
            BtnStd = new System.Windows.Forms.Button();
            BtnTeacher = new System.Windows.Forms.Button();
            BtnCourse = new System.Windows.Forms.Button();
            BtnEnroll = new System.Windows.Forms.Button();
            BtnResult = new System.Windows.Forms.Button();
            BtnPay = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableStudent)).BeginInit();
            this.SuspendLayout();
            // 
            // BtnDepart
            // 
            BtnDepart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnDepart.FlatAppearance.BorderSize = 0;
            BtnDepart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnDepart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnDepart.ForeColor = System.Drawing.Color.White;
            BtnDepart.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnDepart.Location = new System.Drawing.Point(12, 157);
            BtnDepart.Name = "BtnDepart";
            BtnDepart.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnDepart.Size = new System.Drawing.Size(202, 45);
            BtnDepart.TabIndex = 2;
            BtnDepart.Text = "Departments";
            BtnDepart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnDepart.UseVisualStyleBackColor = false;
            BtnDepart.Click += new System.EventHandler(this.BtnDepart_Click);
            // 
            // BtnStd
            // 
            BtnStd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnStd.FlatAppearance.BorderSize = 0;
            BtnStd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnStd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnStd.ForeColor = System.Drawing.Color.White;
            BtnStd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnStd.Location = new System.Drawing.Point(12, 206);
            BtnStd.Name = "BtnStd";
            BtnStd.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnStd.Size = new System.Drawing.Size(202, 45);
            BtnStd.TabIndex = 15;
            BtnStd.Text = "Student";
            BtnStd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnStd.UseVisualStyleBackColor = false;
            // 
            // BtnTeacher
            // 
            BtnTeacher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnTeacher.FlatAppearance.BorderSize = 0;
            BtnTeacher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnTeacher.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnTeacher.ForeColor = System.Drawing.Color.White;
            BtnTeacher.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnTeacher.Location = new System.Drawing.Point(12, 255);
            BtnTeacher.Name = "BtnTeacher";
            BtnTeacher.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnTeacher.Size = new System.Drawing.Size(202, 45);
            BtnTeacher.TabIndex = 16;
            BtnTeacher.Text = "Teacher";
            BtnTeacher.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnTeacher.UseVisualStyleBackColor = false;
            BtnTeacher.Click += new System.EventHandler(this.BtnTeacher_Click);
            // 
            // BtnCourse
            // 
            BtnCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnCourse.FlatAppearance.BorderSize = 0;
            BtnCourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnCourse.ForeColor = System.Drawing.Color.White;
            BtnCourse.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnCourse.Location = new System.Drawing.Point(9, 304);
            BtnCourse.Name = "BtnCourse";
            BtnCourse.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnCourse.Size = new System.Drawing.Size(202, 45);
            BtnCourse.TabIndex = 17;
            BtnCourse.Text = "Courses";
            BtnCourse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnCourse.UseVisualStyleBackColor = false;
            BtnCourse.Click += new System.EventHandler(this.BtnCourse_Click);
            // 
            // BtnEnroll
            // 
            BtnEnroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnEnroll.FlatAppearance.BorderSize = 0;
            BtnEnroll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnEnroll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnEnroll.ForeColor = System.Drawing.Color.White;
            BtnEnroll.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnEnroll.Location = new System.Drawing.Point(9, 355);
            BtnEnroll.Name = "BtnEnroll";
            BtnEnroll.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnEnroll.Size = new System.Drawing.Size(202, 45);
            BtnEnroll.TabIndex = 18;
            BtnEnroll.Text = "Enrollment";
            BtnEnroll.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnEnroll.UseVisualStyleBackColor = false;
            // 
            // BtnResult
            // 
            BtnResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnResult.FlatAppearance.BorderSize = 0;
            BtnResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnResult.ForeColor = System.Drawing.Color.White;
            BtnResult.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnResult.Location = new System.Drawing.Point(12, 406);
            BtnResult.Name = "BtnResult";
            BtnResult.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnResult.Size = new System.Drawing.Size(202, 45);
            BtnResult.TabIndex = 19;
            BtnResult.Text = "Results";
            BtnResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnResult.UseVisualStyleBackColor = false;
            BtnResult.Click += new System.EventHandler(this.BtnResult_Click);
            // 
            // BtnPay
            // 
            BtnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            BtnPay.FlatAppearance.BorderSize = 0;
            BtnPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            BtnPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            BtnPay.ForeColor = System.Drawing.Color.White;
            BtnPay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnPay.Location = new System.Drawing.Point(9, 457);
            BtnPay.Name = "BtnPay";
            BtnPay.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            BtnPay.Size = new System.Drawing.Size(202, 45);
            BtnPay.TabIndex = 20;
            BtnPay.Text = "Payments";
            BtnPay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            BtnPay.UseVisualStyleBackColor = false;
            BtnPay.Click += new System.EventHandler(this.BtnPay_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(42)))));
            this.panel1.Controls.Add(BtnPay);
            this.panel1.Controls.Add(BtnResult);
            this.panel1.Controls.Add(BtnEnroll);
            this.panel1.Controls.Add(BtnCourse);
            this.panel1.Controls.Add(BtnTeacher);
            this.panel1.Controls.Add(BtnStd);
            this.panel1.Controls.Add(BtnDepart);
            this.panel1.Controls.Add(this.lblUniver);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 653);
            this.panel1.TabIndex = 0;
            // 
            // lblUniver
            // 
            this.lblUniver.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUniver.ForeColor = System.Drawing.Color.White;
            this.lblUniver.Location = new System.Drawing.Point(20, 20);
            this.lblUniver.Name = "lblUniver";
            this.lblUniver.Size = new System.Drawing.Size(166, 86);
            this.lblUniver.TabIndex = 1;
            this.lblUniver.Text = "University MS";
            this.lblUniver.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Poppins Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(65, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 42);
            this.label1.TabIndex = 1;
            this.label1.Text = "Students";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(643, 126);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 40);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add_New";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(184, 45);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(24, 20);
            this.button3.TabIndex = 16;
            this.button3.Text = " n ";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.tableStudent);
            this.pnlMain.Controls.Add(this.panel2);
            this.pnlMain.Controls.Add(this.button3);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1433, 653);
            this.pnlMain.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(430, 92);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(288, 26);
            this.txtSearch.TabIndex = 0;
            // 
            // tableStudent
            // 
            this.tableStudent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableStudent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableStudent.Location = new System.Drawing.Point(86, 172);
            this.tableStudent.Name = "tableStudent";
            this.tableStudent.RowHeadersWidth = 62;
            this.tableStudent.RowTemplate.Height = 28;
            this.tableStudent.Size = new System.Drawing.Size(977, 450);
            this.tableStudent.TabIndex = 19;
            this.tableStudent.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableStudent_CellContentClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(6)))), ((int)(((byte)(23)))));
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1431, 65);
            this.panel2.TabIndex = 18;
            // 
            // Student
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1651, 653);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.panel1);
            this.Name = "Student";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tableStudent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblUniver;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView tableStudent;
    }
}

