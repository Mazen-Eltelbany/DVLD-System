using DVLD_DataAccess;
using InternationalLicense_Bussiness;
using License_BussinessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Bussiness
{
    public class clsDrivers
    {
        public enum enMode { Add = 0, Update = 1 }
        public enMode Mode { get; set; }
        public int DriverID { private set; get; }
        public int PersonID { set; get; }
        public clsPeople PersonInfo {get; set;}
        public int UserID { set; get; }
        public DateTime CreatedDate { set; get; }
        public clsDrivers()
        {
            DriverID = -1;
            PersonID = 0;
            UserID = 0;
            CreatedDate = DateTime.Now;
            Mode = enMode.Add;
        }
        private clsDrivers(int driverID, int personID, int userID, DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            PersonInfo = clsPeople.Find(personID);
            UserID = userID;
            CreatedDate = createdDate;
            Mode = enMode.Update;
        }
        public static clsDrivers Find(int driverid)
        {
            int pid = 0, userid = 0;
            DateTime createdDate = DateTime.Now;
            if (clsDriversData.Find(driverid, ref pid, ref userid, ref createdDate))
            {
                return new clsDrivers(driverid, pid, userid, createdDate);
            }
            else
            {
                return null;
            }
        }
        public static clsDrivers FindbyPersonID(int personid)
        {
            int driverid = 0, userid = 0;
            DateTime createdDate = DateTime.Now;
            if (clsDriversData.FindbyPersonID(ref driverid, personid, ref userid, ref createdDate))
            {
                return new clsDrivers(driverid, personid, userid, createdDate);
            }
            else
            {
                return null;
            }
        }
        private bool _AddDriver()
        {
            this.DriverID = clsDriversData.AddDriver(this.PersonID, this.UserID, this.CreatedDate);
            return DriverID != -1;
        }
        private bool _UpdateDriver()
        {
            return clsDriversData.UpdateDriver(this.DriverID, this.PersonID, this.UserID, this.CreatedDate);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddDriver())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateDriver();
            }
            return false;
        }
        public static bool IsPersonExist(int personid)
        {
            return clsDriversData.IsPersonExist(personid);
        }
        public static DataTable GetAllDrivers()
        {
            return clsDriversData.GetAllDrivers();
        }
        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetDriverLicenses(DriverID);
        }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return  clsInteLicense.GetInternationalLicensesOfDriverByID(DriverID);
        }

    }
}
