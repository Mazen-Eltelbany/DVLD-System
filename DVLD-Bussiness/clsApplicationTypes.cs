using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Bussiness
{
    public class clsApplicationTypes
    {
        public int TypeID;
        public string Title;
        public double Fees;
        public clsApplicationTypes()
        {
            this.TypeID = -1;
            this.Title = "";
            this.Fees = 0;
        }
        private clsApplicationTypes(int typeID, string title, double fees)
        {
            this.TypeID = typeID;
            this.Title = title;
            this.Fees = fees;
        }
        public static clsApplicationTypes Find(int id)
        {
            string title = "";
            double fees = 0;
            if (clsApplicationTypesData.Find(id, ref title, ref fees))
            {
                return new clsApplicationTypes(id, title, fees);
            }
            else
            {
                return null;
            }
        }
        public static DataTable GetAllTypes()
        {
            return clsApplicationTypesData.GetAllTypes();
        }
        public bool Update()
        {
            return clsApplicationTypesData.Update(this.TypeID, this.Title, this.Fees);
        }
    }
}
