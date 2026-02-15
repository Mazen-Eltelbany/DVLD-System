namespace DVLD_Project
{
    partial class FrmScheduleTest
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
            this.ucScheduleTest1 = new DVLD_Project.Tests.Controls.ucScheduleTest();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Tai Le", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(271, 460);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(116, 37);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_1);
            // 
            // ucScheduleTest1
            // 
            this.ucScheduleTest1.Location = new System.Drawing.Point(2, -1);
            this.ucScheduleTest1.Name = "ucScheduleTest1";
            this.ucScheduleTest1.Size = new System.Drawing.Size(635, 524);
            this.ucScheduleTest1.TabIndex = 0;
            this.ucScheduleTest1.TestTypeID = TestsType_BussinessLayer.clsTestsType.enTestType.VisionTest;
            this.ucScheduleTest1.Load += new System.EventHandler(this.ucScheduleTest1_Load);
            // 
            // FrmVisionTestAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 509);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ucScheduleTest1);
            this.Name = "FrmVisionTestAppointment";
            this.Text = "TestAppointment";
            this.Load += new System.EventHandler(this.FrmVisionTestAppointment_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Tests.Controls.ucScheduleTest ucScheduleTest1;
        private System.Windows.Forms.Button btnClose;
    }
}