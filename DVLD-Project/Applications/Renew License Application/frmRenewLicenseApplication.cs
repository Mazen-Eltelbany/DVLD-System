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

namespace DVLD_Project
{
    public partial class frmRenewLicenseApplication : Form
    {
        private int _NewLicenseID = -1;
        public frmRenewLicenseApplication()
        {
            InitializeComponent();  
        }
        
       
        private void frmRenewLicenseApplication_Load(object sender, EventArgs e)
        {
            ucLicenseInfoWithFilter1.txtLicenseIDFocus();
            lbAppDate.Text = DateTime.Now.ToString("f");
            lbIssueDate.Text=lbAppDate.Text;
            lbExpDate.Text = "???";
            lbAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees.ToString();
            lbCreatedBy.Text = clsGlobal.user.UserName;
        }
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to Renew the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            clsLicense NewLicense = ucLicenseInfoWithFilter1.SelectedLicense.RenewLicense(txtNotes.Text,clsGlobal.user.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Faild to Renew the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            lbRLAppID.Text = NewLicense.AppID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lbRLicenseID.Text=NewLicense.LicenseID.ToString();
            MessageBox.Show("Licensed Renewed Successfully with ID=" + _NewLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRenew.Enabled = false;
            ucLicenseInfoWithFilter1.FilterEnabled = false;
            llbShowLicenseInfo.Enabled =true;
        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int licenseid =ucLicenseInfoWithFilter1.LicenseID;
            frmLicenseInfo frm=new frmLicenseInfo(licenseid);
            frm.ShowDialog();
        }

        private void llbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = ucLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonInfo.PersonID;
            frmLicenseHistory frm = new frmLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void ucLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
        private void ucLicenseInfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            int SelectedLicenseID = obj;

            lblicenseid.Text = SelectedLicenseID.ToString();

            llbShowLicenseHistory.Enabled = (SelectedLicenseID != -1);

            if (SelectedLicenseID == -1)

            {
                return;
            }

            int DefaultValidityLength = ucLicenseInfoWithFilter1.SelectedLicense.LicenseClassInfo.DefaultValidityLength;
            lbExpDate.Text = DateTime.Now.AddYears(DefaultValidityLength).ToString("f");
            lbLicenseFees.Text = ucLicenseInfoWithFilter1.SelectedLicense.LicenseClassInfo.ClassFees.ToString();
            lbTotalFees.Text = (Convert.ToSingle(lbAppFees.Text) + Convert.ToSingle(lbLicenseFees.Text)).ToString();
            txtNotes.Text = ucLicenseInfoWithFilter1.SelectedLicense.Notes;


            //check the license is not Expired.
            if (!ucLicenseInfoWithFilter1.SelectedLicense.IsLicenseExpired())
            {
                MessageBox.Show("Selected License is not yet expiared, it will expire on: " + ucLicenseInfoWithFilter1.SelectedLicense.ExpirationDate.ToString("f")
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }

            //check the license is not Active.
            if (!ucLicenseInfoWithFilter1.SelectedLicense.IsActive)
            {
                MessageBox.Show("Selected License is not Not Active, choose an active license."
                    , "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                return;
            }



            btnRenew.Enabled = true;
        }
    }
}
