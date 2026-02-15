using LDL_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LDL_BussinessLayer
{
    public class clsLDLview
    {
        public enum enMode {AddNew=0,Update=1};
        public enum enStatus { New=0,Completed=1,Cancelled=-1}
        public enMode mode { get; set; }
        public int LDLAPPID { get; }
        public string ClassName { get; set; }
        public string NationalNo {  get; set; }
        public string FullName {  get; set; }
        public DateTime AppDate {  get; set; }
        public int PassedTestCount {  get; set; }
        public enStatus Status { get; set; }
        public clsLDLview()
        {
            mode = enMode.AddNew;
            LDLAPPID = -1;
            ClassName = "";
            NationalNo = "";
            FullName ="";
            AppDate = DateTime.Now;
            PassedTestCount = 0;
            Status = enStatus.New;
        }
        private clsLDLview(int id,string classname,string nationalNo,string fullName,DateTime dateofApp,int testcount,enStatus status)
        {
            this.LDLAPPID = id;
            this.ClassName = classname;
            this.NationalNo = nationalNo;
            this.FullName = fullName;
            this.PassedTestCount=testcount;
            this.Status = status;
            this.AppDate = dateofApp;
            mode = enMode.Update;
        }
        public static clsLDLview Find(int id)
        {
            string classname="", nationalNo="",fullname="";
            int testcount=0;
            string statusstr = "";
            DateTime date=DateTime.Now;
            if (clsLDLviewData.Find(id,ref classname,ref nationalNo,ref fullname,ref date,ref testcount,ref statusstr))
            {
                if(!Enum.TryParse(statusstr,true,out enStatus status)){
                    status=enStatus.New;
                }
                return new clsLDLview(id,classname,nationalNo,fullname,date,testcount,status);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllLDLApplications()
        {
            return clsLDLviewData.GetAllLDLApplications();
        }
        //private bool _Add()
        //{
        //    int id = clsLDLDataAcess.Add(this.ClassName,this.NationalNo,this.FullName,this.AppDate,this.PassedTestCount,this.Status.ToString());
        //    return id != -1;
        //} 

        //public bool Save()
        //{
        //    switch (mode)
        //    {
        //        case enMode.AddNew:
        //            if (_Add())
        //            {
        //                mode=enMode.Update;
        //                return true;
        //            }
        //            else
        //            {
        //                return false;
        //            }
        //        case enMode.Update:

        //    }
        //}
    }
}
