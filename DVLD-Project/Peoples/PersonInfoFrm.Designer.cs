namespace DVLD_Project
{
    partial class PersonInfoFrm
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
            this.mainLb = new System.Windows.Forms.Label();
            this.ucPersonInfo1 = new DVLD_Project.UCPersonInfo();
            this.SuspendLayout();
            // 
            // mainLb
            // 
            this.mainLb.AutoSize = true;
            this.mainLb.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainLb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.mainLb.Location = new System.Drawing.Point(322, 9);
            this.mainLb.Name = "mainLb";
            this.mainLb.Size = new System.Drawing.Size(217, 37);
            this.mainLb.TabIndex = 30;
            this.mainLb.Text = "Person Details";
            // 
            // ucPersonInfo1
            // 
            this.ucPersonInfo1.Country = "label3";
            this.ucPersonInfo1.Location = new System.Drawing.Point(-1, 2);
            this.ucPersonInfo1.Name = "ucPersonInfo1";
            this.ucPersonInfo1.PersonID = -1;
            this.ucPersonInfo1.Size = new System.Drawing.Size(909, 371);
            this.ucPersonInfo1.TabIndex = 0;
            this.ucPersonInfo1.Load += new System.EventHandler(this.ucPersonInfo1_Load);
            // 
            // PersonInfoFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 385);
            this.Controls.Add(this.mainLb);
            this.Controls.Add(this.ucPersonInfo1);
            this.Name = "PersonInfoFrm";
            this.Text = "PersonInfoFrm";
            this.Load += new System.EventHandler(this.PersonInfoFrm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UCPersonInfo ucPersonInfo1;
        private System.Windows.Forms.Label mainLb;
    }
}