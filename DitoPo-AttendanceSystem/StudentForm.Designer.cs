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
            ((System.ComponentModel.ISupportInitialize)(this.StudentGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // GenderCB
            // 
            this.GenderCB.FormattingEnabled = true;
            this.GenderCB.Location = new System.Drawing.Point(173, 375);
            this.GenderCB.Name = "GenderCB";
            this.GenderCB.Size = new System.Drawing.Size(121, 21);
            this.GenderCB.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(121, 344);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(308, 383);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "ID Number:";
            // 
            // NameTB
            // 
            this.NameTB.Location = new System.Drawing.Point(173, 337);
            this.NameTB.Name = "NameTB";
            this.NameTB.Size = new System.Drawing.Size(348, 20);
            this.NameTB.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(127, 382);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "Gender";
            // 
            // IdNumberTB
            // 
            this.IdNumberTB.Location = new System.Drawing.Point(375, 376);
            this.IdNumberTB.Name = "IdNumberTB";
            this.IdNumberTB.Size = new System.Drawing.Size(146, 20);
            this.IdNumberTB.TabIndex = 10;
            // 
            // StudentGridView
            // 
            this.StudentGridView.AllowUserToAddRows = false;
            this.StudentGridView.AllowUserToDeleteRows = false;
            this.StudentGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StudentGridView.Location = new System.Drawing.Point(114, 46);
            this.StudentGridView.Name = "StudentGridView";
            this.StudentGridView.ReadOnly = true;
            this.StudentGridView.Size = new System.Drawing.Size(572, 263);
            this.StudentGridView.TabIndex = 8;
            this.StudentGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StudentGridView_CellClick);
            // 
            // DeleteStudentBtn
            // 
            this.DeleteStudentBtn.Location = new System.Drawing.Point(565, 382);
            this.DeleteStudentBtn.Name = "DeleteStudentBtn";
            this.DeleteStudentBtn.Size = new System.Drawing.Size(97, 23);
            this.DeleteStudentBtn.TabIndex = 5;
            this.DeleteStudentBtn.Text = "Delete";
            this.DeleteStudentBtn.UseVisualStyleBackColor = true;
            this.DeleteStudentBtn.Click += new System.EventHandler(this.DeleteStudentBtn_Click);
            // 
            // UpdateStudentBtn
            // 
            this.UpdateStudentBtn.Location = new System.Drawing.Point(565, 353);
            this.UpdateStudentBtn.Name = "UpdateStudentBtn";
            this.UpdateStudentBtn.Size = new System.Drawing.Size(97, 23);
            this.UpdateStudentBtn.TabIndex = 6;
            this.UpdateStudentBtn.Text = "Update";
            this.UpdateStudentBtn.UseVisualStyleBackColor = true;
            this.UpdateStudentBtn.Click += new System.EventHandler(this.UpdateStudentBtn_Click);
            // 
            // AddSTudentBtn
            // 
            this.AddSTudentBtn.Location = new System.Drawing.Point(565, 324);
            this.AddSTudentBtn.Name = "AddSTudentBtn";
            this.AddSTudentBtn.Size = new System.Drawing.Size(97, 23);
            this.AddSTudentBtn.TabIndex = 7;
            this.AddSTudentBtn.Text = "Add ";
            this.AddSTudentBtn.UseVisualStyleBackColor = true;
            this.AddSTudentBtn.Click += new System.EventHandler(this.AddSTudentBtn_Click);
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GenderCB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.NameTB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.IdNumberTB);
            this.Controls.Add(this.StudentGridView);
            this.Controls.Add(this.DeleteStudentBtn);
            this.Controls.Add(this.UpdateStudentBtn);
            this.Controls.Add(this.AddSTudentBtn);
            this.Name = "StudentForm";
            this.Text = "StudentForm";
            ((System.ComponentModel.ISupportInitialize)(this.StudentGridView)).EndInit();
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
    }
}