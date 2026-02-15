using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Bussiness
{
    public class clsPeople
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode { get; set; }
        public int PersonID { get; set; }
        public int countryid { get; set; }
        public string NationalNo { get; set; }
        public string firstname { get; set; }
        public string secname { get; set; }
        public string thirdname { get; set; }
        public string lastname { get; set; }
        public string FullName
        {
            get { return firstname + " " + secname + " " + thirdname + " " + lastname; }

        }
        public int gender { get; set; }
        public DateTime DOB { get; set; }
        public string Nationality { get; set; }
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public clsPeople()
        {
            Mode = enMode.AddNew;
            PersonID = -1;
            NationalNo = "";
            firstname = "";
            secname = "";
            thirdname = "";
            lastname = "";
            email = "";
            phone = "";
            DOB = DateTime.Now;
            Address = "";
            ImagePath = "";
            gender =-1;
        }
        private clsPeople(int id, string nationalno, string fn, string sn, string tn, string fourthname,
            int gender, DateTime DOB, int countryid, string phone, string email, string Address, string imgpath)
        {
            this.PersonID = id;
            this.NationalNo = nationalno;
            this.firstname = fn;
            this.secname = sn;
            this.thirdname = tn;
            this.lastname = fourthname;
            this.email = email;
            this.phone = phone;
            this.gender = gender;
            this.DOB = DOB;
            this.countryid = countryid;
            this.ImagePath = imgpath;
            this.Address = Address;
            this.Mode = enMode.Update;
        }
        public static clsPeople Find(int id)
        {
            string nationalno = "", fn = "", sn = "", tn = "", fourthname = "", email = "", phone = "", address = "", imagePath = "";
            int Countryid = 0,gender=0;
            DateTime dOB = DateTime.Now;
            if (clsPeopleData.GetPersonByID(id, ref nationalno, ref fn, ref sn, ref tn, ref fourthname, ref gender, ref email, ref phone, ref dOB, ref Countryid, ref address, ref imagePath))
            {
                return new clsPeople(id, nationalno, fn, sn, tn, fourthname, gender, dOB, Countryid, phone, email, address, imagePath);
            }
            else
            {
                return null;
            }
        }
        public static clsPeople Find(string nno)
        {
            int id = 0;
            string fn = "", sn = "", tn = "", fourthname = "", email = "", phone = "", address = "", imagePath = "";
            int Countryid = 0, gender = 0;
            DateTime dOB = DateTime.Now;
            if (clsPeopleData.GetPersonByNNO(ref id, nno, ref fn, ref sn, ref tn, ref fourthname, ref gender, ref email, ref phone, ref dOB, ref Countryid, ref address, ref imagePath))
            {
                return new clsPeople(id, nno, fn, sn, tn, fourthname, gender, dOB, Countryid, phone, email, address, imagePath);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleData.AddNewPerson(this.NationalNo, this.firstname, this.secname, this.thirdname, this.lastname,
                this.DOB, this.gender, this.Address, this.phone, this.email, this.countryid, this.ImagePath);
            return this.PersonID != -1;
        }
        private bool _UpdatePerson()
        {
            return clsPeopleData.UpdatePerson(this.PersonID,
                this.NationalNo, this.firstname, this.secname, this.thirdname,
                this.lastname, this.DOB, this.gender, this.Address, this.phone,
                this.email, this.countryid, this.ImagePath);
        }
        public static bool DeletePerson(int id)
        {
            return clsPeopleData.DeletePerson(id);
        }
        public static DataTable GetAllPersons()
        {
            return clsPeopleData.GetAllPersonsWithCountryName();
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }
        public static bool IsPersonExist(int id)
        {
            return clsPeopleData.IsPersonExist(id);
        }
        public static bool IsPersonExistWithNNO(string NNO, int ExcludedID)
        {
            return clsPeopleData.IsPersonExistWithNNO(NNO, ExcludedID);
        }
    }
}
