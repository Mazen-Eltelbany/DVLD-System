using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TestsType_DataAccessLayer
{
    public class clsTestsTypeData
    {
        public static bool Find(int id,ref string title,ref string description,ref double fees)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM TESTTYPES WHERE TESTTYPEID=@ID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) 
                {
                    title = reader["TestTypeTitle"].ToString();
                    description = reader["TestTypeDescription"].ToString() ;
                    fees = Convert.ToDouble(reader["TestTypeFees"]);
                    isfound = true;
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
        public static DataTable GetAllTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM TESTTYPES";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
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
        public static bool Update(int id,string title,string desc, double fees)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "UPDATE TESTTYPES SET TESTTYPETITLE=@TITLE,TESTTYPEDESCRIPTION=@DESC,TESTTYPEFEES=@FEES WHERE TESTTYPEID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TITLE", title);
            cmd.Parameters.AddWithValue("@DESC", desc);
            cmd.Parameters.AddWithValue("@FEES", fees);
            cmd.Parameters.AddWithValue("@ID", id);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
    }
}
