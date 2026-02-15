using Applications_BussinessLayer;
using DVLD_Bussiness;
using License_BussinessLayer;
using LicenseClasses;
using LocalDrivingLicense_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_BussinessLayer;
using TestsType_BussinessLayer;

namespace LocalDrivingLicense_BussinessLayer
{
    public class clsLDLApplication:clsApplication
    {
        public enum enMode { AddNew=0,Update=1 }
        public enMode Mode{ get; set; }
        public int LDLID { private set; get; }
        public int LicenseClassID { get; set; }
        public clsLicenseClasses LicenseClassInfo;
        public string PersonFullName
        {
            get
            {
                return base.PersonInfo.FullName;
            }
        }
        public clsLDLApplication()
        {
            LDLID = -1;
            LicenseClassID = 0;
            Mode = enMode.AddNew;
        }
        private clsLDLApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int ApplicantPersonID,
                   DateTime ApplicationDate, int ApplicationTypeID,
                    enStatus ApplicationStatus, DateTime LastStatusDate,
                    double PaidFees, int CreatedByUserID, int LicenseClassID)

        {
            this.LDLID = LocalDrivingLicenseApplicationID; ;
            this.AppID = ApplicationID;
            this.PersonID = ApplicantPersonID;
            this.AppDate = ApplicationDate;
            this.AppTypeID = (int)ApplicationTypeID;
            this.AppStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.UserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;
            this.LicenseClassInfo = clsLicenseClasses.Find(LicenseClassID);
            Mode = enMode.Update;
        }
        public static clsLDLApplication Find(int ldlid)
        {
            int appid = 0, lcid = 0;
            bool isfound = clsLDLData.Find(ldlid, ref appid, ref lcid);
            if (isfound)
            {
                clsApplication app = clsApplication.Find(appid);
                return new clsLDLApplication(ldlid, app.AppID, app.PersonID, app.AppDate, app.AppTypeID, app.AppStatus, app.LastStatusDate, app.PaidFees, app.UserID, lcid);
            }
            else
            {
                return null;
            }
        }
        public static clsLDLApplication FindByAppID(int Appid)
        {
            int ldlid = 0, lcid = 0;
            bool isfound = clsLDLData.FindByAppID(ref ldlid,Appid, ref lcid);
            if (isfound)
            {
                clsApplication app = clsApplication.Find(Appid);
                return new clsLDLApplication(ldlid, app.AppID, app.PersonID, app.AppDate, app.AppTypeID, app.AppStatus, app.LastStatusDate, app.PaidFees, app.UserID, lcid);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllLDL()
        {
            return clsLDLData.GetAllLDL();
        }
        private bool _Add()
        {
            this.LDLID=clsLDLData.Add(this.AppID, this.LicenseClassID);
            return this.LDLID != -1;
        }
        private bool _Update()
        {
            return clsLDLData.Update(this.LDLID,this.AppID,this.LicenseClassID);
        }
        public bool Save()
        {
                base.Mode = (clsApplication.enMode)Mode;
                if (!base.Save()) return false;
            Console.WriteLine(this.AppID);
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
        public static bool Delete(int LDLID)
        {
            return clsLDLData.Delete(LDLID);
        }

        public static bool IsHasLicenseInThisClass(int personid, int classid)
        {
            return clsLDLData.HasNewApplicationInSameClass(personid, classid);
        }
        public bool DoesPassTestType(clsTestsType.enTestType testtypeid)
        {
            return clsLDLData.DoesPassTestType(this.LDLID,(int)testtypeid);
        }
        public bool DoesPassPreviousTest(clsTestsType.enTestType currenttesttype)
        {
            switch (currenttesttype)
            {
                case clsTestsType.enTestType.VisionTest:
                    return true;
                case clsTestsType.enTestType.WrittenTest:
                   return this.DoesPassTestType(clsTestsType.enTestType.VisionTest);
                case clsTestsType.enTestType.StreetTest:
                    return DoesPassPreviousTest(clsTestsType.enTestType.WrittenTest);
                default : return false;
            }
        }
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, clsTestsType.enTestType TestTypeID)

        {
            return clsLDLData.DoesPassTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public bool DoesAttendTestType(clsTestsType.enTestType TestTypeID)

        {
            return clsLDLData.DoesAttendTestType(this.LDLID, (int)TestTypeID);
        }
        public byte TotalTrialsPerTest(clsTestsType.enTestType TestTypeID)
        {
            return clsLDLData.TotalTrialsPerTest(this.LDLID, (int)TestTypeID);
        }
        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, clsTestsType.enTestType TestTypeID)

        {
            return clsLDLData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public static bool AttendedTest(int LocalDrivingLicenseApplicationID, clsTestsType.enTestType TestTypeID)

        {
            return clsLDLData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, (int)TestTypeID) > 0;
        }
        public bool AttendedTest(clsTestsType.enTestType TestTypeID)

        {
            return clsLDLData.TotalTrialsPerTest(this.LDLID, (int)TestTypeID) > 0;
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, clsTestsType.enTestType TestTypeID)

        {

            return clsLDLData.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public bool IsThereAnActiveScheduledTest(clsTestsType.enTestType TestTypeID)

        {

            return clsLDLData.IsThereAnActiveScheduledTest(this.LDLID, (int)TestTypeID);
        }
        //public clsTest GetLastTestPerTestType(clsTestsType.enTestType TestTypeID)
        //{
        //    return clsTest.FindLastTestPerPersonAndLicenseClass(this.ApplicantPersonID, this.LicenseClassID, TestTypeID);
        //}

        public byte GetPassedTestCount()
        {
            return clsTest.GetPassedTestCount(this.LDLID);
        }

        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTest.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }

        public bool PassedAllTests()
        {
            return clsTest.PassedAllTests(this.LDLID);
        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            //if total passed test less than 3 it will return false otherwise will return true
            return clsTest.PassedAllTests(LocalDrivingLicenseApplicationID);
        }
        public int GetActiveLicenseID()
        {//this will get the license id that belongs to this application
            return clsLicense.GetActiveLicenseIDByPersonID(this.PersonID, this.LicenseClassID);
        }
        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
        }
        public clsTest GetLastTestPerTestType(clsTestsType.enTestType testtype)
        {
            return clsTest.FindLastTestPerPersonAndLicenseClass(this.PersonID,this.LicenseClassID,testtype);
        }
        public int IssueLicenseForTheFirtTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;

            clsDrivers Driver = clsDrivers.FindbyPersonID(this.PersonID);

            if (Driver == null)
            {
                //we check if the driver already there for this person.
                Driver = new clsDrivers();

                Driver.PersonID = this.PersonID;
                Driver.UserID = CreatedByUserID;
                if (Driver.Save())
                {
                    DriverID = Driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = Driver.DriverID;
            }
            //now we diver is there, so we add new licesnse

            clsLicense License = new clsLicense();
            License.AppID = this.AppID;
            License.DriverID = DriverID;
            License.LicenseClassID = this.LicenseClassID;
            License.IssueDate = DateTime.Now;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            License.Notes = Notes;
            License.PaidFees = this.LicenseClassInfo.ClassFees;
            License.IsActive = true;
            License.IssuedReason = clsLicense.enIssueReason.FirstTime;
            License.CUID = CreatedByUserID;

            if (License.Save())
            {
                //now we should set the application status to complete.
                this.SetCompleted();

                return License.LicenseID;
            }

            else
                return -1;
        }
    }
}
