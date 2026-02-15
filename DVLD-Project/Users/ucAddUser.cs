using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DVLD_Bussiness;
using DVLD_Project.Properties;
namespace DVLD_Project
{
    public partial class ucAddUser : UserControl
    {
        public event Action Savebtn_Click;
        public event Action Closebtn_Click;
        protected virtual void OnSavebtn_Click()
        {
            Savebtn_Click?.Invoke(); 
        }
        protected virtual void OnClosebtn_Click()
        {
            Closebtn_Click?.Invoke();
        }
        public ucAddUser()
        {
            InitializeComponent();
        }
        public string Mainlb
        {
            get { return mainLb.Text; }
            set { mainLb.Text = value; }
        }
        public int PersonID
        {
            get { return int.TryParse(personidlb.Text, out int id) ? id : -1; }
            set { personidlb.Text=value.ToString(); }
        }
        public string Nationalno
        {
            get { return txtNNO.Text.Trim(); }
            set { txtNNO.Text = value; }
        }
        public string Email
        {
            get { return txtEmail.Text.Trim(); } set { txtEmail.Text = value; }
        }
        public string Phone
        {
            get { return txtPhone.Text.Trim(); }
            set { txtPhone.Text = value; }
        }
        public DateTime DOB
        {
            get { return dtpDOB.Value; }
            set { dtpDOB.Value = value; }
        }
        public string Address
        {
            get { return txtAddress.Text.Trim(); }
            set { txtAddress.Text = value; }
        }
        public string FirstName
        {
            get { return txtfn.Text.Trim(); }
            set { txtfn.Text = value; }
        }
        public string SecondName
        {
            get { return txtsn.Text.Trim(); }
            set{ txtsn.Text = value; }
        }
        public string ThirdName
        {
            get{ return txttn.Text.Trim(); }
            set { txttn.Text = value; }
        }
        public string LastName
        {
            get { return txtln.Text.Trim(); }
            set { txtln.Text = value; }
        }
        public int Countrycb
        {
            get
            {
                return cbCountries.SelectedValue != null
                    ? Convert.ToInt32(cbCountries.SelectedValue)
                    : -1;
            }
            set
            {
                cbCountries.SelectedValue = value;
            }
        }
        public string ImagePath
        {
            get => ImgBox.ImageLocation;

            set
            {
                ImgBox.SizeMode = PictureBoxSizeMode.Zoom;

                if (!string.IsNullOrEmpty(value) && File.Exists(value))
                {
                    ImgBox.ImageLocation = value;
                }
                else
                {
                    ImgBox.ImageLocation = null; 
                    ImgBox.Image = Gender == "Female"
                        ? Resources.female
                        : Resources.male;
                }
            }
        }
        private void ChangePicture()
        {
            ImgBox.ImageLocation = null;
            if (Gender == "Female")
            {
                ImgBox.Image = Resources.female;
            }
            else
            {
                ImgBox.Image = Resources.male;
            }
        }

        public void LoadAllCountries(DataTable dt)
        {
            cbCountries.DataSource = dt;
            cbCountries.DisplayMember = "CountryName";
            cbCountries.ValueMember = "CountryID";
        }
        public string Gender
        {
            get { return rdMale.Checked?"Male":"Female"; }
            set
            {
                switch (value)
                {
                    case "Male":
                    case "male":
                        rdMale.Checked = true;
                        break;
                    case "Female":
                    case "female":
                        rdFemale.Checked = true;
                        break;
                }
            }
        }


        private void ucAddUser_Load(object sender, EventArgs e)
        {
            rdMale.Checked = true;
            ChangePicture();
        }

        private void cbCountries_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (ImgBox.ImageLocation == null)
            {
                ChangePicture();
            }
        }


        private void llbSetImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ImagePath = ofd.FileName;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Savebtn_Click();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void closebtn_Click(object sender, EventArgs e)
        {
            Closebtn_Click();
        }

        private void llbRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ImgBox.ImageLocation= null;
            ChangePicture();
        }

        private void txtNNO_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNNO_Validating(object sender, CancelEventArgs e)
        {
            bool res = clsPeople.IsPersonExistWithNNO(Nationalno,PersonID);
            if (res)
            {
                e.Cancel= true;
                ep1.SetError(txtNNO, "this is person national no is found");
            }
            else
            {
                ep1.SetError(txtNNO, "");
            }
        }

        private void ImgBox_Click(object sender, EventArgs e)
        {

        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (ImgBox.ImageLocation == null)
            {
                ChangePicture();
            }
        }

        private void rdMale_Click(object sender, EventArgs e)
        {
         
        }

        private void rdFemale_Click(object sender, EventArgs e)
        {

        }
    }
}
