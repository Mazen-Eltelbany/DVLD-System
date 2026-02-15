using LicenseClasses_AccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LicenseClasses
{
    public class clsLicenseClasses
    {
        public int classID { get; }
        public string className { get; set; }
        public string ClassDesc { get; set; }
        public int MinAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public double ClassFees { get; set; }
        public clsLicenseClasses()
        {
            classID = -1;
            className = "";
            ClassDesc = "";
            MinAge = 0;
            DefaultValidityLength = 0;
            ClassFees = 0;
        }
        private clsLicenseClasses(int classid,string classname,string classdesc,int minage,int defaultvaliditylength,double classfees)
        {
            this.classID = classid;
            this.className = classname;
            this.ClassDesc = classdesc;
            this.MinAge = minage;
            this.DefaultValidityLength = defaultvaliditylength;
            this.ClassFees = classfees;
        }
        public static clsLicenseClasses Find(int classid)
        {
            int minage = 0, dvl = 0;
            double classfees = 0;
            string name="", desc = "";
            if(clsLicenseClassesData.Find(classid,ref name,ref desc,ref minage,ref dvl,ref classfees))
            {
                return new clsLicenseClasses(classid,name,desc,minage,dvl,classfees);
            }
            else
            {
                return null;
            }
        }
        public static clsLicenseClasses FindByClassName(string classname)
        {
            int minage = 0, dvl = 0,classid=0;
            double classfees = 0;
            string name="", desc = "";
            if(clsLicenseClassesData.FindByClassName(ref classid,name,ref desc,ref minage,ref dvl,ref classfees))
            {
                return new clsLicenseClasses(classid,name,desc,minage,dvl,classfees);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllClasses()
        {
            return clsLicenseClassesData.GetAllClasses();
        }

    }
}
