using DetainedLicense_DataAccess;
using DVLD_Bussiness;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DetainedLicense_Bussiness
{
    public class clsDetainedLicense
    {
        public enum enMode {Add=0,Update=1 };
        public enMode Mode { get; set; }
        public int DetainedID {  get; private set; }
        public int LicenseID {  get; set; }
        public DateTime DetainDate {  get;  set; }
        public double FineFees {  get; set; }
        public int CUID {  get; set; }
        public clsUsers CUInfo { get; set; }
        public bool IsReleased {  get; set; }
        public DateTime ReleaseDate {  get; set; }
        public int ReleasedByUserID {  get; set; }
        public clsUsers RCUInfo { get; set; }

        public int ReleasedAppID {  get; set; }
        public clsDetainedLicense()
        {
            Mode = enMode.Add;
            DetainedID = -1;
            LicenseID = 0;
            FineFees = 0;
            DetainDate = DateTime.Now;
            ReleaseDate = DateTime.Now;
            CUID = 0;
            IsReleased = false;
            ReleasedAppID = 0;
            ReleasedByUserID = 0;
        }
        private clsDetainedLicense(int detid,int licenseid,DateTime detaindate,double finefees,int cuid,bool isreleased,DateTime releasedate,int releasebyuserid,int releaseappid)
        {
            this.DetainedID = detid;
            this.LicenseID = licenseid;
            this.DetainDate= detaindate;
            this.FineFees= finefees;
            this.CUID = cuid;
            this.CUInfo = clsUsers.FindbyID(cuid);
            this.IsReleased = isreleased;
            this.ReleaseDate = releasedate;
            this.ReleasedByUserID = releasebyuserid;
            this.RCUInfo = clsUsers.FindbyID(releasebyuserid);
            this.ReleasedAppID = releaseappid;
            Mode = enMode.Update;
        }
        public static clsDetainedLicense Find(int detid)
        {
            int lid = 0, cuid = 0, rbyuserid = 0, rappid = 0;
            double finefees = 0;
            bool isreleased = false;
            DateTime detaindate = DateTime.Now,releasedate=DateTime.Now;
            if (clsDetainedLicenseData.Find(detid,ref lid,ref detaindate,ref finefees,ref cuid,ref isreleased,ref releasedate,ref rbyuserid,ref rappid ))
            {
                return new clsDetainedLicense(detid, lid, detaindate, finefees, cuid, isreleased, releasedate, rbyuserid, rappid);
            }
            else
            {
                return null;
            }
        }
        public static clsDetainedLicense FindByLicenseID(int LID)
        {
            int detid = 0, cuid = 0, rbyuserid = 0, rappid = 0;
            double finefees = 0;
            bool isreleased = false;
            DateTime detaindate = DateTime.Now,releasedate=DateTime.Now;
            if (clsDetainedLicenseData.FindByLicenseID(ref detid, LID,ref detaindate,ref finefees,ref cuid,ref isreleased,ref releasedate,ref rbyuserid,ref rappid ))
            {
                return new clsDetainedLicense(detid,LID, detaindate, finefees, cuid, isreleased, releasedate, rbyuserid, rappid);
            }
            else
            {
                return null;
            }
        }
        private bool _AddDetainedLicense()
        {
            this.DetainedID = clsDetainedLicenseData.AddDetainedLicense(this.LicenseID, this.DetainDate, this.FineFees, this.CUID, this.IsReleased);
            return this.DetainedID != -1;
        }
        private bool _UpdateDetainedLicense()
        {
            return clsDetainedLicenseData.UpdateDetainedLicense(this.DetainedID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleasedAppID);
        }
        public static bool Delete(int detid)
        {
            return clsDetainedLicenseData.DeleteDetainedLicense(detid);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddDetainedLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateDetainedLicense();
            }
            return false;
        }
        public static bool IsLicenseDetained(int licid)
        {
            return clsDetainedLicenseData.IsLicenseDetained(licid);
        }
        public static DataTable GetAllDetainedLicenses()
        {
            return clsDetainedLicenseData.GetAllDetainedLicenses();
        }
        public bool ReleaseDetainedLicense(int ReleasedByUserID,int ReleaseApplicationID)
        {
            return clsDetainedLicenseData.ReleaseDetainedLicense(this.DetainedID, ReleasedByUserID, ReleaseApplicationID);
        }
    }
}
