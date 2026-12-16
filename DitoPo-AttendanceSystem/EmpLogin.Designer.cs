namespace DitoPo_AttendanceSystem
{
    partial class EmpLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmpLogin));
            this.ValidateLB = new System.Windows.Forms.Label();
            this.checkBoxShowPas = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.EmployLogIn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.Pwdxtb = new System.Windows.Forms.TextBox();
            this.IDuserTB = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // ValidateLB
            // 
            this.ValidateLB.AutoSize = true;
            this.ValidateLB.Location = new System.Drawing.Point(80, 297);
            this.ValidateLB.Name = "ValidateLB";
            this.ValidateLB.Size = new System.Drawing.Size(0, 13);
            this.ValidateLB.TabIndex = 19;
            // 
            // checkBoxShowPas
            // 
            this.checkBoxShowPas.AutoSize = true;
            this.checkBoxShowPas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBoxShowPas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkBoxShowPas.Location = new System.Drawing.Point(143, 281);
            this.checkBoxShowPas.Name = "checkBoxShowPas";
            this.checkBoxShowPas.Size = new System.Drawing.Size(99, 17);
            this.checkBoxShowPas.TabIndex = 18;
            this.checkBoxShowPas.Text = "Show Password";
            this.checkBoxShowPas.UseVisualStyleBackColor = true;
            this.checkBoxShowPas.CheckedChanged += new System.EventHandler(this.checkBoxShowPas_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 175);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "ID Number:";
            // 
            // EmployLogIn
            // 
            this.EmployLogIn.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.EmployLogIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.EmployLogIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EmployLogIn.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EmployLogIn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.EmployLogIn.Location = new System.Drawing.Point(26, 325);
            this.EmployLogIn.Name = "EmployLogIn";
            this.EmployLogIn.Size = new System.Drawing.Size(216, 35);
            this.EmployLogIn.TabIndex = 15;
            this.EmployLogIn.Text = "Log In";
            this.EmployLogIn.UseVisualStyleBackColor = false;
            this.EmployLogIn.Click += new System.EventHandler(this.EmployLogIn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(25, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "Password:";
            // 
            // Pwdxtb
            // 
            this.Pwdxtb.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.Pwdxtb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Pwdxtb.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pwdxtb.Location = new System.Drawing.Point(26, 247);
            this.Pwdxtb.Multiline = true;
            this.Pwdxtb.Name = "Pwdxtb";
            this.Pwdxtb.PasswordChar = '•';
            this.Pwdxtb.Size = new System.Drawing.Size(216, 28);
            this.Pwdxtb.TabIndex = 13;
            // 
            // IDuserTB
            // 
            this.IDuserTB.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.IDuserTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IDuserTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IDuserTB.Location = new System.Drawing.Point(26, 191);
            this.IDuserTB.Multiline = true;
            this.IDuserTB.Name = "IDuserTB";
            this.IDuserTB.Size = new System.Drawing.Size(216, 28);
            this.IDuserTB.TabIndex = 14;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(71, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 86);
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 133);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(220, 15);
            this.label5.TabIndex = 22;
            this.label5.Text = "Attendance Management System";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(90, 101);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 32);
            this.label6.TabIndex = 21;
            this.label6.Text = "DitoPo";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(12, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(30, 23);
            this.button2.TabIndex = 23;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // EmpLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(273, 392);
            this.ControlBox = false;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ValidateLB);
            this.Controls.Add(this.checkBoxShowPas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.EmployLogIn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Pwdxtb);
            this.Controls.Add(this.IDuserTB);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EmpLogin";
            this.Text = "EmpLogin";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ValidateLB;
        private System.Windows.Forms.CheckBox checkBoxShowPas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button EmployLogIn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Pwdxtb;
        private System.Windows.Forms.TextBox IDuserTB;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button2;
    }
}