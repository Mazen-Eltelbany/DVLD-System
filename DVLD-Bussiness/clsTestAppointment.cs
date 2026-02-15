using Applications_BussinessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TestAppointement_DataAccess;
using TestsType_BussinessLayer;
using TestsType_DataAccessLayer;

namespace TestAppointement_Bussiness
{
    public class clsTestAppointment
    {
        public enum enMode {AddNew=0,Update=1};
        public enMode Mode { get; set; }
        public int TestAppointmentID { private set; get; }
        public clsTestsType.enTestType TestTypeID { set; get; }
        public int LDLAppID { set; get; }
        public DateTime AppointmentDate { set; get; }
        public double PaidFees { set; get; }
        public int CUID { set; get; }
        public bool IsLocked { set; get; }
        public int RetakeTestApplicationID {  set; get; }
        public clsApplication RetakeTestAppInfo {  set; get; }
        public int TestID { get { return _GetTestID(); } }

        public clsTestAppointment()
        {
            TestAppointmentID = -1;
            TestTypeID = clsTestsType.enTestType.VisionTest;
            AppointmentDate = DateTime.Now;
            PaidFees = 0;
            CUID = -1;
            this.RetakeTestApplicationID = -1;
            Mode= enMode.AddNew;
        }
       
        private clsTestAppointment(int testAppointmentID, clsTestsType.enTestType testTypeID, int lDLAppID, DateTime appointmentDate, double paidFees, int cUID, bool isLocked,int retaketestappid)
        {
            TestAppointmentID = testAppointmentID;
            TestTypeID = testTypeID;
            this.RetakeTestApplicationID= retaketestappid;
            this.RetakeTestAppInfo = clsApplication.Find(retaketestappid);
            LDLAppID = lDLAppID;
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CUID = cUID;
            IsLocked = isLocked;
            Mode = enMode.Update;
        }
        public static clsTestAppointment Find(int testAppointmentID)
        {
            int ttID = 0, ldlappid = 0, cuid = 0,retaketestid=0;
            bool islocked=false;
            DateTime appointmentDate = DateTime.Now;
            double paidFees = 0;
            if(clsTestAppointementData.Find(testAppointmentID,ref  ttID,ref ldlappid,ref appointmentDate,ref paidFees,ref cuid,ref islocked,ref retaketestid))
            {
                return new clsTestAppointment(testAppointmentID, (clsTestsType.enTestType)ttID, ldlappid, appointmentDate, paidFees, cuid, islocked,retaketestid);
            }
            else
            {
                return null;
            }

        }
        public static clsTestAppointment FindLastAppointment(int LDLID,clsTestsType.enTestType TestTypeID)
        {
            int TestAppointmentID=0, cuid = 0,retaketestid=0;
            bool islocked=false;
            DateTime appointmentDate = DateTime.Now;
            double paidFees = 0;
            if(clsTestAppointementData.FindLastTestAppointment(ref TestAppointmentID, (int)TestTypeID, LDLID,ref appointmentDate,ref paidFees,ref cuid,ref islocked,ref retaketestid))
            {
                return new clsTestAppointment(TestAppointmentID, TestTypeID, LDLID, appointmentDate, paidFees, cuid, islocked,retaketestid);
            }
            else
            {
                return null;
            }

        }
        public static clsTestAppointment FindByLDLIDandTestTypeID(int LDLID,int testtypeid)
        {
            int  testAppointmentID = 0, cuid = 0,rid=0;
            bool islocked=false;
            DateTime appointmentDate = DateTime.Now;
            double paidFees = 0;
            if(clsTestAppointementData.FindByLDLIDAndTestTypeID(ref testAppointmentID, testtypeid, LDLID,ref appointmentDate,ref paidFees,ref cuid,ref islocked,ref rid))
            {
                return new clsTestAppointment(testAppointmentID, (clsTestsType.enTestType)testtypeid, LDLID, appointmentDate, paidFees, cuid, islocked,rid);
            }
            else
            {
                return  null;
            }

        }
        //public static clsTestAppointment FindAppointementView(int tapID)
        //{
        //   int ldlappid = 0;
        //    string ttTitle = "", classname = "",fullname="";
        //    bool islocked = false;
        //    DateTime appointmentDate = DateTime.Now;
        //    double paidFees = 0;
        //    if (clsTestAppointementData.FindAppointementView(tapID, ref ldlappid, ref ttTitle, ref classname, ref appointmentDate, ref paidFees, ref fullname,ref islocked))
        //    {
        //        return new clsTestAppointment(tapID,ldlappid,ttTitle,classname,appointmentDate,paidFees,fullname, islocked);
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
        private bool _Add()
        {
            this.TestAppointmentID =clsTestAppointementData.AddAppointment((int)this.TestTypeID,this.LDLAppID,this.AppointmentDate,this.PaidFees,this.CUID,this.IsLocked,this.RetakeTestApplicationID);
            return this.TestAppointmentID != -1;
        }
        private bool _Update()
        {
            return clsTestAppointementData.UpdateAppointment(this.TestAppointmentID, this.AppointmentDate,this.IsLocked);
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
        public static bool DeleteAppointment(int tapid)
        {
            return clsTestAppointementData.DeleteAppointment(tapid);
        }
        public static DataTable GetAllTestAppointmentViewsByLDL(int LDLAPPID,string testtypetitle)
        {
            return clsTestAppointementData.GetAllTestAppointmentViewsByLDL(LDLAPPID,testtypetitle) ;
        }
        public static DataTable GetAllTestAppointmen()
        {
            return clsTestAppointementData.GetAllTestAppointments() ;
        }
        public DataTable GetApplicationTestAppointmentsPerTestType(clsTestsType.enTestType TestTypeID)
        {
            return clsTestAppointementData.GetApplicationTestAppointmentsPerTestType(this.LDLAppID, (int)TestTypeID);

        }
        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, clsTestsType.enTestType TestTypeID)
        {
            return clsTestAppointementData.GetApplicationTestAppointmentsPerTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        private int _GetTestID()
        {
            return clsTestAppointementData.GetTestID(TestAppointmentID);
        }
    }
}
