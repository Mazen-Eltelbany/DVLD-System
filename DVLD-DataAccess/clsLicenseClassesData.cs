using DVLD_DataAccessLayer;
using LocalDrivingLicense_DataAccessLayer;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LicenseClasses_AccessLayer
{
    public class clsLicenseClassesData
    {
        public static bool Find(int classid, ref string classname, ref string classdesc,ref int minage,ref int dvl,ref double classFees)  
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LICENSECLASSES WHERE LICENSECLASSID=@CLASSID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@CLASSID", classid);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    classname = reader["ClassName"] != DBNull.Value ? reader["ClassName"].ToString() : "";
                    classdesc = reader["ClassDescription"] != DBNull.Value ? reader["ClassDescription"].ToString() : "";
                    minage = reader["MinimumAllowedAge"] != DBNull.Value ? Convert.ToInt32(reader["MinimumAllowedAge"]) : 0;
                    dvl = reader["DefaultValidityLength"] != DBNull.Value ? Convert.ToInt32(reader["DefaultValidityLength"]) : 0;
                    classFees = reader["ClassFees"] != DBNull.Value ? Convert.ToDouble(reader["ClassFees"]) : 0.0;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return isfound;
        }
        public static bool FindByClassName(ref int classid,  string classname, ref string classdesc,ref int minage,ref int dvl,ref double classFees)  
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LICENSECLASSES WHERE CLASSName=@CLASSNAME";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@CLASSName", classname);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    classid =Convert.ToInt32(reader["ClassName"]);
                    classdesc = reader["ClassDescription"] != DBNull.Value ? reader["ClassDescription"].ToString() : "";
                    minage = reader["MinimumAllowedAge"] != DBNull.Value ? Convert.ToInt32(reader["MinimumAllowedAge"]) : 0;
                    dvl = reader["DefaultValidityLength"] != DBNull.Value ? Convert.ToInt32(reader["DefaultValidityLength"]) : 0;
                    classFees = reader["ClassFees"] != DBNull.Value ? Convert.ToDouble(reader["ClassFees"]) : 0.0;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally
            {
                connection.Close();
            }

            return isfound;
        }
        public static DataTable GetAllClasses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM LicenseClasses";
            SqlCommand cmd =new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader=cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close ();
            }
            catch (Exception ex) 
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return dt;
        }
    }
}
