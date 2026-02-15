using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DVLD_Project
{
    public partial class LoginFrm : Form
    {
        public LoginFrm()
        {
            InitializeComponent();
        }
        private void RemeberMe()
        {
            if (chbRememberMe.Checked)
            {
                Properties.Settings.Default.UserName = txtUsername.Text;
                Properties.Settings.Default.Password = txtpass.Text;
                Properties.Settings.Default.RemeberMe= true;
            }
            else
            {
                Properties.Settings.Default.UserName = null;
                Properties.Settings.Default.Password = null;
                Properties.Settings.Default.RemeberMe = false;
            }
            Properties.Settings.Default.Save();
        }
        private void LoginFrm_Load(object sender, EventArgs e)
        {
            txtpass.UseSystemPasswordChar = true;
            txtUsername.Text=Properties.Settings.Default.UserName;
            txtpass.Text=Properties.Settings.Default.Password;
            chbRememberMe.Checked = Properties.Settings.Default.RemeberMe;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string pass = txtpass.Text.Trim();

            clsGlobal.user =
                clsUsers.FindbyUserNameAndPassword(username, pass);

            if (clsGlobal.user == null)
            {
                MessageBox.Show(
                    "Login Failed, Wrong UserName or Password",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!clsGlobal.user.isActive)
            {
                MessageBox.Show("Your account is disabled, Contact the Admin");
                clsGlobal.user = null;
                return;
            }
            RemeberMe();   

            this.Hide();
            Main frm = new Main();
            frm.ShowDialog();
            this.Close();
        }
    }
}
