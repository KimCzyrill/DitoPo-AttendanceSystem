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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ClassGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // AddClassBtn
            // 
            this.AddClassBtn.BackColor = System.Drawing.Color.Green;
            this.AddClassBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.AddClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddClassBtn.ForeColor = System.Drawing.Color.White;
            this.AddClassBtn.Location = new System.Drawing.Point(529, 52);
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
            this.ClassGridView.Size = new System.Drawing.Size(607, 263);
            this.ClassGridView.TabIndex = 1;
            this.ClassGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClassGridView_CellClick);
            // 
            // UpdateClassBtn
            // 
            this.UpdateClassBtn.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.UpdateClassBtn.FlatAppearance.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.UpdateClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpdateClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateClassBtn.ForeColor = System.Drawing.Color.White;
            this.UpdateClassBtn.Location = new System.Drawing.Point(528, 80);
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
            this.DeleteClassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteClassBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteClassBtn.ForeColor = System.Drawing.Color.White;
            this.DeleteClassBtn.Location = new System.Drawing.Point(528, 109);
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
            this.SectionTB.Location = new System.Drawing.Point(82, 114);
            this.SectionTB.Multiline = true;
            this.SectionTB.Name = "SectionTB";
            this.SectionTB.Size = new System.Drawing.Size(136, 20);
            this.SectionTB.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Grade:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 119);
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
            this.GracdeCB.Location = new System.Drawing.Point(81, 83);
            this.GracdeCB.Name = "GracdeCB";
            this.GracdeCB.Size = new System.Drawing.Size(245, 24);
            this.GracdeCB.TabIndex = 4;
            // 
            // SubjectTB
            // 
            this.SubjectTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SubjectTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SubjectTB.Font = new System.Drawing.Font("Arial Narrow", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubjectTB.Location = new System.Drawing.Point(81, 52);
            this.SubjectTB.Multiline = true;
            this.SubjectTB.Name = "SubjectTB";
            this.SubjectTB.Size = new System.Drawing.Size(420, 20);
            this.SubjectTB.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 57);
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
            this.groupBox1.Location = new System.Drawing.Point(12, 66);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(645, 342);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            // 
            // SearchTB
            // 
            this.SearchTB.BackColor = System.Drawing.SystemColors.ControlLight;
            this.SearchTB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SearchTB.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchTB.Location = new System.Drawing.Point(19, 19);
            this.SearchTB.Multiline = true;
            this.SearchTB.Name = "SearchTB";
            this.SearchTB.Size = new System.Drawing.Size(526, 25);
            this.SearchTB.TabIndex = 6;
            // 
            // SearchBtn
            // 
            this.SearchBtn.BackColor = System.Drawing.Color.DarkGreen;
            this.SearchBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.SearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SearchBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SearchBtn.ForeColor = System.Drawing.Color.White;
            this.SearchBtn.Location = new System.Drawing.Point(551, 19);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(75, 25);
            this.SearchBtn.TabIndex = 7;
            this.SearchBtn.Text = "SEARCH";
            this.SearchBtn.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.UpdateClassBtn);
            this.groupBox2.Controls.Add(this.GracdeCB);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.SubjectTB);
            this.groupBox2.Controls.Add(this.DeleteClassBtn);
            this.groupBox2.Controls.Add(this.SectionTB);
            this.groupBox2.Controls.Add(this.AddClassBtn);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 414);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(645, 156);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(25, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(190, 32);
            this.label6.TabIndex = 9;
            this.label6.Text = "Class Record";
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
            // ClassForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(669, 582);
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
    }
}