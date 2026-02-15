namespace DVLD_Project
{
    partial class frmLicenseHistory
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
            this.ucPersonInfoFilter1 = new DVLD_Project.Peoples.UCPersonInfoFilter();
            this.ucDriverLicenses1 = new DVLD_Project.License.Control.ucDriverLicenses();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ucPersonInfoFilter1
            // 
            this.ucPersonInfoFilter1.FilterEnabled = true;
            this.ucPersonInfoFilter1.Location = new System.Drawing.Point(-2, -1);
            this.ucPersonInfoFilter1.Name = "ucPersonInfoFilter1";
            this.ucPersonInfoFilter1.ShowAddPerson = true;
            this.ucPersonInfoFilter1.Size = new System.Drawing.Size(901, 390);
            this.ucPersonInfoFilter1.TabIndex = 2;
            this.ucPersonInfoFilter1.OnPersonSelected += new System.Action<int>(this.ucPersonInfoFilter1_OnPersonSelected);
            // 
            // ucDriverLicenses1
            // 
            this.ucDriverLicenses1.Location = new System.Drawing.Point(-12, 358);
            this.ucDriverLicenses1.Name = "ucDriverLicenses1";
            this.ucDriverLicenses1.Size = new System.Drawing.Size(1067, 337);
            this.ucDriverLicenses1.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(908, 658);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 37);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1055, 707);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucDriverLicenses1);
            this.Controls.Add(this.ucPersonInfoFilter1);
            this.Name = "frmLicenseHistory";
            this.Text = "frmLicenseHistory";
            this.Load += new System.EventHandler(this.frmLicenseHistory_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private Peoples.UCPersonInfoFilter ucPersonInfoFilter1;
        private License.Control.ucDriverLicenses ucDriverLicenses1;
        private System.Windows.Forms.Button btnClose;
    }
}