namespace DitoPo_AttendanceSystem
{
    partial class EmpReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmpReport));
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BackBtn = new System.Windows.Forms.Button();
            this.Reportdtp = new System.Windows.Forms.DateTimePicker();
            this.textLB = new System.Windows.Forms.Label();
            this.ClassListCB = new System.Windows.Forms.ComboBox();
            this.ListStudentdgv = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.reporBtn = new System.Windows.Forms.Button();
            this.LogOutBtn = new System.Windows.Forms.Button();
            this.ClassListBtn = new System.Windows.Forms.Button();
            this.StudentListBtn = new System.Windows.Forms.Button();
            this.DashBoardBtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.UserLB = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Palnav = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ListStudentdgv)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(223, 31);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(102, 31);
            this.label8.TabIndex = 9;
            this.label8.Text = "Report";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.BackBtn);
            this.groupBox1.Controls.Add(this.Reportdtp);
            this.groupBox1.Controls.Add(this.textLB);
            this.groupBox1.Controls.Add(this.ClassListCB);
            this.groupBox1.Controls.Add(this.ListStudentdgv);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(217, 65);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(701, 451);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            // 
            // BackBtn
            // 
            this.BackBtn.BackColor = System.Drawing.Color.DodgerBlue;
            this.BackBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BackBtn.FlatAppearance.BorderSize = 0;
            this.BackBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtn.ForeColor = System.Drawing.Color.White;
            this.BackBtn.Location = new System.Drawing.Point(614, 17);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(75, 23);
            this.BackBtn.TabIndex = 23;
            this.BackBtn.Text = "Back";
            this.BackBtn.UseVisualStyleBackColor = false;
            // 
            // Reportdtp
            // 
            this.Reportdtp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Reportdtp.Location = new System.Drawing.Point(405, 20);
            this.Reportdtp.Name = "Reportdtp";
            this.Reportdtp.Size = new System.Drawing.Size(200, 20);
            this.Reportdtp.TabIndex = 22;
            // 
            // textLB
            // 
            this.textLB.AutoSize = true;
            this.textLB.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textLB.Location = new System.Drawing.Point(15, 25);
            this.textLB.Name = "textLB";
            this.textLB.Size = new System.Drawing.Size(41, 13);
            this.textLB.TabIndex = 21;
            this.textLB.Text = "Class:";
            // 
            // ClassListCB
            // 
            this.ClassListCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClassListCB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClassListCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClassListCB.FormattingEnabled = true;
            this.ClassListCB.Location = new System.Drawing.Point(62, 19);
            this.ClassListCB.Name = "ClassListCB";
            this.ClassListCB.Size = new System.Drawing.Size(227, 21);
            this.ClassListCB.TabIndex = 20;
            // 
            // ListStudentdgv
            // 
            this.ListStudentdgv.AllowUserToAddRows = false;
            this.ListStudentdgv.AllowUserToDeleteRows = false;
            this.ListStudentdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ListStudentdgv.Location = new System.Drawing.Point(12, 50);
            this.ListStudentdgv.Name = "ListStudentdgv";
            this.ListStudentdgv.ReadOnly = true;
            this.ListStudentdgv.Size = new System.Drawing.Size(677, 391);
            this.ListStudentdgv.TabIndex = 2;
            this.ListStudentdgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ListStudentdgv_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OliveDrab;
            this.panel1.Controls.Add(this.reporBtn);
            this.panel1.Controls.Add(this.LogOutBtn);
            this.panel1.Controls.Add(this.ClassListBtn);
            this.panel1.Controls.Add(this.StudentListBtn);
            this.panel1.Controls.Add(this.DashBoardBtn);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 538);
            this.panel1.TabIndex = 10;
            // 
            // reporBtn
            // 
            this.reporBtn.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.reporBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.reporBtn.FlatAppearance.BorderSize = 0;
            this.reporBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reporBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reporBtn.ForeColor = System.Drawing.Color.White;
            this.reporBtn.Location = new System.Drawing.Point(0, 287);
            this.reporBtn.Name = "reporBtn";
            this.reporBtn.Size = new System.Drawing.Size(186, 42);
            this.reporBtn.TabIndex = 9;
            this.reporBtn.Text = "Report";
            this.reporBtn.UseVisualStyleBackColor = false;
            // 
            // LogOutBtn
            // 
            this.LogOutBtn.BackColor = System.Drawing.Color.Transparent;
            this.LogOutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LogOutBtn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.LogOutBtn.FlatAppearance.BorderSize = 0;
            this.LogOutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LogOutBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogOutBtn.ForeColor = System.Drawing.Color.White;
            this.LogOutBtn.Location = new System.Drawing.Point(0, 496);
            this.LogOutBtn.Name = "LogOutBtn";
            this.LogOutBtn.Size = new System.Drawing.Size(186, 42);
            this.LogOutBtn.TabIndex = 1;
            this.LogOutBtn.Text = "Log out";
            this.LogOutBtn.UseVisualStyleBackColor = false;
            this.LogOutBtn.Click += new System.EventHandler(this.LogOutBtn_Click);
            // 
            // ClassListBtn
            // 
            this.ClassListBtn.BackColor = System.Drawing.Color.Transparent;
            this.ClassListBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClassListBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.ClassListBtn.FlatAppearance.BorderSize = 0;
            this.ClassListBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClassListBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClassListBtn.ForeColor = System.Drawing.Color.White;
            this.ClassListBtn.Location = new System.Drawing.Point(0, 245);
            this.ClassListBtn.Name = "ClassListBtn";
            this.ClassListBtn.Size = new System.Drawing.Size(186, 42);
            this.ClassListBtn.TabIndex = 1;
            this.ClassListBtn.Text = "Class";
            this.ClassListBtn.UseVisualStyleBackColor = false;
            this.ClassListBtn.Click += new System.EventHandler(this.ClassListBtn_Click);
            // 
            // StudentListBtn
            // 
            this.StudentListBtn.BackColor = System.Drawing.Color.Transparent;
            this.StudentListBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentListBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.StudentListBtn.FlatAppearance.BorderSize = 0;
            this.StudentListBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentListBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentListBtn.ForeColor = System.Drawing.Color.White;
            this.StudentListBtn.Location = new System.Drawing.Point(0, 203);
            this.StudentListBtn.Name = "StudentListBtn";
            this.StudentListBtn.Size = new System.Drawing.Size(186, 42);
            this.StudentListBtn.TabIndex = 1;
            this.StudentListBtn.Text = "Student";
            this.StudentListBtn.UseVisualStyleBackColor = false;
            this.StudentListBtn.Click += new System.EventHandler(this.StudentListBtn_Click);
            // 
            // DashBoardBtn
            // 
            this.DashBoardBtn.BackColor = System.Drawing.Color.Transparent;
            this.DashBoardBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DashBoardBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.DashBoardBtn.FlatAppearance.BorderSize = 0;
            this.DashBoardBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DashBoardBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DashBoardBtn.ForeColor = System.Drawing.Color.White;
            this.DashBoardBtn.Location = new System.Drawing.Point(0, 161);
            this.DashBoardBtn.Name = "DashBoardBtn";
            this.DashBoardBtn.Size = new System.Drawing.Size(186, 42);
            this.DashBoardBtn.TabIndex = 1;
            this.DashBoardBtn.Text = "Dashboard";
            this.DashBoardBtn.UseVisualStyleBackColor = false;
            this.DashBoardBtn.Click += new System.EventHandler(this.DashBoardBtn_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.UserLB);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.Palnav);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(186, 161);
            this.panel2.TabIndex = 0;
            // 
            // UserLB
            // 
            this.UserLB.AutoSize = true;
            this.UserLB.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserLB.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.UserLB.Location = new System.Drawing.Point(45, 141);
            this.UserLB.Name = "UserLB";
            this.UserLB.Size = new System.Drawing.Size(36, 20);
            this.UserLB.TabIndex = 10;
            this.UserLB.Text = "user";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(44, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 28);
            this.label5.TabIndex = 5;
            this.label5.Text = "DitoPo";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(34, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(110, 77);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // Palnav
            // 
            this.Palnav.BackColor = System.Drawing.Color.LawnGreen;
            this.Palnav.Location = new System.Drawing.Point(0, 193);
            this.Palnav.Name = "Palnav";
            this.Palnav.Size = new System.Drawing.Size(3, 100);
            this.Palnav.TabIndex = 2;
            // 
            // EmpReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 538);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EmpReport";
            this.Text = "EmpReport";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ListStudentdgv)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label textLB;
        private System.Windows.Forms.ComboBox ClassListCB;
        private System.Windows.Forms.DataGridView ListStudentdgv;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button reporBtn;
        private System.Windows.Forms.Button LogOutBtn;
        private System.Windows.Forms.Button ClassListBtn;
        private System.Windows.Forms.Button StudentListBtn;
        private System.Windows.Forms.Button DashBoardBtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label UserLB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel Palnav;
        private System.Windows.Forms.DateTimePicker Reportdtp;
        private System.Windows.Forms.Button BackBtn;
    }
}