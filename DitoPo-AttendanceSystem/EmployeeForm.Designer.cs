namespace DitoPo_AttendanceSystem
{
    partial class EmployeeForm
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
            this.button4 = new System.Windows.Forms.Button();
            this.classBtn = new System.Windows.Forms.Button();
            this.SubjectBtn = new System.Windows.Forms.Button();
            this.EmpDashboard = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.OliveDrab;
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.classBtn);
            this.panel1.Controls.Add(this.SubjectBtn);
            this.panel1.Controls.Add(this.EmpDashboard);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 450);
            this.panel1.TabIndex = 0;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(0, 256);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 1;
            this.button4.Text = "button1";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // classBtn
            // 
            this.classBtn.Location = new System.Drawing.Point(0, 164);
            this.classBtn.Name = "classBtn";
            this.classBtn.Size = new System.Drawing.Size(75, 23);
            this.classBtn.TabIndex = 1;
            this.classBtn.Text = "class";
            this.classBtn.UseVisualStyleBackColor = true;
            this.classBtn.Click += new System.EventHandler(this.classBtn_Click);
            // 
            // SubjectBtn
            // 
            this.SubjectBtn.Location = new System.Drawing.Point(0, 207);
            this.SubjectBtn.Name = "SubjectBtn";
            this.SubjectBtn.Size = new System.Drawing.Size(75, 23);
            this.SubjectBtn.TabIndex = 1;
            this.SubjectBtn.Text = "Subject";
            this.SubjectBtn.UseVisualStyleBackColor = true;
            this.SubjectBtn.Click += new System.EventHandler(this.SubjectBtn_Click);
            // 
            // EmpDashboard
            // 
            this.EmpDashboard.Location = new System.Drawing.Point(0, 120);
            this.EmpDashboard.Name = "EmpDashboard";
            this.EmpDashboard.Size = new System.Drawing.Size(75, 23);
            this.EmpDashboard.TabIndex = 1;
            this.EmpDashboard.Text = "Dashboard";
            this.EmpDashboard.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(0, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(200, 87);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(599, 363);
            this.panel3.TabIndex = 1;
            // 
            // EmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeForm";
            this.Text = "EmployeeForm";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button EmpDashboard;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button classBtn;
        private System.Windows.Forms.Button SubjectBtn;
        private System.Windows.Forms.Panel panel3;
    }
}