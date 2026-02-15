using DetainedLicense_Bussiness;
using DVLD_Bussiness;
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
    public partial class ucLicenseInfoWithFilter : UserControl
    {
        public event Action<int> OnLicenseSelected;
        protected virtual void LicenseSelected(int licenseId)
        {
            Action<int>Handler= OnLicenseSelected;
            if(Handler!= null)
            {
                Handler(licenseId);
            }

        }
        public ucLicenseInfoWithFilter()
        {
            InitializeComponent();
        }
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get { return _FilterEnabled; }
            set { _FilterEnabled = value; gbFilter.Enabled = _FilterEnabled; }
        }
        private int _LicenseID = -1;
        public int LicenseID
        {
            get
            {
                return ucDriverLicenseInfo1.LicenseID;
            }
        }
        public clsLicense SelectedLicense
        {
            get { return ucDriverLicenseInfo1.SelectedLicenseInfo; }
        }
        public void LoadLicenseInfo(int licenseID)
        {
            txtLicenseID.Text = licenseID.ToString();
            ucDriverLicenseInfo1.LoadInfo(licenseID);
            _LicenseID= ucDriverLicenseInfo1.LicenseID;
            if(OnLicenseSelected!= null && FilterEnabled)
            {
                OnLicenseSelected(_LicenseID);
            }
        }
        private void ucLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {
            
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLicenseID.Focus();
                return;
            }
            _LicenseID=int.Parse(txtLicenseID.Text);
            LoadLicenseInfo(_LicenseID);

        }
        public void txtLicenseIDFocus()
        {
            txtLicenseID.Focus();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtLicenseID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);


            if (e.KeyChar == (char)13)
            {

                btnFind.PerformClick();
            }
        }

        private void txtLicenseID_Validating(object sender, CancelEventArgs e)
        {
             if (string.IsNullOrEmpty(txtLicenseID.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLicenseID, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtLicenseID, null);
            }
        }
    }
}
