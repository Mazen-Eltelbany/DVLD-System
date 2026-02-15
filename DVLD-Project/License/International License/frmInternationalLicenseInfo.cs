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
    public partial class frmInternationalLicenseInfo : Form
    {
        int intlicenseid;
        public frmInternationalLicenseInfo(int intlicenseid)
        {
            InitializeComponent();
            this.intlicenseid = intlicenseid;
        }

        private void frmInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            ucInternationalDrivingLicenseInfo1._LoadInfo(intlicenseid);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
