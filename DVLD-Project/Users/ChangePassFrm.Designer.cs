namespace DVLD_Project
{
    partial class ChangePassFrm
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
            this.components = new System.ComponentModel.Container();
            this.lbCP = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cptxt = new System.Windows.Forms.TextBox();
            this.txtnp = new System.Windows.Forms.TextBox();
            this.txtConfirmPass = new System.Windows.Forms.TextBox();
            this.ep1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtcp = new System.Windows.Forms.TextBox();
            this.txtNPass = new System.Windows.Forms.TextBox();
            this.txtConfirmP = new System.Windows.Forms.TextBox();
            this.Closebtn = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.ucUserInfo1 = new DVLD_Project.UCUserInfo();
            ((System.ComponentModel.ISupportInitialize)(this.ep1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbCP
            // 
            this.lbCP.AutoSize = true;
            this.lbCP.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCP.Location = new System.Drawing.Point(174, 489);
            this.lbCP.Name = "lbCP";
            this.lbCP.Size = new System.Drawing.Size(156, 22);
            this.lbCP.TabIndex = 1;
            this.lbCP.Text = "Current Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(174, 535);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "New Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(174, 576);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 22);
            this.label3.TabIndex = 3;
            this.label3.Text = "Confirm Pssword:";
            // 
            // cptxt
            // 
            this.cptxt.Location = new System.Drawing.Point(346, 489);
            this.cptxt.Name = "cptxt";
            this.cptxt.Size = new System.Drawing.Size(137, 22);
            this.cptxt.TabIndex = 4;
            this.cptxt.TextChanged += new System.EventHandler(this.cptxt_TextChanged);
            this.cptxt.Validating += new System.ComponentModel.CancelEventHandler(this.cptxt_Validating);
            // 
            // txtnp
            // 
            this.txtnp.Location = new System.Drawing.Point(346, 535);
            this.txtnp.Name = "txtnp";
            this.txtnp.Size = new System.Drawing.Size(137, 22);
            this.txtnp.TabIndex = 5;
            this.txtnp.TextChanged += new System.EventHandler(this.txtnp_TextChanged);
            // 
            // txtConfirmPass
            // 
            this.txtConfirmPass.Location = new System.Drawing.Point(346, 576);
            this.txtConfirmPass.Name = "txtConfirmPass";
            this.txtConfirmPass.Size = new System.Drawing.Size(137, 22);
            this.txtConfirmPass.TabIndex = 6;
            this.txtConfirmPass.TextChanged += new System.EventHandler(this.txtConfirmPass_TextChanged);
            this.txtConfirmPass.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPass_Validating);
            // 
            // ep1
            // 
            this.ep1.ContainerControl = this;
            // 
            // txtcp
            // 
            this.txtcp.Location = new System.Drawing.Point(336, 489);
            this.txtcp.Name = "txtcp";
            this.txtcp.Size = new System.Drawing.Size(137, 22);
            this.txtcp.TabIndex = 4;
            // 
            // txtNPass
            // 
            this.txtNPass.Location = new System.Drawing.Point(336, 535);
            this.txtNPass.Name = "txtNPass";
            this.txtNPass.Size = new System.Drawing.Size(137, 22);
            this.txtNPass.TabIndex = 5;
            // 
            // txtConfirmP
            // 
            this.txtConfirmP.Location = new System.Drawing.Point(336, 576);
            this.txtConfirmP.Name = "txtConfirmP";
            this.txtConfirmP.Size = new System.Drawing.Size(137, 22);
            this.txtConfirmP.TabIndex = 6;
            // 
            // Closebtn
            // 
            this.Closebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Closebtn.Location = new System.Drawing.Point(754, 633);
            this.Closebtn.Name = "Closebtn";
            this.Closebtn.Size = new System.Drawing.Size(110, 34);
            this.Closebtn.TabIndex = 7;
            this.Closebtn.Text = "Close";
            this.Closebtn.UseVisualStyleBackColor = true;
            this.Closebtn.Click += new System.EventHandler(this.Closebtn_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(880, 633);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ucUserInfo1
            // 
            this.ucUserInfo1.Location = new System.Drawing.Point(155, 0);
            this.ucUserInfo1.Margin = new System.Windows.Forms.Padding(4);
            this.ucUserInfo1.Name = "ucUserInfo1";
            this.ucUserInfo1.Size = new System.Drawing.Size(902, 448);
            this.ucUserInfo1.TabIndex = 0;
            this.ucUserInfo1.Load += new System.EventHandler(this.ucUserInfo1_Load);
            // 
            // ChangePassFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1062, 690);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.Closebtn);
            this.Controls.Add(this.txtConfirmPass);
            this.Controls.Add(this.txtnp);
            this.Controls.Add(this.cptxt);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbCP);
            this.Controls.Add(this.ucUserInfo1);
            this.Name = "ChangePassFrm";
            this.Text = "ChangePassFrm";
            this.Load += new System.EventHandler(this.ChangePassFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ep1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UCUserInfo ucUserInfo1;
        private System.Windows.Forms.Label lbCP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox cptxt;
        private System.Windows.Forms.TextBox txtnp;
        private System.Windows.Forms.TextBox txtConfirmPass;
        private System.Windows.Forms.ErrorProvider ep1;
        private System.Windows.Forms.TextBox txtcp;
        private System.Windows.Forms.TextBox txtNPass;
        private System.Windows.Forms.TextBox txtConfirmP;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button Closebtn;
    }
}