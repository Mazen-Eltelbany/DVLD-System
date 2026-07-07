using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DVLD_Project
{
    public partial class ChangePassFrm : Form
    {
        clsUsers _User;
        private int _UserID;
        public ChangePassFrm(int userid)
        {
            InitializeComponent();
            this._UserID = userid;
        }
        private string _ComputeHashing(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] HashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(HashBytes).Replace("-", "").ToLower();
            }
        }
        private void ChangePassFrm_Load(object sender, EventArgs e)
        {
            _User = clsUsers.FindbyID(_UserID);

            if (_User == null)
            {
                MessageBox.Show("User not found");
                this.Close();
                return;
            }
            ucUserInfo1._LoadData(_UserID); 
            txtConfirmPass.UseSystemPasswordChar = true;
            txtnp.UseSystemPasswordChar = true;
            cptxt.UseSystemPasswordChar=true;
        }
        private bool CheckCurrentPass()
        {
            return _User.Password == _ComputeHashing(cptxt.Text);
        }
        private bool ConfirmationPass()
        {
            return txtnp.Text == txtConfirmPass.Text;
        }
        private bool _UpdatePassword()
        {
            _User.Password = txtnp.Text;
            return _User.Save();
        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren()) 
                return;
            if (_UpdatePassword())
            {
                MessageBox.Show("Password Updated Successfully");
            }
            else
            {
                MessageBox.Show("Password Updated Failed");

            }
        }

        private void cptxt_TextChanged(object sender, EventArgs e)
        {
        }

        private void cptxt_Validating(object sender, CancelEventArgs e)
        {
            if (!CheckCurrentPass()) 
            {
                e.Cancel = true;
                ep1.SetError(cptxt, "Wrong Password");
            }
            else
            {
                ep1.SetError(cptxt, "");
            }
        }

        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            if (!ConfirmationPass()) 
            {
                e.Cancel=true;
                ep1.SetError(txtConfirmPass, "Password Don't Match");
            }
            else
            {
                ep1.SetError(txtConfirmPass, ""); 
            }
        }

        private void txtnp_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtConfirmPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void ucUserInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
