namespace DitoPo_AttendanceSystem
{
    partial class ClassForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClassForm));
            this.AddClassBtn = new System.Windows.Forms.Button();
            this.ClassGridView = new System.Windows.Forms.DataGridView();
            this.UpdateClassBtn = new System.Windows.Forms.Button();
            this.DeleteClassBtn = new System.Windows.Forms.Button();
            this.SectionTB = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.GracdeCB = new System.Windows.Forms.ComboBox();
            this.SubjectTB = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.SearchTB = new System.Windows.Forms.TextBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.ListEmpCB = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LogOutBtn = new System.Windows.Forms.Button();
            this.StudentBtn = new System.Windows.Forms.Button();
            this.ClassBtn = new System.Windows.Forms.Button();
            this.ManagementBtn = new System.Windows.Forms.Button();
            this.DashBoardBtn = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.UserLB = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Palnav = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.ClassGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // AddClassBtn
            // 
            this.AddClassBtn.BackColor = System.Drawing.Color.Green;
            this.AddClassBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddClassBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.AddClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddClassBtn.ForeColor = System.Drawing.Color.White;
            this.AddClassBtn.Location = new System.Drawing.Point(557, 50);
            this.AddClassBtn.Name = "AddClassBtn";
            this.AddClassBtn.Size = new System.Drawing.Size(97, 23);
            this.AddClassBtn.TabIndex = 0;
            this.AddClassBtn.Text = "ADD";
            this.AddClassBtn.UseVisualStyleBackColor = false;
            this.AddClassBtn.Click += new System.EventHandler(this.AddClassBtn_Click);
            // 
            // ClassGridView
            // 
            this.ClassGridView.AllowUserToAddRows = false;
            this.ClassGridView.AllowUserToDeleteRows = false;
            this.ClassGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ClassGridView.Location = new System.Drawing.Point(19, 60);
            this.ClassGridView.Name = "ClassGridView";
            this.ClassGridView.ReadOnly = true;
            this.ClassGridView.Size = new System.Drawing.Size(677, 263);
            this.ClassGridView.TabIndex = 1;
            this.ClassGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClassGridView_CellClick);
            // 
            // UpdateClassBtn
            // 
            this.UpdateClassBtn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.UpdateClassBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UpdateClassBtn.FlatAppearance.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.UpdateClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateClassBtn.ForeColor = System.Drawing.Color.White;
            this.UpdateClassBtn.Location = new System.Drawing.Point(556, 78);
            this.UpdateClassBtn.Name = "UpdateClassBtn";
            this.UpdateClassBtn.Size = new System.Drawing.Size(97, 23);
            this.UpdateClassBtn.TabIndex = 0;
            this.UpdateClassBtn.Text = "UPDATE";
            this.UpdateClassBtn.UseVisualStyleBackColor = false;
            this.UpdateClassBtn.Click += new System.EventHandler(this.UpdateClassBtn_Click);
            // 
            // DeleteClassBtn
            // 
            this.DeleteClassBtn.BackColor = System.Drawing.Color.IndianRed;
            this.DeleteClassBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DeleteClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteClassBtn.ForeColor = System.Drawing.Color.White;
            this.DeleteClassBtn.Location = new System.Drawing.Point(556, 107);
            this.DeleteClassBtn.Name = "DeleteClassBtn";
            this.DeleteClassBtn.Size = new System.Drawing.Size(97, 23);
            this.DeleteClassBtn.TabIndex = 0;
            this.DeleteClassBtn.Text = "DELETE";
            this.DeleteClassBtn.UseVisualStyleBackColor = false;
            this.DeleteClassBtn.Click += new System.EventHandler(this.DeleteClassBtn_Click);
            // 
            // SectionTB
            // 
            this.SectionTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SectionTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SectionTB.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SectionTB.Location = new System.Drawing.Point(356, 82);
            this.SectionTB.Multiline = true;
            this.SectionTB.Name = "SectionTB";
            this.SectionTB.Size = new System.Drawing.Size(136, 20);
            this.SectionTB.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(53, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Grade:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(291, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Section:";
            // 
            // GracdeCB
            // 
            this.GracdeCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.GracdeCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GracdeCB.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GracdeCB.FormattingEnabled = true;
            this.GracdeCB.Location = new System.Drawing.Point(109, 81);
            this.GracdeCB.Name = "GracdeCB";
            this.GracdeCB.Size = new System.Drawing.Size(155, 24);
            this.GracdeCB.TabIndex = 4;
            // 
            // SubjectTB
            // 
            this.SubjectTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SubjectTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SubjectTB.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectTB.Location = new System.Drawing.Point(109, 50);
            this.SubjectTB.Multiline = true;
            this.SubjectTB.Name = "SubjectTB";
            this.SubjectTB.Size = new System.Drawing.Size(420, 20);
            this.SubjectTB.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(44, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Subject:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.SearchTB);
            this.groupBox1.Controls.Add(this.SearchBtn);
            this.groupBox1.Controls.Add(this.ClassGridView);
            this.groupBox1.Location = new System.Drawing.Point(208, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(718, 342);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // SearchTB
            // 
            this.SearchTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SearchTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SearchTB.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTB.Location = new System.Drawing.Point(310, 19);
            this.SearchTB.Multiline = true;
            this.SearchTB.Name = "SearchTB";
            this.SearchTB.Size = new System.Drawing.Size(300, 25);
            this.SearchTB.TabIndex = 6;
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.DarkGreen;
            this.SearchBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.SearchBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.SearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.ForeColor = System.Drawing.Color.White;
            this.SearchBtn.Location = new System.Drawing.Point(621, 19);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(75, 25);
            this.SearchBtn.TabIndex = 7;
            this.SearchBtn.Text = "SEARCH";
            this.SearchBtn.UseVisualStyleBackColor = false;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // ListEmpCB
            // 
            this.ListEmpCB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ListEmpCB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ListEmpCB.FormattingEnabled = true;
            this.ListEmpCB.Location = new System.Drawing.Point(109, 115);
            this.ListEmpCB.Name = "ListEmpCB";
            this.ListEmpCB.Size = new System.Drawing.Size(227, 21);
            this.ListEmpCB.TabIndex = 8;
            this.ListEmpCB.SelectedIndexChanged += new System.EventHandler(this.ListEmpCB_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ListEmpCB);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.UpdateClassBtn);
            this.groupBox2.Controls.Add(this.GracdeCB);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.SubjectTB);
            this.groupBox2.Controls.Add(this.DeleteClassBtn);
            this.groupBox2.Controls.Add(this.SectionTB);
            this.groupBox2.Controls.Add(this.AddClassBtn);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(208, 405);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(718, 156);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "Class Detail:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label9.Location = new System.Drawing.Point(307, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(318, 13);
            this.label9.TabIndex = 10;
            this.label9.Text = "Select a row to edit or delete, or fill in the fields to add a new Class";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(40, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 15);
            this.label5.TabIndex = 3;
            this.label5.Text = "Teacher:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(221, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(190, 32);
            this.label6.TabIndex = 9;
            this.label6.Text = "Class Record";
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
            this.panel1.Size = new System.Drawing.Size(186, 577);
            this.panel1.TabIndex = 10;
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
            this.LogOutBtn.Location = new System.Drawing.Point(0, 535);
            this.LogOutBtn.Name = "LogOutBtn";
            this.LogOutBtn.Size = new System.Drawing.Size(186, 42);
            this.LogOutBtn.TabIndex = 1;
            this.LogOutBtn.Text = "Log out";
            this.LogOutBtn.UseVisualStyleBackColor = false;
            this.LogOutBtn.Click += new System.EventHandler(this.LogOutBtn_Click);
            // 
            // StudentBtn
            // 
            this.StudentBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentBtn.FlatAppearance.BorderSize = 0;
            this.StudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentBtn.ForeColor = System.Drawing.Color.White;
            this.StudentBtn.Location = new System.Drawing.Point(0, 287);
            this.StudentBtn.Name = "StudentBtn";
            this.StudentBtn.Size = new System.Drawing.Size(186, 42);
            this.StudentBtn.TabIndex = 1;
            this.StudentBtn.Text = "Student";
            this.StudentBtn.UseVisualStyleBackColor = true;
            this.StudentBtn.Click += new System.EventHandler(this.StudentBtn_Click);
            // 
            // ClassBtn
            // 
            this.ClassBtn.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClassBtn.FlatAppearance.BorderSize = 0;
            this.ClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClassBtn.ForeColor = System.Drawing.Color.White;
            this.ClassBtn.Location = new System.Drawing.Point(0, 248);
            this.ClassBtn.Name = "ClassBtn";
            this.ClassBtn.Size = new System.Drawing.Size(186, 42);
            this.ClassBtn.TabIndex = 1;
            this.ClassBtn.Text = "Class";
            this.ClassBtn.UseVisualStyleBackColor = false;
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
            this.panel2.Controls.Add(this.label7);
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
            this.UserLB.Location = new System.Drawing.Point(47, 141);
            this.UserLB.Name = "UserLB";
            this.UserLB.Size = new System.Drawing.Size(36, 20);
            this.UserLB.TabIndex = 14;
            this.UserLB.Text = "user";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(46, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 28);
            this.label7.TabIndex = 5;
            this.label7.Text = "DitoPo";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(35, 12);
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
            // ClassForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(951, 577);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "ClassForm";
            ((System.ComponentModel.ISupportInitialize)(this.ClassGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button AddClassBtn;
        private System.Windows.Forms.DataGridView ClassGridView;
        private System.Windows.Forms.Button UpdateClassBtn;
        private System.Windows.Forms.Button DeleteClassBtn;
        private System.Windows.Forms.TextBox SectionTB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox GracdeCB;
        private System.Windows.Forms.TextBox SubjectTB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox SearchTB;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button LogOutBtn;
        private System.Windows.Forms.Button StudentBtn;
        private System.Windows.Forms.Button ClassBtn;
        private System.Windows.Forms.Button ManagementBtn;
        private System.Windows.Forms.Button DashBoardBtn;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel Palnav;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox ListEmpCB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label UserLB;
    }
}