using DVLD_Project.Properties;
using License_BussinessLayer;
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

namespace DVLD_Project.License
{
    public partial class ucDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        private clsLicense _License;
        public ucDriverLicenseInfo()
        {
            InitializeComponent();
        }
        public int LicenseID
        {
            get { return _LicenseID; }
        }
        public clsLicense SelectedLicenseInfo
        {
            get { return _License; }
        }
        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.gender == 0)
                pbimage.Image = Resources.male;
            else
                pbimage.Image = Resources.female;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbimage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            pbimage.SizeMode=PictureBoxSizeMode.StretchImage;
        }
        public void LoadInfo(int lid)
        {
            _LicenseID = lid;
            _License = clsLicense.Find(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show("Could not find License ID = " + _LicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblicenseid.Text = _License.LicenseID.ToString();
            lbActive.Text = _License.IsActive ? "Yes" : "No";
            lbIsDetained.Text = _License.IsDetained ? "Yes" : "No";
            lbclassname.Text = _License.LicenseClassInfo.className;
            lbName.Text = _License.DriverInfo.PersonInfo.FullName;
            lbNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lbgender.Text = _License.DriverInfo.PersonInfo.gender == 0 ? "Male" : "Female";
            lbDOB.Text = _License.DriverInfo.PersonInfo.DOB.ToString("f");

            lbDriverID.Text = _License.DriverID.ToString();
            lbIDate.Text =_License.IssueDate.ToString("f");
            lbEDate.Text = _License.ExpirationDate.ToString("f");
            lbIReason.Text = _License.IssueReasonText;
            lbNotes.Text = _License.Notes == "" ? "No Notes" : _License.Notes;
            _LoadPersonImage();
        }
        private void ucDriverLicenseInfo_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
