namespace DVLD_Project
{
    partial class AddUpdatePersonForm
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
            this.ucAddUser1 = new DVLD_Project.ucAddUser();
            this.ep1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ep1)).BeginInit();
            this.SuspendLayout();
            // 
            // ucAddUser1
            // 
            this.ucAddUser1.Address = "";
            this.ucAddUser1.Countrycb = -1;
            this.ucAddUser1.DOB = new System.DateTime(2008, 12, 31, 0, 0, 0, 0);
            this.ucAddUser1.Email = "";
            this.ucAddUser1.FirstName = "";
            this.ucAddUser1.Gender = "Male";
            this.ucAddUser1.ImagePath = "D:\\Projects\\male.png";
            this.ucAddUser1.LastName = "";
            this.ucAddUser1.Location = new System.Drawing.Point(-1, 1);
            this.ucAddUser1.Mainlb = "";
            this.ucAddUser1.Name = "ucAddUser1";
            this.ucAddUser1.Nationalno = "";
            this.ucAddUser1.PersonID = -1;
            this.ucAddUser1.Phone = "";
            this.ucAddUser1.SecondName = "";
            this.ucAddUser1.Size = new System.Drawing.Size(802, 450);
            this.ucAddUser1.TabIndex = 0;
            this.ucAddUser1.ThirdName = "";
            this.ucAddUser1.Load += new System.EventHandler(this.ucAddUser1_Load);
            this.ucAddUser1.Validating += new System.ComponentModel.CancelEventHandler(this.ucAddUser1_Validating);
            // 
            // ep1
            // 
            this.ep1.ContainerControl = this;
            // 
            // AddUpdatePersonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ucAddUser1);
            this.Name = "AddUpdatePersonForm";
            this.Text = "AddPersonForm";
            this.Load += new System.EventHandler(this.AddPersonForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ep1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ucAddUser ucAddUser1;
        private System.Windows.Forms.ErrorProvider ep1;
    }
}