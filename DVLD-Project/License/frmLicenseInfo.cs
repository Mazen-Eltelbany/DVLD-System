using DetainedLicense_Bussiness;
using DVLD_Bussiness;
using LDL_BussinessLayer;
using License_BussinessLayer;
using LicenseClasses;
using LocalDrivingLicense_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class frmLicenseInfo : Form
    {
        private int _LicenseID;
        public frmLicenseInfo(int licenseid)
        {
            InitializeComponent();
            this._LicenseID= licenseid;
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLicenseInfo_Load(object sender, EventArgs e)
        {
            MessageBox.Show(this._LicenseID.ToString());
            ucDriverLicenseInfo1.LoadInfo(this._LicenseID);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void ucDriverLicenseInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
