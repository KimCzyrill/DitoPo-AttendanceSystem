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
            ((System.ComponentModel.ISupportInitialize)(this.ClassGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // AddClassBtn
            // 
            this.AddClassBtn.Location = new System.Drawing.Point(467, 363);
            this.AddClassBtn.Name = "AddClassBtn";
            this.AddClassBtn.Size = new System.Drawing.Size(97, 23);
            this.AddClassBtn.TabIndex = 0;
            this.AddClassBtn.Text = "Add ";
            this.AddClassBtn.UseVisualStyleBackColor = true;
            this.AddClassBtn.Click += new System.EventHandler(this.AddClassBtn_Click);
            // 
            // ClassGridView
            // 
            this.ClassGridView.AllowUserToAddRows = false;
            this.ClassGridView.AllowUserToDeleteRows = false;
            this.ClassGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ClassGridView.Location = new System.Drawing.Point(45, 53);
            this.ClassGridView.Name = "ClassGridView";
            this.ClassGridView.ReadOnly = true;
            this.ClassGridView.Size = new System.Drawing.Size(538, 263);
            this.ClassGridView.TabIndex = 1;
            this.ClassGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClassGridView_CellClick);
            // 
            // UpdateClassBtn
            // 
            this.UpdateClassBtn.Location = new System.Drawing.Point(467, 392);
            this.UpdateClassBtn.Name = "UpdateClassBtn";
            this.UpdateClassBtn.Size = new System.Drawing.Size(97, 23);
            this.UpdateClassBtn.TabIndex = 0;
            this.UpdateClassBtn.Text = "Update";
            this.UpdateClassBtn.UseVisualStyleBackColor = true;
            this.UpdateClassBtn.Click += new System.EventHandler(this.UpdateClassBtn_Click);
            // 
            // DeleteClassBtn
            // 
            this.DeleteClassBtn.Location = new System.Drawing.Point(467, 421);
            this.DeleteClassBtn.Name = "DeleteClassBtn";
            this.DeleteClassBtn.Size = new System.Drawing.Size(97, 23);
            this.DeleteClassBtn.TabIndex = 0;
            this.DeleteClassBtn.Text = "Delete";
            this.DeleteClassBtn.UseVisualStyleBackColor = true;
            this.DeleteClassBtn.Click += new System.EventHandler(this.DeleteClassBtn_Click);
            // 
            // SectionTB
            // 
            this.SectionTB.Location = new System.Drawing.Point(277, 415);
            this.SectionTB.Name = "SectionTB";
            this.SectionTB.Size = new System.Drawing.Size(58, 20);
            this.SectionTB.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 421);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Grade:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(225, 422);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Section:";
            // 
            // GracdeCB
            // 
            this.GracdeCB.FormattingEnabled = true;
            this.GracdeCB.Location = new System.Drawing.Point(75, 414);
            this.GracdeCB.Name = "GracdeCB";
            this.GracdeCB.Size = new System.Drawing.Size(121, 21);
            this.GracdeCB.TabIndex = 4;
            // 
            // SubjectTB
            // 
            this.SubjectTB.Location = new System.Drawing.Point(75, 376);
            this.SubjectTB.Name = "SubjectTB";
            this.SubjectTB.Size = new System.Drawing.Size(348, 20);
            this.SubjectTB.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 383);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Subject:";
            // 
            // ClassForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 462);
            this.Controls.Add(this.GracdeCB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.SubjectTB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SectionTB);
            this.Controls.Add(this.ClassGridView);
            this.Controls.Add(this.DeleteClassBtn);
            this.Controls.Add(this.UpdateClassBtn);
            this.Controls.Add(this.AddClassBtn);
            this.Name = "ClassForm";
            this.Text = "ClassForm";
            ((System.ComponentModel.ISupportInitialize)(this.ClassGridView)).EndInit();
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
    }
}