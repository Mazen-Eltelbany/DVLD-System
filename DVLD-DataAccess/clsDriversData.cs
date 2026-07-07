using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsDriversData
    {
        public static bool Find(int driverid, ref int personid, ref int CUID, ref DateTime CreatedDate)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT  * FROM DRIVERS WHERE DRIVERID=@DID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DID", driverid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    personid = (int)reader["PersonID"];
                    CUID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindbyPersonID(ref int driverid, int personid, ref int CUID, ref DateTime CreatedDate)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT  * FROM DRIVERS WHERE PersonID=@PID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PID", personid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    driverid = (int)reader["DriverID"];
                    CUID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static int AddDriver(int personid, int CUID, DateTime CreatedDate)
        {
            int driverid = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO DRIVERS VALUES(@PERSONID,@CUID,@CREATEDDATE);SELECT CAST(SCOPE_IDENTITY() AS INT)";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@CUID", CUID);
            cmd.Parameters.AddWithValue("@CREATEDDATE", CreatedDate);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    driverid = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return driverid;
        }
        public static bool UpdateDriver(int driverid, int personid, int CUID, DateTime CreatedDate)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Update Drivers set PersonID=@PERSONID,CreatedByUserID=@CUID,CreatedDate=@CREATEDDATE where DriverID=@DID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@CUID", CUID);
            cmd.Parameters.AddWithValue("@CREATEDDATE", CreatedDate);
            cmd.Parameters.AddWithValue("@DID", driverid);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }   
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool IsPersonExist(int personid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT FOUND=1 FROM Drivers WHERE PersonID=@PID ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PID", personid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isfound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return false;
        }
        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM DRIVERS_VIEW";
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
            finally { connection.Close(); }
            return dt;
        }
    }
}
