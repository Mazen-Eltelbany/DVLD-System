using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LDL_DataAccessLayer
{
    public class clsLDLviewData
    {
        public static bool Find(int id,ref string classname,ref string nationalno,ref string fullname,ref DateTime date,ref int testcount,ref string status)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications_View WHERE LocalDrivingLicenseApplicationID=@ID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
            try
            {
                connection.Open();
                SqlDataReader reader= cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    classname = reader["ClassName"].ToString();
                    nationalno = reader["NationalNo"].ToString() ;
                    fullname = reader["FullName"].ToString();
                    date = (DateTime)reader["ApplicationDate"];
                    testcount =Convert.ToInt32(reader["PassedTestCount"]);
                    status = reader["Status"].ToString();
                }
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
        public static DataTable GetAllLDLApplications()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications_View";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader= cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}
