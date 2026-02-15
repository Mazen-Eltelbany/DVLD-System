using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Applications.LDL
{
    public partial class frmLDLAppInfo : Form
    {
        private int _Appid = -1;
        public frmLDLAppInfo(int appid)
        {
            InitializeComponent();
            this._Appid = appid;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLDLAppInfo_Load(object sender, EventArgs e)
        {
            ucDriverLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(this._Appid);
        }

        private void ucDriverLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
