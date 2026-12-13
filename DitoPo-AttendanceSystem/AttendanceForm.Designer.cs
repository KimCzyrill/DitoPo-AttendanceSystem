namespace DitoPo_AttendanceSystem
{
    partial class AttendanceForm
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
            this.dgvStudentList = new System.Windows.Forms.DataGridView();
            this.SRBtn = new System.Windows.Forms.Button();
            this.dtpTimeIn = new System.Windows.Forms.DateTimePicker();
            this.SubjectCb = new System.Windows.Forms.ComboBox();
            this.BtnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvStudentList
            // 
            this.dgvStudentList.AllowUserToAddRows = false;
            this.dgvStudentList.AllowUserToDeleteRows = false;
            this.dgvStudentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentList.Location = new System.Drawing.Point(29, 122);
            this.dgvStudentList.Name = "dgvStudentList";
            this.dgvStudentList.ReadOnly = true;
            this.dgvStudentList.Size = new System.Drawing.Size(740, 271);
            this.dgvStudentList.TabIndex = 0;
            // 
            // SRBtn
            // 
            this.SRBtn.Location = new System.Drawing.Point(694, 415);
            this.SRBtn.Name = "SRBtn";
            this.SRBtn.Size = new System.Drawing.Size(75, 23);
            this.SRBtn.TabIndex = 1;
            this.SRBtn.Text = "Save";
            this.SRBtn.UseVisualStyleBackColor = true;
            this.SRBtn.Click += new System.EventHandler(this.SRBtn_Click);
            // 
            // dtpTimeIn
            // 
            this.dtpTimeIn.Location = new System.Drawing.Point(220, 86);
            this.dtpTimeIn.Name = "dtpTimeIn";
            this.dtpTimeIn.Size = new System.Drawing.Size(180, 20);
            this.dtpTimeIn.TabIndex = 2;
            // 
            // SubjectCb
            // 
            this.SubjectCb.FormattingEnabled = true;
            this.SubjectCb.Location = new System.Drawing.Point(29, 84);
            this.SubjectCb.Name = "SubjectCb";
            this.SubjectCb.Size = new System.Drawing.Size(185, 21);
            this.SubjectCb.TabIndex = 3;
            // 
            // BtnLoad
            // 
            this.BtnLoad.Location = new System.Drawing.Point(694, 86);
            this.BtnLoad.Name = "BtnLoad";
            this.BtnLoad.Size = new System.Drawing.Size(75, 23);
            this.BtnLoad.TabIndex = 4;
            this.BtnLoad.Text = "Load";
            this.BtnLoad.UseVisualStyleBackColor = true;
            this.BtnLoad.Click += new System.EventHandler(this.BtnLoad_Click);
            // 
            // AttendanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnLoad);
            this.Controls.Add(this.SubjectCb);
            this.Controls.Add(this.dtpTimeIn);
            this.Controls.Add(this.SRBtn);
            this.Controls.Add(this.dgvStudentList);
            this.Name = "AttendanceForm";
            this.Text = "AttendanceForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvStudentList;
        private System.Windows.Forms.Button SRBtn;
        private System.Windows.Forms.DateTimePicker dtpTimeIn;
        private System.Windows.Forms.ComboBox SubjectCb;
        private System.Windows.Forms.Button BtnLoad;
    }
}