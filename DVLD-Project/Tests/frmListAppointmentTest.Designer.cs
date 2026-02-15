namespace DVLD_Project
{
    partial class frmListAppointmentTest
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
            this.dgvappointments = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.retakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAdd = new System.Windows.Forms.Button();
            this.ucDriverLicenseApplicationInfo1 = new DVLD_Project.LDL.ucDriverLicenseApplicationInfo();
            ((System.ComponentModel.ISupportInitialize)(this.dgvappointments)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvappointments
            // 
            this.dgvappointments.AllowUserToAddRows = false;
            this.dgvappointments.AllowUserToDeleteRows = false;
            this.dgvappointments.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvappointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvappointments.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvappointments.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvappointments.Location = new System.Drawing.Point(0, 450);
            this.dgvappointments.Name = "dgvappointments";
            this.dgvappointments.ReadOnly = true;
            this.dgvappointments.RowHeadersWidth = 51;
            this.dgvappointments.RowTemplate.Height = 24;
            this.dgvappointments.Size = new System.Drawing.Size(985, 147);
            this.dgvappointments.TabIndex = 1;
            this.dgvappointments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvappointments_CellContentClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.retakeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(211, 80);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // retakeTestToolStripMenuItem
            // 
            this.retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
            this.retakeTestToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.retakeTestToolStripMenuItem.Text = "Take Test";
            this.retakeTestToolStripMenuItem.Click += new System.EventHandler(this.retakeTestToolStripMenuItem_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(804, 413);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(169, 31);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add Appointment";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ucDriverLicenseApplicationInfo1
            // 
            this.ucDriverLicenseApplicationInfo1.Location = new System.Drawing.Point(0, -1);
            this.ucDriverLicenseApplicationInfo1.Name = "ucDriverLicenseApplicationInfo1";
            this.ucDriverLicenseApplicationInfo1.Size = new System.Drawing.Size(973, 408);
            this.ucDriverLicenseApplicationInfo1.TabIndex = 3;
            this.ucDriverLicenseApplicationInfo1.Load += new System.EventHandler(this.ucDriverLicenseApplicationInfo1_Load);
            // 
            // frmVisionTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 597);
            this.Controls.Add(this.dgvappointments);
            this.Controls.Add(this.ucDriverLicenseApplicationInfo1);
            this.Controls.Add(this.btnAdd);
            this.Name = "frmVisionTest";
            this.Text = "Test";
            this.Load += new System.EventHandler(this.frmVisionTest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvappointments)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvappointments;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem retakeTestToolStripMenuItem;
        private LDL.ucDriverLicenseApplicationInfo ucDriverLicenseApplicationInfo1;
    }
}