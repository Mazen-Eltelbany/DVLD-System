using Applications_BussinessLayer;
using DetainedLicense_Bussiness;
using DVLD_Bussiness;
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
    public partial class frmReleaseLicense : Form
    {
        private int _licenseId=-1;
        public frmReleaseLicense()
        {
            InitializeComponent();

        }
        public frmReleaseLicense(int lid)
        {
            InitializeComponent();
            this._licenseId = lid;
            LiceneseInfoBox.LoadLicenseInfo(_licenseId);
            LiceneseInfoBox.FilterEnabled = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release this detained  license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            int ApplicationID = -1;
            bool IsReleased = LiceneseInfoBox.SelectedLicense.ReleaseDetainedLicense(clsGlobal.user.UserID, ref ApplicationID);
            lbappid.Text = ApplicationID.ToString();

            if (!IsReleased)
            {
                MessageBox.Show("Faild to to release the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Detained License released Successfully ", "Detained License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnRelease.Enabled = false;
            LiceneseInfoBox.FilterEnabled = false;
            llbShowLicenseInfo.Enabled = true;
        }



        private void llbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID=LiceneseInfoBox.SelectedLicense.DriverInfo.PersonInfo.PersonID;
            frmLicenseHistory frm=new frmLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int licenseid=LiceneseInfoBox.LicenseID;
            frmLicenseInfo frm=new frmLicenseInfo(licenseid);
            frm.ShowDialog();
        }

        private void frmReleaseLicense_Load(object sender, EventArgs e)
        {

        }

        private void LiceneseInfoBox_OnLicenseSelected(int obj)
        {
            _licenseId= obj;
            lbLicenseID.Text = _licenseId.ToString();
            llbShowLicenseHistory.Enabled= (_licenseId != -1);
            if (_licenseId == -1)
            {
                return;
            }
            if (!LiceneseInfoBox.SelectedLicense.IsDetained)
            {
                MessageBox.Show("Selected License i is not detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lbAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees.ToString();
            lbCreatedBy.Text = clsGlobal.user.UserName;

            lbDetainID.Text = LiceneseInfoBox.SelectedLicense.DetainedInfo.DetainedID.ToString();
            lbLicenseID.Text = LiceneseInfoBox.SelectedLicense.LicenseID.ToString();

            lbCreatedBy.Text = LiceneseInfoBox.SelectedLicense.DetainedInfo.CUInfo.UserName;
            lbDetainDate.Text =LiceneseInfoBox.SelectedLicense.DetainedInfo.DetainDate.ToString("dd/MMM/yyyy");
            lbFineFees.Text = LiceneseInfoBox.SelectedLicense.DetainedInfo.FineFees.ToString();
            lbTotalFees.Text = (Convert.ToSingle(lbAppFees.Text) + Convert.ToSingle(lbFineFees.Text)).ToString();

            btnRelease.Enabled = true;
        }

        private void LiceneseInfoBox_Load(object sender, EventArgs e)
        {

        }
    }
}
