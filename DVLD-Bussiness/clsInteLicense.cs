using Applications_BussinessLayer;
using DVLD_Bussiness;
using InternationalLicense_DataAccess;
using License_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternationalLicense_Bussiness
{
    public class clsInteLicense:clsApplication
    {
        public enum enMode { Add = 1, Update = 2 }
        public enMode Mode { get; set; }
        public int InternationalLicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public clsDrivers DriverInfo {  get; set; }
        public int IssueUsingLDLID {  get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpDate { get; set; }
        public bool isActive {  get; set; }
        public int CUID {  get; set; }
        public clsInteLicense()
        {
            InternationalLicenseID = -1;
            ApplicationID = 0;
            DriverID = 0;
            IssueUsingLDLID = 0;
            IssueDate = DateTime.Now;
            ExpDate = DateTime.Now;
            isActive = false;
            CUID = 0;
            Mode= enMode.Add;
        }
        private clsInteLicense(int appid,int personid,DateTime AppDate,enStatus AppStatus,DateTime LastStatusDate,double PaidFees,int cuid, int ilid,int driverid,int issueusingldlid,DateTime idate,DateTime expdate,bool isactive)
        {
            base.AppID= appid;
            base.PersonID= personid;
            base.AppDate= AppDate;
            base.AppStatus= AppStatus;
            base.LastStatusDate= LastStatusDate;
            base.AppTypeID = (int)enApplicationType.NewInternationalLicense;
            base.UserID = cuid;
            base.PaidFees = PaidFees;

            this.InternationalLicenseID = ilid;
            this.ApplicationID = appid;
            this.DriverID = driverid;
            this.IssueUsingLDLID= issueusingldlid;
            this.IssueDate = idate;
            this.ExpDate = expdate;
            this.CUID = cuid;
            this.isActive = isactive;
            this.DriverInfo = clsDrivers.Find(driverid);
            Mode= enMode.Update;
        }
        public static clsInteLicense FindByID(int ilid)
        {
            int appid = 0, driverid = 0, issueusingldlid = 0, cuid = 0;
            DateTime idate= DateTime.Now,expdate=DateTime.Now;
            bool isActive = false;
            if (clsInteLicenseData.FindByID(ilid,ref appid,ref driverid,ref issueusingldlid,ref idate,ref expdate,ref isActive,ref cuid))
            {
                clsApplication Application=clsApplication.Find(appid);
                return new clsInteLicense(Application.AppID, Application.PersonID, Application.AppDate, Application.AppStatus, Application.LastStatusDate,Application.PaidFees,Application.UserID, ilid, driverid, issueusingldlid, idate, expdate, isActive);
            }
            else
            {
                return null;
            }
        }
        private bool _AddInternationalLicense()
        {
            this.InternationalLicenseID = clsInteLicenseData.AddInternationalLicense(this.ApplicationID, this.DriverID, this.IssueUsingLDLID, this.IssueDate, this.ExpDate, this.isActive, this.CUID);
            return this.InternationalLicenseID != -1;
        }
        private bool _UpdateInternationLicense()
        {
            return clsInteLicenseData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID, this.IssueUsingLDLID, this.IssueDate, this.ExpDate, this.isActive, this.CUID);
        }
        public static bool DeleteInternationalLicense(int ilid)
        {
            return clsInteLicenseData.DeleteInternationalLicense(ilid);
        }
        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if (!base.Save())
            {
                return false;
            }
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateInternationLicense();
            }
            return false;
        }
        public static DataTable GetAllInternationalLicense()
        {
            return clsInteLicenseData.GetAllInternationalLicenses();
        }
        public static DataTable GetInternationalLicensesOfDriverByID(int DriverID)
        {
            return clsInteLicenseData.GetInternationalLicensesForDriverByDriverID(DriverID);
        }
        public static int GetActiveInternationalLicenseIDByDriverID(int did)
        {
            return clsInteLicenseData.GetActiveInternationalLicenseIDByDriverID(did);
        }
    }
}
