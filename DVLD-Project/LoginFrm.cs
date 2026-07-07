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
using Microsoft.Win32;
namespace DVLD_Project
{
    public partial class LoginFrm : Form
    {
        public LoginFrm()
        {
            InitializeComponent();
        }
        private void AddToRegistry(string username,string password,bool rememberme)
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string userName = "UserName";
            string Password = "Password";
            string Rememberme = "RememberMe";
            string valueusername = username;
            string valuepassword = password;
            try
            {
                Registry.SetValue(path, userName, valueusername, RegistryValueKind.String);
                Registry.SetValue(path, Password, valuepassword, RegistryValueKind.String);
                Registry.SetValue(path, Rememberme, rememberme ? 1 : 0, RegistryValueKind.DWord);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool ReturnRemeberMe()
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string Rememberme = "RememberMe";
            object value=false;
            try
            {
                 value = Registry.GetValue(path, Rememberme, 0);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return Convert.ToInt32(value) == 1;
        }
        private string ReturnValues(string dataname)
        {
            string path = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string value="";
            try
            {
                 value = Registry.GetValue(path, dataname, null)as string;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return value;
        }
        private void RemeberMe()
        {
            if (chbRememberMe.Checked)
            {
                AddToRegistry(txtUsername.Text, txtpass.Text, true);
            }
            else
            {
                AddToRegistry("", "", false);
            }
        }
        private void LoginFrm_Load(object sender, EventArgs e)
        {
            txtpass.UseSystemPasswordChar = true;
            txtUsername.Text = ReturnValues("UserName");
            txtpass.Text=ReturnValues("Password");
            chbRememberMe.Checked =ReturnRemeberMe();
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
