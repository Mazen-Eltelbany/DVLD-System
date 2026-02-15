using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    public partial class AddUpdatePersonForm : Form
    {
        private enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.AddNew;
        int _personID;
        clsPeople _Person;
        public AddUpdatePersonForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            ucAddUser1.Savebtn_Click += Savebtn_Click;
            ucAddUser1.Closebtn_Click += Deletebtn_Click;
        }
        public AddUpdatePersonForm(int personID)
        {
            InitializeComponent();
            this._personID = personID;
            _Mode = enMode.Update;
            
            ucAddUser1.Savebtn_Click += Savebtn_Click;
            ucAddUser1.Closebtn_Click += Deletebtn_Click;
        }
        private void Savebtn_Click()
        {
            if (_Mode == enMode.AddNew)
            {
                AddNewPerson();
            }
            else
            {
                UpdatePerson();
            }
            SendDataBack_Click(_Person.PersonID);
                this.Close();
        }
        private void Deletebtn_Click()
        {
            this.Close();
        }
        private void _LoadAllCountries()
        {
            DataTable dt=clsCountries.GetAllCountries();
            ucAddUser1.LoadAllCountries(dt);
        }
        public void _LoadData()
        {
            _LoadAllCountries();

            ucAddUser1.Countrycb = 0;
            if (_Mode == enMode.AddNew) 
            {
                ucAddUser1.Mainlb = "Add New Person";
                _Person=new clsPeople();
                return;
            }
            _Person = clsPeople.Find(_personID);
            if (_Person == null) 
            {
                MessageBox.Show("This form will be closed because No Person with ID = " + _personID);
                this.Close();
                return;
            }
            ucAddUser1.Mainlb = "Update Person";
            ucAddUser1.PersonID = _personID;
            ucAddUser1.Gender = "male";
            ucAddUser1.Nationalno=_Person.NationalNo;
            ucAddUser1.FirstName = _Person.firstname;
            ucAddUser1.SecondName = _Person.secname;
            ucAddUser1.ThirdName = _Person.thirdname;
            ucAddUser1.LastName = _Person.lastname;
            ucAddUser1.Email = _Person.email;
            ucAddUser1.Address = _Person.Address;
            ucAddUser1.Phone = _Person.phone;
            ucAddUser1.DOB = _Person.DOB;
            if (_Person.ImagePath != null)
            {
                ucAddUser1.ImagePath= _Person.ImagePath;
            }
            ucAddUser1.Countrycb = _Person.countryid;

        }
        public  void AddNewPerson()
        {
            _Person.NationalNo=ucAddUser1.Nationalno;
            _Person.firstname=ucAddUser1.FirstName;
            _Person.secname = ucAddUser1.SecondName;
            _Person.thirdname=ucAddUser1.ThirdName;
            _Person.lastname = ucAddUser1.LastName;
            _Person.DOB=ucAddUser1.DOB;
            _Person.gender=ucAddUser1.Gender=="Male"?0:1;
            _Person.Address=ucAddUser1.Address;
            _Person.phone=ucAddUser1.Phone;
            _Person.email=ucAddUser1.Email;
            _Person.countryid=ucAddUser1.Countrycb;
            if (ucAddUser1.ImagePath != null) 
            {
                _Person.ImagePath = ucAddUser1.ImagePath;
            }
            else
            {
                _Person.ImagePath = "";
            }
            if (_Person.Save())
            {
                MessageBox.Show("the person added Successfully");
            }
            else
            {
                MessageBox.Show("Added failed");
            }
        }
        public  void UpdatePerson()
        {
            _Person.NationalNo=ucAddUser1.Nationalno;
            _Person.firstname=ucAddUser1.FirstName;
            _Person.secname = ucAddUser1.SecondName;
            _Person.thirdname=ucAddUser1.ThirdName;
            _Person.lastname = ucAddUser1.LastName;
            _Person.DOB=ucAddUser1.DOB;
            _Person.gender=ucAddUser1.Gender=="Male"?0:1;
            _Person.Address=ucAddUser1.Address;
            _Person.phone=ucAddUser1.Phone;
            _Person.email=ucAddUser1.Email;
            _Person.countryid=ucAddUser1.Countrycb;
            if (ucAddUser1.ImagePath != null)
            {
                _Person.ImagePath = ucAddUser1.ImagePath;
            }
            else
            {
                _Person.ImagePath = "";
            }
            if (_Person.Save())
            {
                MessageBox.Show("the person Updated Successfully");
            }
            else
            {
                MessageBox.Show("Updated failed");
            }
        }

        public delegate void DataBack(object sender,int personid);
        public event DataBack db;
        private void SendDataBack_Click(int personid)
        {
                db?.Invoke(this,personid);
                this.Close();
        }
        private void AddPersonForm_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void ucAddUser1_Load(object sender, EventArgs e)
        {

        }

        private void ucAddUser1_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
