using DVLD_Project.Properties;
using LocalDrivingLicense_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test_BussinessLayer;
using TestAppointement_Bussiness;
using TestsType_BussinessLayer;

namespace DVLD_Project.Tests.Controls
{
    public partial class ucScheduledTest : UserControl
    {
        private clsTestsType.enTestType _testtypeid;
        private int _testid=-1;
        private int _LDLAppID = -1;
        private clsLDLApplication _LDLApp;
        private int _TestAppointmentID = -1;
        private clsTestAppointment _TestAppointment;
        
        public clsTestsType.enTestType TestTypeID
        {
            get { return _testtypeid; }
            set
            {
                _testtypeid = value;
                switch (_testtypeid)
                {

                    case clsTestsType.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            break;
                        }

                    case clsTestsType.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            break;
                        }
                    case clsTestsType.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            break;
                        }
                }
            }
        }
        public int TestAppointmentID
        {
            get
            {
                return _TestAppointmentID;
            }
        }
        public int TestID
        {
            get
            {
                return _testid;
            }
        }
        public void LoadInfo(int TestAppointmentID)
        {
            _TestAppointmentID=TestAppointmentID;
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No  Appointment ID = " + _TestAppointmentID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }
            _testid = _TestAppointment.TestID;
            _LDLAppID= _TestAppointment.LDLAppID;
            _LDLApp = clsLDLApplication.Find(_LDLAppID);
            if (_LDLApp == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LDLAppID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblLocalDrivingLicenseAppID.Text= _LDLAppID.ToString();
            lblDrivingClass.Text = _LDLApp.LicenseClassInfo.className;
            lblFullName.Text = _LDLApp.ApplicantFullName;
            lblTrial.Text = _LDLApp.TotalTrialsPerTest(TestTypeID).ToString();
            lblDate.Text = _TestAppointment.AppointmentDate.ToString("f");
            lblFees.Text=_TestAppointment.PaidFees.ToString();
            lblTestID.Text = (_TestAppointment.TestID == -1) ? "Not Taken Yet" : _TestAppointment.TestID.ToString();


        }

        public ucScheduledTest()
        {
            InitializeComponent();
        }

        private void gbTestType_Enter(object sender, EventArgs e)
        {

        }
    }
}
