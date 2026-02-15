using Applications_BussinessLayer;
using DetainedLicense_Bussiness;
using DVLD.Classes;
using License_BussinessLayer;
using LicenseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_Project
{
    public partial class frmDetainLicense : Form
    {
        private int _DetainID=-1;
        private int _LicenseID = -1;
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        
      
      
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain this license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            _DetainID = ucLicenseInfoWithFilter1.SelectedLicense.DetainLicense(Convert.ToSingle(txtFineFees.Text),clsGlobal.user.UserID);
            if (_DetainID == -1)
            {
                MessageBox.Show("Faild to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            lbDetainID.Text=_DetainID.ToString();
            MessageBox.Show("License Detained Successfully with ID=" + _DetainID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnDetain.Enabled = false;
            ucLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
            llbShowLicenseInfo.Enabled = true;
        }

        private void llbShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int PersonID = ucLicenseInfoWithFilter1.SelectedLicense.DriverInfo.PersonInfo.PersonID;
            frmLicenseHistory frm=new frmLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void llbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int licenseid = Convert.ToInt32(ucLicenseInfoWithFilter1.LicenseID);
            frmLicenseInfo frm=new frmLicenseInfo(licenseid);
            frm.ShowDialog();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lbDetainDate.Text = DateTime.Now.ToString("dd/MMM/yyyy");
            lbCreatedBy.Text = clsGlobal.user.UserName;
        }

        private void ucLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void ucLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;
            lbLicenseID.Text= _LicenseID.ToString();
            llbShowLicenseHistory.Enabled = (_LicenseID != -1);
            if (_LicenseID == -1)
            {
                return;
            }
            if (ucLicenseInfoWithFilter1.SelectedLicense.IsDetained)
            {
                MessageBox.Show("Selected License i already detained, choose another one.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtFineFees.Focus();
            btnDetain.Enabled = true;
        }

        private void txtFineFees_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidatoin.IsNumber(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Invalid Number.");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }
            ;
            if (string.IsNullOrEmpty(txtFineFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "Fees cannot be empty!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);

            }
            ;
        }

        private void frmDetainLicense_Activated(object sender, EventArgs e)
        {
            ucLicenseInfoWithFilter1.txtLicenseIDFocus();
        }
    }
}
