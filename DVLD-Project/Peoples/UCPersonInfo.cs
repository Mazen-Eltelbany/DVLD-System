using DVLD_Bussiness;
using DVLD_Project.Properties;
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
    public partial class UCPersonInfo : UserControl
    {
        public event Action CloseBtn_Click;
        public event Action LinkLabel_Click;
        clsPeople Person;
        protected virtual void OnLinkLabel_Click()
        {
            LinkLabel_Click?.Invoke();
        }
        protected virtual void OnCloseBtn_Click()
        {
            CloseBtn_Click?.Invoke();
        }
        public UCPersonInfo()
        {
            InitializeComponent();
        }
        public int PersonID
        {
            get { return int.TryParse(IDlb.Text, out int id) ? id : -1; }
            set { IDlb.Text = value.ToString(); }
        }
    
        public clsPeople SelectedPerson
        {
            get { return Person; }
        }
      

        public string Country
        {
            get
            {
                return Countrylb.Text;
            }
            set
            {
                Countrylb.Text = value;
            }
        }
        public LinkLabel linklabel
        {
            get { return linkLabel1; }
            set {  linkLabel1 = value; }
        }
        public void ResetPersonInfo()
        {
            PersonID = -1;
            IDlb.Text = "[????]";
            NNOlb.Text = "[????]";
            namelb.Text = "[????]";
            Genderlb.Text = "[????]";
            Emaillb.Text = "[????]";
            Phonelb.Text = "[????]";
            DOBlb.Text = "[????]";
            Countrylb.Text = "[????]";
            Addresslb.Text = "[????]";
            ImageBox.Image = Resources.male;

        }
        private void _LoadPersonImage()
        {
            ImageBox.SizeMode=PictureBoxSizeMode.StretchImage;
            if (Person.gender == 0)
                ImageBox.Image = Resources.male;
            else
                ImageBox.Image = Resources.female;

            string ImagePath = Person.ImagePath;
            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    ImageBox.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        private void UCPersonInfo_Load(object sender, EventArgs e)
        {

        }
        private void _FillPersonData()
        {
            PersonID = Person.PersonID;
            NNOlb.Text = Person.NationalNo;
            namelb.Text =
                Person.firstname + " " +
                Person.secname + " " +
                Person.thirdname + " " +
                Person.lastname;

            Phonelb.Text = Person.phone;
            Emaillb.Text = Person.email;
            Addresslb.Text = Person.Address;
            Countrylb.Text =
                clsCountries.GetCountryNamebyId(Person.countryid);

            Genderlb.Text = Person.gender == 0 ? "Male" : "Female";
            DOBlb.Text = Person.DOB.ToString("d");
            _LoadPersonImage();

            UpdateEditPersonLinkState(Person);
        }
        public void _LoadData(int personid)
        {
             Person=clsPeople.Find(personid);
            if (Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("This Person Not Found,Choose Another One");
                return;
            }
            _FillPersonData();
            
        }
        public void _LoadData(string NNO)
        {
             Person=clsPeople.Find(NNO);
            if (Person == null)
            {
                ResetPersonInfo() ;
                MessageBox.Show("This Person Not Found,Choose Another One");
                return;
            }
            _FillPersonData();
        }
        public void UpdateEditPersonLinkState(clsPeople _Person)
        {
            linklabel.Enabled = (_Person != null);
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            if (PersonID == -1)
            {
                MessageBox.Show("There is no person to edit","info",MessageBoxButtons.OK);
                return;
            }
            AddUpdatePersonForm frm=new AddUpdatePersonForm(PersonID);
            frm.db+=personformdataback;
            frm.ShowDialog();

        }
        private void personformdataback(object sender, int personid)
        {
            _LoadData(personid);
        }
        private void lbClose_Click(object sender, EventArgs e)
        {
            OnCloseBtn_Click();
        }

        private void ImageBox_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
