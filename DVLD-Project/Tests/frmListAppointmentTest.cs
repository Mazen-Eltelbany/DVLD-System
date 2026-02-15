using Applications_BussinessLayer;
using LDL_BussinessLayer;
using LocalDrivingLicense_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test_BussinessLayer;
using TestAppointement_Bussiness;
using TestsType_BussinessLayer;

namespace DVLD_Project
{
    public partial class frmListAppointmentTest : Form
    {
        private DataTable _dt;
        private int _LDLAppID;
        private clsTestsType.enTestType _TestType = clsTestsType.enTestType.VisionTest;
        public frmListAppointmentTest(int ldlappid,clsTestsType.enTestType testtype)
        {
            InitializeComponent();
            _LDLAppID = ldlappid;
            _TestType = testtype;
        }
        private void updatepassedtesttext()
        {
            
        }
        private void frmVisionTest_Load(object sender, EventArgs e)
        {
            ucDriverLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLAppID);
            _RefreshList();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsLDLApplication ldl = clsLDLApplication.Find(_LDLAppID);
            if (ldl.IsThereAnActiveScheduledTest(_TestType))
            {

                MessageBox.Show("Person Already have an active appointment for this test, You cannot add new appointment", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsTest LastTest = ldl.GetLastTestPerTestType(_TestType);
            if (LastTest == null)
            {
                FrmScheduleTest frm = new FrmScheduleTest(_LDLAppID, _TestType);
                frm.ShowDialog();
                frmVisionTest_Load(null, null);
                return;
            }
            if (LastTest.TestResult == true)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FrmScheduleTest frm2 = new FrmScheduleTest
                (LastTest.TestAppointmentInfo.LDLAppID, _TestType);
            frm2.ShowDialog();
            frmVisionTest_Load(null, null);

        }
        private void _RefreshList()
        {
            dgvappointments.DataSource = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LDLAppID,_TestType);
            if (dgvappointments.Columns.Count >= 4)
            {
                dgvappointments.Columns[0].HeaderText = "Appointment ID";
                dgvappointments.Columns[1].HeaderText = "Appointment Date";
                dgvappointments.Columns[2].HeaderText = "Paid Fees";
                dgvappointments.Columns[3].HeaderText = "Is Locked";
            }

        }
        private void dgvappointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int testappointmentid = (int)dgvappointments.CurrentRow.Cells[0].Value;
            FrmScheduleTest frm = new FrmScheduleTest(_LDLAppID, _TestType, testappointmentid);
            frm.ShowDialog();
            frmVisionTest_Load(null, null);
        }

      
        private void dgvappointments_SelectionChanged(object sender, EventArgs e)
        {
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
        }

        private void ucDriverLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {

        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int testappointmentid = (int)dgvappointments.CurrentRow.Cells[0].Value;
            FrmTakeTest frm = new FrmTakeTest(testappointmentid, _TestType);
            frm.ShowDialog();
            frmVisionTest_Load(null, null);
        }
    }
}
