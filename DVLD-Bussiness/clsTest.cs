using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Test_DataAccessLayer;
using TestAppointement_Bussiness;
using TestsType_BussinessLayer;
using static TestsType_BussinessLayer.clsTestsType;

namespace Test_BussinessLayer
{
    public class clsTest
    {
        public enum enMode { Add=0,Update=1 }   
        public enMode Mode { get; set; }
        public int TestID { private set; get; }
        public int TestAppointmentID { set; get; }
        public clsTestAppointment TestAppointmentInfo {  set; get; }
        public bool TestResult {  set; get; }
        public string Notes {  set; get; }
        public int CUID {  set; get; }

        public clsTest() 
        {
            TestID = -1;
            TestAppointmentID = 0;
            TestResult = false;
            Notes = "";
            CUID = 0;
            Mode = enMode.Add;
        }
        private clsTest(int testID, int testAppointmentID,bool testResult, string notes, int cUID)
        {
            TestID = testID;
            TestAppointmentID = testAppointmentID;
            TestAppointmentInfo=clsTestAppointment.Find(testAppointmentID);
            TestResult = testResult;
            Notes = notes;
            CUID = cUID;
            Mode = enMode.Update;
        }
        public static clsTest Find(int testid)
        {
            int testappointmentid=0, cuid = 0;
            bool testresult = false;
            string notes = "";
            if(clsTestData.Find(testid,ref testappointmentid,ref testresult,ref notes,ref cuid))
            {
                return new clsTest(testid, testappointmentid, testresult, notes, cuid);
            }
            else
            {
                return null;
            }
        }
        public static clsTest FindByAppointmentID(int Appointmentid)
        {
            int testid=0, cuid = 0;
            bool testresult = false;
            string notes = "";
            if(clsTestData.FindByAppointmentID(ref testid,Appointmentid,ref testresult,ref notes,ref cuid))
            {
                return new clsTest(testid, Appointmentid, testresult, notes, cuid);
            }
            else
            {
                return null;
            }
        }
        private bool _AddTest()
        {
            this.TestID = clsTestData.AddTest(this.TestAppointmentID, this.TestResult, this.Notes,this.CUID);
            return this.TestID != -1;
        }
        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CUID);
        }
        public static bool DeleteTest(int testid)
        {
            return clsTestData.DeleteTest(testid);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    if (_AddTest())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateTest();
            }
            return false;
        }
        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            return clsTestData.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }
        public static clsTest FindLastTestPerPersonAndLicenseClass(int PersonID, int LicenseClassID, clsTestsType.enTestType TestTypeID)
        {    
                int TestID = -1;
                int TestAppointmentID = -1;
                bool TestResult = false; string Notes = ""; int CreatedByUserID = -1;

                if (clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass
                    (PersonID, LicenseClassID, (int)TestTypeID, ref TestID,
                ref TestAppointmentID, ref TestResult,
                ref Notes, ref CreatedByUserID))

                    return new clsTest(TestID,
                            TestAppointmentID, TestResult,
                            Notes, CreatedByUserID);
                else
                    return null;
            }
        public static bool PassedAllTests(int ldlappid)
        {
            return GetPassedTestCount(ldlappid) == 3;
        }
    }
}
