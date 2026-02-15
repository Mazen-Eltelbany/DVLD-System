using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestsType_DataAccessLayer;

namespace TestsType_BussinessLayer
{
    public class clsTestsType
    {
        public enum enTestType { VisionTest=1,WrittenTest=2,StreetTest=3};
        public enTestType TestTypeID { get; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public double TestTypeFees {  get; set; }
        public clsTestsType()
        {
            TestTypeID =enTestType.VisionTest;
            TestTypeDescription = "";
            TestTypeTitle = "";
            TestTypeFees = 0;
        }
        public clsTestsType(enTestType testTypeID,string testTypeTitle, string testTypeDescription, double testTypeFees)
        {
            this.TestTypeID = testTypeID;
            this.TestTypeTitle = testTypeTitle;
            this.TestTypeDescription = testTypeDescription;
            this.TestTypeFees = testTypeFees;
        }
        public static clsTestsType Find(enTestType id)
        {
            string title="",description="";
            double fees = 0;
            if (clsTestsTypeData.Find((int)id,ref title,ref description,ref fees))
            { 
                return new clsTestsType(id,title,description,fees);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllTestsTypes()
        {
            return clsTestsTypeData.GetAllTypes();
        }
        public bool Update()
        {
            return clsTestsTypeData.Update((int)this.TestTypeID,this.TestTypeTitle,this.TestTypeDescription,this.TestTypeFees);
        }
    }
}
