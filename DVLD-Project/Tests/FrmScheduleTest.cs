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
using TestAppointement_Bussiness;
using TestsType_BussinessLayer;

namespace DVLD_Project
{
    public partial class FrmScheduleTest : Form
    {
        private int _LDLID = -1;
        private clsTestsType.enTestType _TestTypeID = clsTestsType.enTestType.VisionTest;
        private int _AppointmentID = -1;

        public FrmScheduleTest(int ldlappid, clsTestsType.enTestType testtypeid, int testappointmentid=-1)
        {

            InitializeComponent();
            this._LDLID = ldlappid;
            this._TestTypeID = testtypeid;
            this._AppointmentID = testappointmentid;
        }
        private void FrmVisionTestAppointment_Load(object sender, EventArgs e)
        {
            ucScheduleTest1.TestTypeID = _TestTypeID;
            ucScheduleTest1.LoadInfo(_LDLID,_AppointmentID);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ucScheduleTest1_Load(object sender, EventArgs e)
        {

        }
    }
}
