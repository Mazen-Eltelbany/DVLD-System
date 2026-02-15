namespace DVLD_Project.Applications.LDL
{
    partial class frmLDLAppInfo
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
            this.btnClose = new System.Windows.Forms.Button();
            this.ucDriverLicenseApplicationInfo1 = new DVLD_Project.LDL.ucDriverLicenseApplicationInfo();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(865, 389);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 34);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ucDriverLicenseApplicationInfo1
            // 
            this.ucDriverLicenseApplicationInfo1.Location = new System.Drawing.Point(2, 0);
            this.ucDriverLicenseApplicationInfo1.Name = "ucDriverLicenseApplicationInfo1";
            this.ucDriverLicenseApplicationInfo1.Size = new System.Drawing.Size(989, 394);
            this.ucDriverLicenseApplicationInfo1.TabIndex = 0;
            this.ucDriverLicenseApplicationInfo1.Load += new System.EventHandler(this.ucDriverLicenseApplicationInfo1_Load);
            // 
            // frmLDLAppInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(991, 435);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucDriverLicenseApplicationInfo1);
            this.Name = "frmLDLAppInfo";
            this.Text = "frmLDLAppInfo";
            this.Load += new System.EventHandler(this.frmLDLAppInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD_Project.LDL.ucDriverLicenseApplicationInfo ucDriverLicenseApplicationInfo1;
        private System.Windows.Forms.Button btnClose;
    }
}