using Applications_BussinessLayer;
using DVLD_Bussiness;
using InternationalLicense_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.License
{
    public partial class frmNewInternationalLicenseApp : Form
    {
        private int _InternationalLicenseID=-1;
        public frmNewInternationalLicenseApp()
        {
            InitializeComponent();
        }
       private void onlicensefound()
        {
            _LoadData();
        }
        private void onlicensecleared()
        {
        }
      
  


        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void _LoadData()
        {
            DateTime issuedate = DateTime.Now;
            lbAppDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lbIssueDate.Text = issuedate.ToString("dd/MM/yyyy");
            lbExpDate.Text = issuedate.AddYears(1).ToString("dd/MM/yyyy");
            lbFees.Text = "50";
            lbCreatedBy.Text = clsGlobal.user.UserName;
            lbLDLID.Text = ucLicenseInfoWithFilter1.LicenseID.ToString();

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmNewInternationalLicenseApp_Load(object sender, EventArgs e)
        {
        }

        private void llbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseHistory frm = new frmLicenseHistory(ucLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonInfo.PersonID);
            frm.ShowDialog();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }






            clsInteLicense InternationalLicense = new clsInteLicense();
            //those are the information for the base application, because it inhirts from application, they are part of the sub class.

            InternationalLicense.PersonID = ucLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonID;
            InternationalLicense.AppDate = DateTime.Now;
            InternationalLicense.AppStatus = clsApplication.enStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;
            InternationalLicense.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees;
            InternationalLicense.CUID = clsGlobal.user.UserID;


            InternationalLicense.DriverID = ucLicenseInfoWithFilter1.SelectedLicense.DriverID;
            InternationalLicense.IssueUsingLDLID = ucLicenseInfoWithFilter1.SelectedLicense.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpDate = DateTime.Now.AddYears(1);

            InternationalLicense.UserID = clsGlobal.user.UserID;

            if (!InternationalLicense.Save())
            {
                MessageBox.Show("Faild to Issue International License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            lbILAppID.Text = InternationalLicense.ApplicationID.ToString();
            _InternationalLicenseID = InternationalLicense.InternationalLicenseID;
            lbILLicenseID.Text = InternationalLicense.InternationalLicenseID.ToString();
            MessageBox.Show("International License Issued Successfully with ID=" + InternationalLicense.InternationalLicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnIssue.Enabled = false;
            ucLicenseInfoWithFilter1.FilterEnabled = false;
            llbShowLicenseInfo.Enabled = true;
        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInternationalLicenseInfo frm = new frmInternationalLicenseInfo(1);
            frm.ShowDialog();
        }

        private void ucLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseID= obj;
            lbLDLID.Text=LicenseID.ToString();
            llbShowLicenseHistory.Enabled = (LicenseID != -1);
            if (LicenseID == -1)
            {
                return;
            }

            if (ucLicenseInfoWithFilter1.SelectedLicense.LicenseClassID != 3)
            {
                MessageBox.Show("Selected License should be Class 3, select another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //check if person already have an active international license
            int ActiveInternaionalLicenseID = clsInteLicense.GetActiveInternationalLicenseIDByDriverID(ucLicenseInfoWithFilter1.SelectedLicense.DriverID);

            if (ActiveInternaionalLicenseID != -1)
            {
                MessageBox.Show("Person already have an active international license with ID = " + ActiveInternaionalLicenseID.ToString(), "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llbShowLicenseInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternaionalLicenseID;
                btnIssue.Enabled = false;
                return;
            }

            btnIssue.Enabled = true;
        }
    }
}
