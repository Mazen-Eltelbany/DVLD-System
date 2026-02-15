using Applications_BussinessLayer;
using DVLD_Bussiness;
using LDL_BussinessLayer;
using License_BussinessLayer;
using LicenseClasses;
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

namespace DVLD_Project
{
    public partial class frmIssueLicenseFirstTime : Form
    {
        private clsLDLApplication _LDLApp;
        private int _LDLAPPID;
        public frmIssueLicenseFirstTime(int ldlappid)
        {
            InitializeComponent();
            _LDLAPPID = ldlappid;
        }
     

        private void btnSave_Click(object sender, EventArgs e)
        {
            int licenseid = _LDLApp.IssueLicenseForTheFirtTime(txtNotes.Text, clsGlobal.user.UserID);
            if (licenseid != -1)
            {
                MessageBox.Show("License Issued Successfully with License ID = " +licenseid.ToString(),
"Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("License Was not Issued ! ",
 "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void _LoadData()
        {
        }

        private void frmIssueLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();
            _LDLApp = clsLDLApplication.Find(_LDLAPPID);
            if (_LDLApp == null)
            {
                MessageBox.Show("No Applicaiton with ID=" +_LDLAPPID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            if (!_LDLApp.PassedAllTests())
            {
                MessageBox.Show("Person Should Pass All Tests First.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            int licenseid=_LDLApp.GetActiveLicenseID();
            if (licenseid != -1)
            {

                MessageBox.Show("Person already has License before with License ID=" +licenseid.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;

            }

            ucDriverLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLAPPID);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
