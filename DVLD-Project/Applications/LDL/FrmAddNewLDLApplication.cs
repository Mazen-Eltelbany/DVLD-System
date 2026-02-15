using Applications_BussinessLayer;
using DVLD_Bussiness;
using License_BussinessLayer;
using LicenseClasses;
using LocalDrivingLicense_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DVLD_Project
{
    public partial class FrmAddNewLDLApplication : Form
    {
        clsLDLApplication _LDL = new clsLDLApplication();
        int _ldlid=-1;
        private int _SelectedPersonID = -1;
        public enum enMode { New=0,Update=1};
        private enMode _Mode;
        public FrmAddNewLDLApplication()
        {
            InitializeComponent();
            _Mode=enMode.New;
        }
        public FrmAddNewLDLApplication(int ldlid)
        {
            InitializeComponent();
            this._ldlid = ldlid;
            _Mode = enMode.Update;
            
        }
        private void _ResetDefualtValues()
        {
            _LoadDatatToClassesCombo();


            if (_Mode == enMode.New)
            {

                lbtitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LDL = new clsLDLApplication();
                AppInfotab.Enabled = false;

                cbClasses.SelectedIndex = 2;
                lbFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees.ToString();
                lbDate.Text = DateTime.Now.ToShortDateString();
                lbUserName.Text = clsGlobal.user.UserName;
            }
            else
            {
                lbtitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                AppInfotab.Enabled = true;
                savebtn.Enabled = true;
            }

        }
        private void _LoadApplicationInfo()
        {
            _LDL = clsLDLApplication.Find(this._ldlid);
            if (_LDL == null)
            {
                MessageBox.Show("No Application with ID = " + _ldlid, "Application Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            ucPersonInfoFilter1.FilterEnabled = false;
            lbID.Text = _LDL.LDLID.ToString();
            lbDate.Text = _LDL.AppDate.ToString("dd/MM/yyyy");
            cbClasses.SelectedIndex = cbClasses.FindString(clsLicenseClasses.Find(_LDL.LicenseClassID).className);
            lbFees.Text = _LDL.PaidFees.ToString("0.00");
            lbUserName.Text = clsUsers.FindbyID(_LDL.UserID).UserName;
            ucPersonInfoFilter1.LoadPersonInfo(_LDL.PersonID);
        }
       
        private void closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nextbtn_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {
                savebtn.Enabled = true;
                AppInfotab.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["AppInfotab"];
                return;
            }


            //incase of add new mode.
            if (ucPersonInfoFilter1.PersonID != -1)
            {

                savebtn.Enabled = true;
                AppInfotab.Enabled = true;
                tabControl1.SelectedTab = tabControl1.TabPages["AppInfotab"];

            }

            else

            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        private void _LoadDatatToClassesCombo()
        {
            DataTable dt = clsLicenseClasses.GetAllClasses();
            cbClasses.DataSource= dt;
            cbClasses.DisplayMember = "ClassName";
            cbClasses.ValueMember = "LicenseClassID";
            cbClasses.SelectedIndex = 0;
        }
        private void FrmAddNewLDLApplication_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LoadApplicationInfo();
            }
        }
        private void savebtn_Click(object sender, EventArgs e)
        {
            int licenseclassid=cbClasses.SelectedIndex;
            int ActiveApplicationID=clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID,clsApplication.enApplicationType.NewDrivingLicense,licenseclassid);
            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id=" + ActiveApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbClasses.Focus();
                return;
            }
            if (clsLicense.IsLicenseExistsByPersonID(ucPersonInfoFilter1.PersonID, licenseclassid))
            {

                MessageBox.Show("Person already have a license with the same applied driving class, Choose diffrent driving class", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LDL.PersonID = ucPersonInfoFilter1.PersonID; ;
            _LDL.AppDate = DateTime.Now;
            _LDL.AppTypeID = 1;
            _LDL.AppStatus = clsApplication.enStatus.New;
            _LDL.LastStatusDate = DateTime.Now;
            _LDL.PaidFees = Convert.ToSingle(lbFees.Text);
            _LDL.UserID = clsGlobal.user.UserID;
            _LDL.LicenseClassID = licenseclassid;
            if (_LDL.Save()) 
            {
                lbID.Text = _LDL.LDLID.ToString();
                _Mode = enMode.Update;
                lbtitle.Text = "Update Local Driving License Application";
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lbtitle_Click(object sender, EventArgs e)
        {

        }

        private void ucPersonInfoFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID= obj;
        }
    }
}
