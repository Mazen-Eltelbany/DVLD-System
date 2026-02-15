using LDL_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test_BussinessLayer;
using TestAppointement_Bussiness;
using TestsType_BussinessLayer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace DVLD_Project
{
    public partial class FrmTakeTest : Form
    {
        private int _appointmentid;
        private clsTestsType.enTestType _TestType;
        private int _TestID = -1;
        private clsTest _Test;
        public FrmTakeTest(int appointmentid, clsTestsType.enTestType testtype)
        {
            InitializeComponent();
            _appointmentid = appointmentid;
            _TestType = testtype;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save? After that you cannot change the Pass/Fail results after you save?.",
                     "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No
            )
            {
                return;
            }
            _Test.TestAppointmentID = _appointmentid;
            _Test.TestResult = rdPass.Checked;
            _Test.Notes = txtNotes.Text.Trim();
            _Test.CUID = clsGlobal.user.UserID;
            if (_Test.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmTakeTest_Load(object sender, EventArgs e)
        {
            ucScheduledTest1.TestTypeID = _TestType;
            ucScheduledTest1.LoadInfo(_appointmentid);
            if (ucScheduledTest1.TestAppointmentID == -1)
            {
                btnSave.Enabled= false;
            }
            else 
            {
                btnSave.Enabled= true;
            }
            int _testid = ucScheduledTest1.TestID;
            if (_testid != -1)
            {
                _Test = clsTest.Find(_testid);
                if (_Test.TestResult)
                {
                    rdPass.Checked=true;
                }
                else
                {
                    rdFail.Checked=false;
                }
                txtNotes.Text = _Test.Notes;
                lblUserMessage.Visible=false;
                rdFail.Enabled=false;
                rdPass.Enabled=false;
            }
            else
            {
                _Test=new clsTest();
            }
        }

        private void rdPass_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ucScheduledTest1_Load(object sender, EventArgs e)
        {

        }

        private void lblUserMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
