using Applications_BussinessLayer;
using DVLD_Bussiness;
using InternationalLicense_Bussiness;
using License_BussinessLayer;
using LicenseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static License_BussinessLayer.clsLicense;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Project
{
    public partial class frmReplacementForDamageOrLost : Form
    {
        private int _NewLicenseID=-1;
        public frmReplacementForDamageOrLost()
        {
            InitializeComponent();
        }
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void changemainlb()
        {
            if (rdDamaged.Checked)
            {
                lbmain.Text = "Replacement For Damaged License";
                lbAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense).Fees.ToString();
            }
            else
            {
                lbmain.Text = "Replacement For Lost License";
                lbAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReplaceLostDrivingLicense).Fees.ToString();
            }
            this.Text = lbmain.Text;

        }
        private void frmReplacementForDamageOrLost_Load(object sender, EventArgs e)
        {
            lbAppDate.Text = DateTime.Now.ToString("f");
            lbCreatedBy.Text = clsGlobal.user.UserName;
            rdDamaged.Checked = true;
        }

        private void rdDamaged_CheckedChanged(object sender, EventArgs e)
        {
            changemainlb();

        }

        private void rdLost_CheckedChanged(object sender, EventArgs e)
        {
            changemainlb();
        }
        private void llbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(ucLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonInfo.PersonID);
            frm.ShowDialog();
        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo frm = new frmLicenseInfo(ucLicenseInfoWithFilter1.LicenseID);
            frm.ShowDialog();
        }
        private enIssueReason _GetIssueReason()
        {
            //this will decide which reason to issue a replacement for

            if (rdDamaged.Checked)

                return enIssueReason.DamagedReplacement;
            else
                return enIssueReason.LostReplacement;
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Issue A Replacement For the License", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,MessageBoxDefaultButton.Button1) == DialogResult.No)
            {
                return;
            }
            clsLicense NewLicense = ucLicenseInfoWithFilter1.SelectedLicense.Replace(_GetIssueReason(),clsGlobal.user.UserID);
            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Issue a replacemnet for this  License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lbILAppID.Text = NewLicense.AppID.ToString();
            _NewLicenseID = NewLicense.LicenseID;

            lbReplacedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Licensed Replaced Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            gbReplacement.Enabled = false;
            ucLicenseInfoWithFilter1.FilterEnabled = false;
            llbShowLicenseInfo.Enabled = true;
        }

        private void gbReplacement_Enter(object sender, EventArgs e)
        {

        }



        private void ucLicenseInfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            int SelectedLicenseID = obj;
            lbOldLicenseID.Text = SelectedLicenseID.ToString();
            llbShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)
            {
                return;
            }

            //dont allow a replacement if is Active .
            if (!ucLicenseInfoWithFilter1.SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            btnIssue.Enabled = true;
        }
    }
}
