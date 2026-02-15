using DVLD_Bussiness;
using InternationalLicense_Bussiness;
using License_BussinessLayer;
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
    public partial class frmLicenseHistory : Form
    {
        private int _PersonID=-1;
        public frmLicenseHistory()
        {
            InitializeComponent();
        }
        public frmLicenseHistory(int PersonID)
        {
            InitializeComponent();
            this._PersonID = PersonID;
        }
        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            if (_PersonID != -1)
            {
                ucPersonInfoFilter1.FilterEnabled = false;
                ucPersonInfoFilter1.LoadPersonInfo(_PersonID);
                ucDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
            else
            {
                ucPersonInfoFilter1.Enabled = true;
            }
        }

        private void ucPersonInfoFilter1_OnPersonSelected(int obj)
        {
            _PersonID= obj;
            if (_PersonID == -1)
            {
                ucDriverLicenses1.Clear();
            }
            else
            {
                ucDriverLicenses1.LoadInfoByPersonID(_PersonID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
