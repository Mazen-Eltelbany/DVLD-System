using DVLD_Bussiness;
using DVLD_Project.Properties;
using InternationalLicense_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class ucInternationalDrivingLicenseInfo : UserControl
    {
        private int _InternationalLicenseID=-1;
        private clsInteLicense _InternationalLicense;
        public ucInternationalDrivingLicenseInfo()
        {
            InitializeComponent();
        }
        private void _LoadPersonImage()
        {
            if (_InternationalLicense.DriverInfo.PersonInfo.gender == 0)
                pb1.Image = Resources.male;
            else
                pb1.Image = Resources.female;

            string ImagePath = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pb1.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            pb1.SizeMode = PictureBoxSizeMode.Zoom;
        }
        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }
        }
        public void _LoadInfo(int intlicenseid)
        {
            _InternationalLicenseID=intlicenseid;
            _InternationalLicense=clsInteLicense.FindByID(intlicenseid);
            if (_InternationalLicense == null)
            {
                _InternationalLicenseID = -1;
                return;
            }
            lbName.Text =_InternationalLicense.DriverInfo.PersonInfo.FullName;
            lbLicenseID.Text = _InternationalLicense.IssueUsingLDLID.ToString();
            lbIntLicenseID.Text=intlicenseid.ToString();
            lbNationalNo.Text =_InternationalLicense.DriverInfo.PersonInfo.NationalNo;
            lbIssueDate.Text=_InternationalLicense.IssueDate.ToString("dd/MM/yyyy");
            lbisAcitve.Text = _InternationalLicense.isActive ? "Yes" : "No";
            lbDriverID.Text = _InternationalLicense.DriverID.ToString();
            lbExpDate.Text = _InternationalLicense.ExpDate.ToString("dd/MM/yyyy");
            lbDOB.Text= _InternationalLicense.DriverInfo.PersonInfo.DOB.ToString("dd/MM/yyyy");
            lbAppID.Text= _InternationalLicense.ApplicationID.ToString();
            lbGender.Text = _InternationalLicense.DriverInfo.PersonInfo.gender==0?"Male":"Female";
            _LoadPersonImage();
        }

        private void ucInternationalDrivingLicenseInfo_Load(object sender, EventArgs e)
        {

        }

        private void pb1_Click(object sender, EventArgs e)
        {

        }
    }
}
