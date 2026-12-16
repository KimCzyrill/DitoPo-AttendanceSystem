namespace DitoPo_AttendanceSystem
{
    partial class StudentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentForm));
            this.GenderCB = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.NameTB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.IdNumberTB = new System.Windows.Forms.TextBox();
            this.StudentGridView = new System.Windows.Forms.DataGridView();
            this.DeleteStudentBtn = new System.Windows.Forms.Button();
            this.UpdateStudentBtn = new System.Windows.Forms.Button();
            this.AddSTudentBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LogOutBtn = new System.Windows.Forms.Button();
            this.StudentBtn = new System.Windows.Forms.Button();
            this.ClassBtn = new System.Windows.Forms.Button();
            this.ManagementBtn = new System.Windows.Forms.Button();
            this.DashBoardBtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.UserLB = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Palnav = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.SearchTB = new System.Windows.Forms.TextBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ListClassCB = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.StudentGridView)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // GenderCB
            // 
            this.GenderCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.GenderCB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.GenderCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GenderCB.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenderCB.FormattingEnabled = true;
            this.GenderCB.Location = new System.Drawing.Point(365, 72);
            this.GenderCB.Name = "GenderCB";
            this.GenderCB.Size = new System.Drawing.Size(186, 24);
            this.GenderCB.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "ID:";
            // 
            // NameTB
            // 
            this.NameTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.NameTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.NameTB.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameTB.Location = new System.Drawing.Point(64, 46);
            this.NameTB.Multiline = true;
            this.NameTB.Name = "NameTB";
            this.NameTB.Size = new System.Drawing.Size(535, 20);
            this.NameTB.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(300, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Gender";
            // 
            // IdNumberTB
            // 
            this.IdNumberTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.IdNumberTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IdNumberTB.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IdNumberTB.Location = new System.Drawing.Point(64, 72);
            this.IdNumberTB.Multiline = true;
            this.IdNumberTB.Name = "IdNumberTB";
            this.IdNumberTB.Size = new System.Drawing.Size(215, 20);
            this.IdNumberTB.TabIndex = 10;
            // 
            // StudentGridView
            // 
            this.StudentGridView.AllowUserToAddRows = false;
            this.StudentGridView.AllowUserToDeleteRows = false;
            this.StudentGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StudentGridView.Location = new System.Drawing.Point(18, 62);
            this.StudentGridView.Name = "StudentGridView";
            this.StudentGridView.ReadOnly = true;
            this.StudentGridView.Size = new System.Drawing.Size(684, 236);
            this.StudentGridView.TabIndex = 8;
            this.StudentGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StudentGridView_CellClick);
            // 
            // DeleteStudentBtn
            // 
            this.DeleteStudentBtn.BackColor = System.Drawing.Color.IndianRed;
            this.DeleteStudentBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeleteStudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteStudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteStudentBtn.ForeColor = System.Drawing.Color.White;
            this.DeleteStudentBtn.Location = new System.Drawing.Point(605, 100);
            this.DeleteStudentBtn.Name = "DeleteStudentBtn";
            this.DeleteStudentBtn.Size = new System.Drawing.Size(97, 23);
            this.DeleteStudentBtn.TabIndex = 5;
            this.DeleteStudentBtn.Text = "DELETE";
            this.DeleteStudentBtn.UseVisualStyleBackColor = false;
            this.DeleteStudentBtn.Click += new System.EventHandler(this.DeleteStudentBtn_Click);
            // 
            // UpdateStudentBtn
            // 
            this.UpdateStudentBtn.BackColor = System.Drawing.SystemColors.Highlight;
            this.UpdateStudentBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UpdateStudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateStudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateStudentBtn.ForeColor = System.Drawing.Color.White;
            this.UpdateStudentBtn.Location = new System.Drawing.Point(605, 70);
            this.UpdateStudentBtn.Name = "UpdateStudentBtn";
            this.UpdateStudentBtn.Size = new System.Drawing.Size(97, 23);
            this.UpdateStudentBtn.TabIndex = 6;
            this.UpdateStudentBtn.Text = "UPDATE";
            this.UpdateStudentBtn.UseVisualStyleBackColor = false;
            this.UpdateStudentBtn.Click += new System.EventHandler(this.UpdateStudentBtn_Click);
            // 
            // AddSTudentBtn
            // 
            this.AddSTudentBtn.BackColor = System.Drawing.Color.Green;
            this.AddSTudentBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddSTudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddSTudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddSTudentBtn.ForeColor = System.Drawing.Color.White;
            this.AddSTudentBtn.Location = new System.Drawing.Point(605, 41);
            this.AddSTudentBtn.Name = "AddSTudentBtn";
            this.AddSTudentBtn.Size = new System.Drawing.Size(97, 23);
            this.AddSTudentBtn.TabIndex = 7;
            this.AddSTudentBtn.Text = "ADD";
            this.AddSTudentBtn.UseVisualStyleBackColor = false;
            this.AddSTudentBtn.Click += new System.EventHandler(this.AddSTudentBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OliveDrab;
            this.panel1.Controls.Add(this.LogOutBtn);
            this.panel1.Controls.Add(this.StudentBtn);
            this.panel1.Controls.Add(this.ClassBtn);
            this.panel1.Controls.Add(this.ManagementBtn);
            this.panel1.Controls.Add(this.DashBoardBtn);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(186, 538);
            this.panel1.TabIndex = 15;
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
            // StudentBtn
            // 
            this.StudentBtn.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.StudentBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.StudentBtn.FlatAppearance.BorderSize = 0;
            this.StudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentBtn.ForeColor = System.Drawing.Color.White;
            this.StudentBtn.Location = new System.Drawing.Point(0, 287);
            this.StudentBtn.Name = "StudentBtn";
            this.StudentBtn.Size = new System.Drawing.Size(186, 42);
            this.StudentBtn.TabIndex = 1;
            this.StudentBtn.Text = "Student";
            this.StudentBtn.UseVisualStyleBackColor = false;
            // 
            // ClassBtn
            // 
            this.ClassBtn.BackColor = System.Drawing.Color.Transparent;
            this.ClassBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ClassBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.ClassBtn.FlatAppearance.BorderSize = 0;
            this.ClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClassBtn.ForeColor = System.Drawing.Color.White;
            this.ClassBtn.Location = new System.Drawing.Point(0, 245);
            this.ClassBtn.Name = "ClassBtn";
            this.ClassBtn.Size = new System.Drawing.Size(186, 42);
            this.ClassBtn.TabIndex = 1;
            this.ClassBtn.Text = "Class";
            this.ClassBtn.UseVisualStyleBackColor = false;
            this.ClassBtn.Click += new System.EventHandler(this.ClassBtn_Click);
            // 
            // ManagementBtn
            // 
            this.ManagementBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ManagementBtn.Dock = System.Windows.Forms.DockStyle.Top;
            this.ManagementBtn.FlatAppearance.BorderSize = 0;
            this.ManagementBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ManagementBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ManagementBtn.ForeColor = System.Drawing.Color.White;
            this.ManagementBtn.Location = new System.Drawing.Point(0, 203);
            this.ManagementBtn.Name = "ManagementBtn";
            this.ManagementBtn.Size = new System.Drawing.Size(186, 42);
            this.ManagementBtn.TabIndex = 1;
            this.ManagementBtn.Text = "Employee";
            this.ManagementBtn.UseVisualStyleBackColor = true;
            this.ManagementBtn.Click += new System.EventHandler(this.ManagementBtn_Click);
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
            this.panel2.Controls.Add(this.label4);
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
            this.UserLB.TabIndex = 14;
            this.UserLB.Text = "user";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(44, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 28);
            this.label4.TabIndex = 5;
            this.label4.Text = "DitoPo";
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
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.SearchTB);
            this.groupBox1.Controls.Add(this.SearchBtn);
            this.groupBox1.Controls.Add(this.StudentGridView);
            this.groupBox1.Location = new System.Drawing.Point(206, 67);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(717, 320);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            // 
            // SearchTB
            // 
            this.SearchTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SearchTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SearchTB.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTB.Location = new System.Drawing.Point(284, 19);
            this.SearchTB.Multiline = true;
            this.SearchTB.Name = "SearchTB";
            this.SearchTB.Size = new System.Drawing.Size(337, 25);
            this.SearchTB.TabIndex = 17;
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.DarkGreen;
            this.SearchBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.SearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.ForeColor = System.Drawing.Color.White;
            this.SearchBtn.Location = new System.Drawing.Point(627, 19);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(75, 25);
            this.SearchBtn.TabIndex = 18;
            this.SearchBtn.Text = "SEARCH";
            this.SearchBtn.UseVisualStyleBackColor = false;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.ListClassCB);
            this.groupBox2.Controls.Add(this.AddSTudentBtn);
            this.groupBox2.Controls.Add(this.UpdateStudentBtn);
            this.groupBox2.Controls.Add(this.DeleteStudentBtn);
            this.groupBox2.Controls.Add(this.GenderCB);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.IdNumberTB);
            this.groupBox2.Controls.Add(this.NameTB);
            this.groupBox2.Location = new System.Drawing.Point(206, 393);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(717, 133);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            // 
            // ListClassCB
            // 
            this.ListClassCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ListClassCB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ListClassCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ListClassCB.FormattingEnabled = true;
            this.ListClassCB.Location = new System.Drawing.Point(121, 102);
            this.ListClassCB.Name = "ListClassCB";
            this.ListClassCB.Size = new System.Drawing.Size(227, 21);
            this.ListClassCB.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Class/Subject";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(212, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(220, 32);
            this.label6.TabIndex = 18;
            this.label6.Text = "Student Record";
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(935, 538);
            this.ControlBox = false;
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "StudentForm";
            ((System.ComponentModel.ISupportInitialize)(this.StudentGridView)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox GenderCB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox NameTB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox IdNumberTB;
        private System.Windows.Forms.DataGridView StudentGridView;
        private System.Windows.Forms.Button DeleteStudentBtn;
        private System.Windows.Forms.Button UpdateStudentBtn;
        private System.Windows.Forms.Button AddSTudentBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button LogOutBtn;
        private System.Windows.Forms.Button StudentBtn;
        private System.Windows.Forms.Button ClassBtn;
        private System.Windows.Forms.Button ManagementBtn;
        private System.Windows.Forms.Button DashBoardBtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel Palnav;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox SearchTB;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ListClassCB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label UserLB;
    }
}