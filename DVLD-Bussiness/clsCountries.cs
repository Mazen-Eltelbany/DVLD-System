using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;
namespace DVLD_Bussiness
{
    public class clsCountries
    {
        public int id;
        public string name;
        public clsCountries()
        {
            this.id = -1;
            this.name = "";
        }
        public static DataTable GetAllCountries()
        {
            return clsCountriesData.GetAllCountries();
        }
        public static string GetCountryNamebyId(int id)
        {
            return clsCountriesData.GetCountryNamebyId(id);
        }
    }
}
