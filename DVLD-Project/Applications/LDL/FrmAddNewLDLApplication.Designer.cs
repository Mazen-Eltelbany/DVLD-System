namespace DVLD_Project
{
    partial class FrmAddNewLDLApplication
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.PersonInfotab = new System.Windows.Forms.TabPage();
            this.nextbtn = new System.Windows.Forms.Button();
            this.AppInfotab = new System.Windows.Forms.TabPage();
            this.label9 = new System.Windows.Forms.Label();
            this.cbClasses = new System.Windows.Forms.ComboBox();
            this.lbUserName = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbFees = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.closebtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            this.lbtitle = new System.Windows.Forms.Label();
            this.ucPersonInfoFilter1 = new DVLD_Project.Peoples.UCPersonInfoFilter();
            this.tabControl1.SuspendLayout();
            this.PersonInfotab.SuspendLayout();
            this.AppInfotab.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.PersonInfotab);
            this.tabControl1.Controls.Add(this.AppInfotab);
            this.tabControl1.Location = new System.Drawing.Point(-2, 80);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(949, 455);
            this.tabControl1.TabIndex = 0;
            // 
            // PersonInfotab
            // 
            this.PersonInfotab.Controls.Add(this.ucPersonInfoFilter1);
            this.PersonInfotab.Controls.Add(this.nextbtn);
            this.PersonInfotab.Location = new System.Drawing.Point(4, 25);
            this.PersonInfotab.Name = "PersonInfotab";
            this.PersonInfotab.Padding = new System.Windows.Forms.Padding(3);
            this.PersonInfotab.Size = new System.Drawing.Size(941, 426);
            this.PersonInfotab.TabIndex = 0;
            this.PersonInfotab.Text = "Person Info";
            this.PersonInfotab.UseVisualStyleBackColor = true;
            // 
            // nextbtn
            // 
            this.nextbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextbtn.Location = new System.Drawing.Point(816, 384);
            this.nextbtn.Name = "nextbtn";
            this.nextbtn.Size = new System.Drawing.Size(82, 36);
            this.nextbtn.TabIndex = 1;
            this.nextbtn.Text = "Next";
            this.nextbtn.UseVisualStyleBackColor = true;
            this.nextbtn.Click += new System.EventHandler(this.nextbtn_Click);
            // 
            // AppInfotab
            // 
            this.AppInfotab.Controls.Add(this.label9);
            this.AppInfotab.Controls.Add(this.cbClasses);
            this.AppInfotab.Controls.Add(this.lbUserName);
            this.AppInfotab.Controls.Add(this.label7);
            this.AppInfotab.Controls.Add(this.lbFees);
            this.AppInfotab.Controls.Add(this.label5);
            this.AppInfotab.Controls.Add(this.lbDate);
            this.AppInfotab.Controls.Add(this.label3);
            this.AppInfotab.Controls.Add(this.lbID);
            this.AppInfotab.Controls.Add(this.label1);
            this.AppInfotab.Location = new System.Drawing.Point(4, 25);
            this.AppInfotab.Name = "AppInfotab";
            this.AppInfotab.Padding = new System.Windows.Forms.Padding(3);
            this.AppInfotab.Size = new System.Drawing.Size(928, 404);
            this.AppInfotab.TabIndex = 1;
            this.AppInfotab.Text = "Application Info";
            this.AppInfotab.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(70, 299);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(120, 26);
            this.label9.TabIndex = 9;
            this.label9.Text = "Created By:";
            // 
            // cbClasses
            // 
            this.cbClasses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClasses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbClasses.FormattingEnabled = true;
            this.cbClasses.Location = new System.Drawing.Point(287, 179);
            this.cbClasses.Name = "cbClasses";
            this.cbClasses.Size = new System.Drawing.Size(352, 28);
            this.cbClasses.TabIndex = 8;
            // 
            // lbUserName
            // 
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUserName.Location = new System.Drawing.Point(283, 299);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(29, 20);
            this.lbUserName.TabIndex = 7;
            this.lbUserName.Text = "??";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(70, 237);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(173, 26);
            this.label7.TabIndex = 6;
            this.label7.Text = "Application Fees:";
            // 
            // lbFees
            // 
            this.lbFees.AutoSize = true;
            this.lbFees.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFees.Location = new System.Drawing.Point(283, 243);
            this.lbFees.Name = "lbFees";
            this.lbFees.Size = new System.Drawing.Size(29, 20);
            this.lbFees.TabIndex = 5;
            this.lbFees.Text = "??";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(70, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 26);
            this.label5.TabIndex = 4;
            this.label5.Text = "License Classes:";
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDate.Location = new System.Drawing.Point(283, 125);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(29, 20);
            this.lbDate.TabIndex = 3;
            this.lbDate.Text = "??";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(70, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(177, 26);
            this.label3.TabIndex = 2;
            this.label3.Text = "Application Date:";
            // 
            // lbID
            // 
            this.lbID.AutoSize = true;
            this.lbID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbID.Location = new System.Drawing.Point(283, 64);
            this.lbID.Name = "lbID";
            this.lbID.Size = new System.Drawing.Size(29, 20);
            this.lbID.TabIndex = 1;
            this.lbID.Text = "??";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 26);
            this.label1.TabIndex = 0;
            this.label1.Text = "D.L Application ID:";
            // 
            // closebtn
            // 
            this.closebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closebtn.Location = new System.Drawing.Point(743, 541);
            this.closebtn.Name = "closebtn";
            this.closebtn.Size = new System.Drawing.Size(97, 38);
            this.closebtn.TabIndex = 1;
            this.closebtn.Text = "Close";
            this.closebtn.UseVisualStyleBackColor = true;
            this.closebtn.Click += new System.EventHandler(this.closebtn_Click);
            // 
            // savebtn
            // 
            this.savebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn.Location = new System.Drawing.Point(855, 541);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(92, 38);
            this.savebtn.TabIndex = 2;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // lbtitle
            // 
            this.lbtitle.AutoSize = true;
            this.lbtitle.Font = new System.Drawing.Font("Microsoft Tai Le", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbtitle.Location = new System.Drawing.Point(200, 22);
            this.lbtitle.Name = "lbtitle";
            this.lbtitle.Size = new System.Drawing.Size(608, 43);
            this.lbtitle.TabIndex = 3;
            this.lbtitle.Text = "New Local Driving License Application";
            this.lbtitle.Click += new System.EventHandler(this.lbtitle_Click);
            // 
            // ucPersonInfoFilter1
            // 
            this.ucPersonInfoFilter1.FilterEnabled = true;
            this.ucPersonInfoFilter1.Location = new System.Drawing.Point(6, 6);
            this.ucPersonInfoFilter1.Name = "ucPersonInfoFilter1";
            this.ucPersonInfoFilter1.ShowAddPerson = true;
            this.ucPersonInfoFilter1.Size = new System.Drawing.Size(892, 382);
            this.ucPersonInfoFilter1.TabIndex = 2;
            this.ucPersonInfoFilter1.OnPersonSelected += new System.Action<int>(this.ucPersonInfoFilter1_OnPersonSelected);
            // 
            // FrmAddNewLDLApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 585);
            this.Controls.Add(this.lbtitle);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.closebtn);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmAddNewLDLApplication";
            this.Text = "FrmAddNewLDLApplication";
            this.Load += new System.EventHandler(this.FrmAddNewLDLApplication_Load);
            this.tabControl1.ResumeLayout(false);
            this.PersonInfotab.ResumeLayout(false);
            this.AppInfotab.ResumeLayout(false);
            this.AppInfotab.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage PersonInfotab;
        private System.Windows.Forms.TabPage AppInfotab;
        private System.Windows.Forms.Button nextbtn;
        private System.Windows.Forms.Button closebtn;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbClasses;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbFees;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbtitle;
        private Peoples.UCPersonInfoFilter ucPersonInfoFilter1;
    }
}