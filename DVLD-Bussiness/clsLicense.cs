using Applications_BussinessLayer;
using DetainedLicense_Bussiness;
using DVLD_Bussiness;
using License_DataAccess;
using LicenseClasses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace License_BussinessLayer
{
    public class clsLicense
    {
        public enum enMode { Add=0,Update=1}
        public enMode Mode { get; set; }
        public enum enIssueReason { FirstTime=1,Renew=2,DamagedReplacement=3,LostReplacement=4}
        public int LicenseID { private set; get; }
        public int AppID {  set; get; }
        public int DriverID {  set; get; }
        public clsDrivers DriverInfo {  set; get; }
        public int LicenseClassID {  set; get; }
        public clsLicenseClasses LicenseClassInfo {  set; get; }
        public DateTime IssueDate {  set; get; }
        public DateTime ExpirationDate {  set; get; }
        public string Notes {  set; get; }
        public double PaidFees { set; get; }
        public bool IsActive {  set; get; }
        public enIssueReason IssuedReason{set; get; }
        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssuedReason);
            }
        }
        public clsDetainedLicense DetainedInfo {  set; get; }
        public bool IsDetained
        {
            get { return clsDetainedLicense.IsLicenseDetained(this.LicenseID); }
        }
        public int CUID {  set; get; }
        public clsLicense()
        {
            this.LicenseID = -1;
            this.AppID = 0;
            this.DriverID = 0;
            this.LicenseClassID = 0;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = false;
            this.IssuedReason = 0;
            this.CUID = 0;
            Mode = enMode.Add;
        }
        private clsLicense(int licenseid, int appid,int driverid,int licenseclassid,DateTime issuedate,DateTime expdate,string notes,double paidfees,bool isactive,enIssueReason issuereason,int cuid)
        {
            this.LicenseID = licenseid;
            this.AppID = appid;
            this.DriverID = driverid;
            this.DriverInfo = clsDrivers.Find(driverid);
            this.LicenseClassID = licenseclassid;
            this.LicenseClassInfo = clsLicenseClasses.Find(licenseclassid);
            this.IssueDate = issuedate;
            this.Notes = notes;
            this.ExpirationDate= expdate;
            this.PaidFees= paidfees;
            this.CUID= cuid;
            this.IsActive = isactive;
            this.IssuedReason = issuereason;
            this.DetainedInfo = clsDetainedLicense.FindByLicenseID(this.LicenseID);
            Mode = enMode.Update;
        }
        public static clsLicense Find(int licenseid)
        {
            int appid=0,driverid=0,licenseclassid=0,cuid=0,issuereaseon=0;
            double paidfees = 0;
            DateTime issuedate=DateTime.Now, expdate=DateTime.Now;
            bool isactive = false;
            string notes = "";
            if (clsLicenseData.Find( licenseid, ref  appid, ref  driverid, ref  licenseclassid, ref issuedate, ref  expdate, ref  notes, ref  paidfees, ref  isactive, ref  issuereaseon, ref cuid))
            {
                return new clsLicense(licenseid,appid,driverid,licenseclassid,issuedate,expdate,notes,paidfees,isactive,(enIssueReason)issuereaseon,cuid);
            }
            else
            {
                return null;
            }
        }
        public static clsLicense FindByAppID(int appid)
        {
            int licenseid=0,driverid=0,licenseclassid=0,cuid=0,issuereaseon=0;
            double paidfees = 0;
            DateTime issuedate=DateTime.Now, expdate=DateTime.Now;
            bool isactive = false;
            string notes = "";
            if (clsLicenseData.FindByAPPID( ref licenseid,  appid, ref  driverid, ref  licenseclassid, ref issuedate, ref  expdate, ref  notes, ref  paidfees, ref  isactive, ref  issuereaseon, ref cuid))
            {
                return new clsLicense(licenseid,appid,driverid,licenseclassid,issuedate,expdate,notes,paidfees,isactive,(enIssueReason)issuereaseon,cuid);
            }
            else
            {
                return null;
            }
        }
        private bool _AddLicense()
        {
            this.LicenseID = clsLicenseData.AddLicense(this.AppID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (int)this.IssuedReason, this.CUID);
            return this.LicenseID != -1;
        }
        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(this.LicenseID, this.AppID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (int)this.IssuedReason, this.CUID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateLicense();
            }
            return false;
        }
        public static bool DeleteLicense(int licenseid) 
        {
            return clsLicenseData.DeleteLicense(licenseid);
        }
        public static DataTable GetLicenseWithClassName(int did)
        {
            return clsLicenseData.GetLicenseWithClassName(did);
        }
        public static bool IsDriverHasActiveLicenseInThisClass(int did, int classid)
        {
            return clsLicenseData.IsDriverHasActiveLicenseInThisClass(did,classid);
        }
        public static bool IsLicenseExistsByPersonID(int personid, int classid)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(personid, classid) != -1;
        }
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {

            return clsLicenseData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);

        }
        public static DataTable GetDriverLicenses(int did)
        {
            return clsLicenseData.GetDriverLicenses(did);
        }
        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }
        public bool DeactivateCurrentLicense()
        {
            return clsLicenseData.DeactivateLicense(this.LicenseID);
        }
        public static string GetIssueReasonText(enIssueReason IssueReason)
        {

            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for Damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }
        public int DetainLicense(float FineFees,int CUID)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();
            detainedLicense.LicenseID = this.LicenseID;
            detainedLicense.DetainDate=DateTime.Now;
            detainedLicense.FineFees= FineFees;
            detainedLicense.CUID = CUID;
            if (!detainedLicense.Save())
            {
                return -1;
            }
            return detainedLicense.DetainedID;
        }
        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int AppID)
        {
            clsApplication Application = new clsApplication();
            Application.PersonID = this.DriverInfo.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.AppStatus = clsApplication.enStatus.New;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).Fees;
            Application.UserID = ReleasedByUserID;
            if (!Application.Save())
            {
                AppID = -1;
                return false;
            }
            AppID = Application.AppID;
            return this.DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, Application.AppID);
        }
        public clsLicense RenewLicense(string Notes, int CreatedByUserID)
        {

            //First Create Applicaiton 
            clsApplication Application = new clsApplication();

            Application.PersonID = this.DriverInfo.PersonID;
            Application.AppDate = DateTime.Now;
            Application.AppTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            Application.AppStatus = clsApplication.enStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).Fees;
            Application.UserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.AppID = Application.AppID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;

            int DefaultValidityLength = this.LicenseClassInfo.DefaultValidityLength;

            NewLicense.ExpirationDate = DateTime.Now.AddYears(DefaultValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssuedReason = clsLicense.enIssueReason.Renew;
            NewLicense.CUID = CreatedByUserID;


            if (!NewLicense.Save())
            {
                return null;
            }

            //we need to deactivate the old License.
            DeactivateCurrentLicense();

            return NewLicense;
        }
        public clsLicense Replace(enIssueReason IssueReason, int CreatedByUserID)
        {


            //First Create Applicaiton 
            clsApplication Application = new clsApplication();

            Application.PersonID = this.DriverInfo.PersonID;
            Application.AppDate = DateTime.Now;

            Application.AppTypeID = (IssueReason == enIssueReason.DamagedReplacement) ?
                (int)clsApplication.enApplicationType.ReplaceDamagedDrivingLicense :
                (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;

            Application.AppStatus = clsApplication.enStatus.Completed;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationTypes.Find(Application.AppTypeID).Fees;
            Application.UserID = CreatedByUserID;

            if (!Application.Save())
            {
                return null;
            }

            clsLicense NewLicense = new clsLicense();

            NewLicense.AppID = Application.AppID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = this.ExpirationDate;
            NewLicense.Notes = this.Notes;
            NewLicense.PaidFees = 0;// no fees for the license because it's a replacement.
            NewLicense.IsActive = true;
            NewLicense.IssuedReason = IssueReason;
            NewLicense.CUID = CreatedByUserID;



            if (!NewLicense.Save())
            {
                return null;
            }

            //we need to deactivate the old License.
            DeactivateCurrentLicense();

            return NewLicense;
        }
    }
}
