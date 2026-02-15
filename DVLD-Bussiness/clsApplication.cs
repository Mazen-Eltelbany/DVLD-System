using Applications_DataAccessLayer;
using DVLD_Bussiness;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Applications_BussinessLayer
{
    public class clsApplication
    {
        public  enum enMode { AddNew=0,Update=1};
        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };
        public enMode Mode { get; set; }
        public enum enStatus { New=1,Cancelled=2,Completed=3}
        public int AppID {  set; get; }
        public int PersonID {  get; set; }
        public clsPeople PersonInfo;
        public string ApplicantFullName
        {
            get
            {
                return clsPeople.Find(PersonID).FullName;
            }
        }
        public DateTime AppDate { get; set; }
        public int AppTypeID {  get; set; }
        public clsApplicationTypes apptypeinfo;
        public enStatus AppStatus {  get; set; }
        public string StatusText
        {
            get
            {
                switch (AppStatus)
                {
                    case enStatus.New:
                        return "New";
                    case enStatus.Cancelled:
                        return "Cancelled";
                    case enStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }
        public DateTime LastStatusDate {  get; set; }

        public double PaidFees {  get; set; }
        public int UserID {  get; set; }
        public clsUsers CUInfo;
        public clsApplication()
        {
            AppID = -1;
            PersonID = -1;
            AppDate = DateTime.Now;
            AppTypeID = -1;
            AppStatus = enStatus.New;
            LastStatusDate = DateTime.Now;
            PaidFees = 0;
            UserID = -1;
            Mode = enMode.AddNew;
        }
        private clsApplication(int appid, int personid, DateTime date, int apptypeid, enStatus appstatus, DateTime laststatusdate,double paidfees,int userid)
        {
            this.AppID=appid;
            this.PersonID=personid;
            this.PersonInfo = clsPeople.Find(personid);
            this.AppDate = date;
            this.AppTypeID = apptypeid;
            this.apptypeinfo = clsApplicationTypes.Find(apptypeid);
            this.AppStatus = appstatus;
            this.LastStatusDate = laststatusdate;
            this.UserID = userid;
            this.CUInfo=clsUsers.FindbyID(userid);
            this.PaidFees = paidfees;
            Mode = enMode.Update;
        }
        public static clsApplication Find(int appid)
        {
            int personid=0,apptypeid=0,appstatus=0,userid=0;
            double paidfees = 0;
            DateTime appdate = DateTime.Now,laststatusdate=DateTime.Now;
            if(clsApplicationData.Find(appid,ref personid,ref appdate,ref apptypeid,ref appstatus,ref laststatusdate,ref paidfees,ref userid))
            {
                return new clsApplication(appid, personid, appdate, apptypeid, (enStatus)appstatus, laststatusdate, paidfees, userid);

            }
            else
            {
                return null;
            }
        }
        private bool _Add()
        {
            this.AppID = clsApplicationData.Add(this.PersonID, this.AppDate, this.AppTypeID, (int)this.AppStatus, this.LastStatusDate, this.PaidFees,this.UserID);
            return this.AppID != -1;
        }
        private bool _Update()
        {
            return clsApplicationData.Update(this.AppID, this.PersonID, this.AppDate, this.AppTypeID, (byte)this.AppStatus, this.LastStatusDate, this.PaidFees, this.UserID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_Add())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _Update();
            }
            return false;
        }
        public static bool Delete(int id)
        {
            return clsApplicationData.Delete(id);
        }
        public  bool Cancel()
        {
            return clsApplicationData.UpdateStatus(this.AppID, 2);
        }
        public bool SetCompleted()
        {
            return clsApplicationData.UpdateStatus(this.AppID, 3);
        }
        public static bool IsApplicationExist(int appid)
        {
            return clsApplicationData.IsApplicationExists(appid);
        }
        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHasActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return DoesPersonHaveActiveApplication(this.PersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplication.enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationID(PersonID, (int)ApplicationTypeID);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, clsApplication.enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplication.enApplicationType ApplicationTypeID)
        {
            return GetActiveApplicationID(this.PersonID, ApplicationTypeID);
        }
    }
}
