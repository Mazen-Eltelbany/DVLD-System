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
    public partial class frmAddUpdateUser : Form
    {
        clsUsers _User;
        int UserID;
        private enum enMode { Add=0, Update=1 }
        private enMode _Mode;
        public frmAddUpdateUser()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }
        public frmAddUpdateUser(int userid)
        {
            InitializeComponent();
            this.UserID= userid;
            _Mode = enMode.Update;
        }
        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values

            if (_Mode == enMode.Add)
            {
                lbtitle.Text = "Add New User";
                this.Text = "Add New User";
                _User = new clsUsers();

                Logininfotb.Enabled = false;

                ucPersonInfoFilter1.FilterFocus();
            }
            else
            {
                lbtitle.Text = "Update User";
                this.Text = "Update User";

                Logininfotb.Enabled = true;
                btnSave.Enabled = true;
            }

            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirmPass.Text = "";
            chbActive.Checked = true;
        }
        private bool confirmation()
        {
            if (txtPassword.Text == txtConfirmPass.Text)
            {
                return true;
            }
            return false;
        }
       
        private void CollectUserData()
        {
            _User.PersonID = ucPersonInfoFilter1.PersonID;
            _User.UserName = txtUserName.Text;
            _User.isActive = chbActive.Checked;

            if (confirmation())
                _User.Password = txtPassword.Text;
        }
        public void _LoadData()
        {
            ucPersonInfoFilter1.FilterEnabled = false;
            _User=clsUsers.FindbyID(UserID);
            if( _User == null)
            {
                MessageBox.Show("No User with ID = " + _User, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }
                lbID.Text = _User.UserID.ToString();
                txtUserName.Text = _User.UserName.ToString();
                txtPassword.Text = _User.Password.ToString();
                txtConfirmPass.Text = _User.Password.ToString();
                chbActive.Checked = _User.isActive;
            ucPersonInfoFilter1.LoadPersonInfo(_User.PersonID);
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                Logininfotb.Enabled = true;
                tbcontrol.SelectedTab = tbcontrol.TabPages["Logininfotb"];
                return;
            }
            if (ucPersonInfoFilter1.PersonID != -1)
            {
                if (clsUsers.IsUserExistwithPersonID(ucPersonInfoFilter1.PersonID))
                {
                    MessageBox.Show("Selected Person Already Has a User", "Select Another Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ucPersonInfoFilter1.FilterFocus();
                    btnSave.Enabled = false;
                    Logininfotb.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    Logininfotb.Enabled = true;
                    tbcontrol.SelectedTab = tbcontrol.TabPages["Logininfotb"];
                }

            }
            else

            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ucPersonInfoFilter1.FilterFocus();

            }
        }
        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            if (!confirmation())
            {
                e.Cancel = true;
                ep1.SetError(txtConfirmPass, "Password Must Match");
            }
            else if(string.IsNullOrEmpty(txtConfirmPass.Text))
            {
                e.Cancel = true;
                ep1.SetError(txtConfirmPass, "UserName cannot be empty");
            }
            else
            {
                ep1.SetError(txtConfirmPass, "");
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtConfirmPass.Text) || string.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("Fill All USER Data.", "Info", MessageBoxButtons.OKCancel);
                return;
            }
            else
            {
                CollectUserData();
                if (_User.Save()) 
                {
                    MessageBox.Show("User Saved Successfully", "info", MessageBoxButtons.OK);
                    UserID=_User.UserID;
                    lbID.Text = _User.UserID.ToString();
                    txtUserName.Text=_User.UserName.ToString();
                    txtPassword.Text=_User.Password.ToString();
                    txtConfirmPass.Text = _User.Password.ToString();
                    lbtitle.Text = "Update User";
                }

            }
        }
        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                ep1.SetError(txtUserName, "UserName cannot be empty");
            }
            else
            {
                ep1.SetError(txtUserName, "");
            }
        }
        private void ucPersonFilterInfo1_Load(object sender, EventArgs e)
        {

        }

        private void ucPersonInfoFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
