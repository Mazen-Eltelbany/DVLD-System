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
    public partial class UCUserInfo : UserControl
    {
        private clsUsers _User;
        private int _userid=-1;
        public UCUserInfo()
        {
            InitializeComponent();
        }
        public UCPersonInfo ucPersonInfocontrol
        {
            get { return ucPersonInfo1; }
        }

        public int UserID
        {
            get
            {
                int id;
                return int.TryParse(lbID.Text, out id) ? id : -1;
            }
        }   
        public void _LoadData(int userid)
        {
            this._userid = userid;
            _User = clsUsers.FindbyID(this._userid);
            if (_User == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("Person not found", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FillUserInfo();
        }
        private void FillUserInfo()
        {
            ucPersonInfocontrol._LoadData(_User.PersonID);
            lbID.Text = _User.UserID.ToString();
            lbName.Text = _User.UserName;
            lbActive.Text = _User.isActive ? "Yes" : "No";
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ucPersonInfo1_Load(object sender, EventArgs e)
        {

        }
        private void _ResetPersonInfo()
        {
            lbID.Text = "[???]";
            lbName.Text = "[???]";
            lbActive.Text = "[???]";
        }
    }
}
