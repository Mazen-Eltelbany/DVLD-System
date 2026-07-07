using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace InternationalLicense_DataAccess
{
    public class clsInteLicenseData
    {
        public static bool FindByID(int ilid,ref int appid,ref int did,ref int ildlid,ref DateTime idate,ref DateTime expdate,ref bool isactive,ref int cuid)
        {
            bool isfound=false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM INTERNATIONALLICENSES WHERE INTERNATIONALLICENSEID=@ID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", ilid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    appid = (int)reader["ApplicationID"];
                    did = (int)reader["DriverID"];
                    ildlid = (int)reader["IssuedUsingLocalLicenseID"];
                    cuid = (int)reader["CreatedByUserID"];
                    idate = (DateTime)reader["IssueDate"];
                    expdate = (DateTime)reader["ExpirationDate"];
                    isactive = (bool)reader["IsActive"];
                    isfound = true;

                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByLDLID(ref int ilid, ref int appid,ref int did, int ildlid,ref DateTime idate,ref DateTime expdate,ref bool isactive,ref int cuid)
        {
            bool isfound=false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM InternationalLicenses WHERE IssuedUsingLocalLicenseID =@LDLID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLID",ildlid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ilid = Convert.ToInt32(reader["InternationalLicenseID"]);
                    did = Convert.ToInt32(reader["DriverID"]);
                    appid = Convert.ToInt32(reader["ApplicationID"]);
                    idate = Convert.ToDateTime(reader["IssueDate"]);
                    expdate = Convert.ToDateTime(reader["ExpirationDate"]);
                    cuid = reader["CreatedByUserID"] != DBNull.Value ? Convert.ToInt32(reader["CreatedByUserID"]) : 0;
                    isactive = reader["IsActive"] != DBNull.Value ? Convert.ToBoolean(reader["IsActive"]) : false;
                    isfound = true;
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isfound;
        }
        public static int AddInternationalLicense(int appid,int did,int ildlid,DateTime idate,DateTime expdate,bool isactive,int cuid)
        {
            int ilid = -1;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @" 
                               Update InternationalLicenses 
                               set IsActive=0
                               where DriverID=@DID;     Insert INTO INTERNATIONALLICENSES VALUES(@APPID,@DID,@ILDLID,@IDATE,@EXPDATE,@ISACTIVE,@CUID); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID",appid);
            cmd.Parameters.AddWithValue("@DID",did);
            cmd.Parameters.AddWithValue("@ILDLID",ildlid);
            cmd.Parameters.AddWithValue("@IDATE",idate);
            cmd.Parameters.AddWithValue("@EXPDATE",expdate);
            cmd.Parameters.AddWithValue("@ISACTIVE",isactive);
            cmd.Parameters.AddWithValue("@CUID",cuid);
            try
            {
                connection.Open();
                object res=cmd.ExecuteScalar();
                if (res!=null&&int.TryParse(res.ToString(),out int insertedid))
                {
                    ilid = insertedid;
                }
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return ilid;

        }
        public static bool UpdateInternationalLicense(int ilid,int appid, int did, int ildlid, DateTime idate, DateTime expdate, bool isactive, int cuid)
        {
            int rowsaffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Update INTERNATIONALLICENSES SET ApplicationID=@APPID,DriverID=@DID,IssueUsingLocalDrivingLicenseID=@ILDLID,IssueDate=@IDATE,ExpirationDate=@EXPDATE,IsActive=@ISACTIVE,CreatedByUserID=@CUID 
                            WHERE InternationalLicenseID=@ILID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            cmd.Parameters.AddWithValue("@DID", did);
            cmd.Parameters.AddWithValue("@ILDLID", ildlid);
            cmd.Parameters.AddWithValue("@IDATE", idate);
            cmd.Parameters.AddWithValue("@EXPDATE", expdate);
            cmd.Parameters.AddWithValue("@ISACTIVE", isactive);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            cmd.Parameters.AddWithValue("@ILID",ilid);
            try
            {
                connection.Open();
                rowsaffected=cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsaffected > 0;
        }
        public static bool DeleteInternationalLicense(int ilid)
        {
            int rowsaffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM INTERNATIONALLICENSES WHERE InternationalLicenseID=@ILID;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ILID",ilid);
            try
            {
                connection.Open();
                rowsaffected=cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsaffected > 0;
        }
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM InternationalLicenses;";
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
        public static DataTable GetInternationalLicensesForDriverByDriverID(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM InternationalLicenses where DriverID=@DRIVERID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@DRIVERID", DriverID);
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
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {

            int InternationalLicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"  
                            SELECT Top 1 InternationalLicenseID
                            FROM InternationalLicenses 
                            where DriverID=@DriverID and GetDate() between IssueDate and ExpirationDate 
                            order by ExpirationDate Desc;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InternationalLicenseID = insertedID;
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


            return InternationalLicenseID;
        }
    }
}
