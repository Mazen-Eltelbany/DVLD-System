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
    public partial class frmUserInfo : Form
    {
        clsUsers _User;
        private int _personid=-1;
        private int _userid;
        public frmUserInfo(int userid)
        {
            InitializeComponent();
            this._userid = userid;
        }
        private void ucPersonInfo1_Load(object sender, EventArgs e)
        {
        }

        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            ucUserInfo1._LoadData(_userid);
        }
    }
}
