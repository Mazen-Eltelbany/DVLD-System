using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetainedLicense_DataAccess
{
    public class clsDetainedLicenseData
    {
        public static bool Find(int detid, ref int lid, ref DateTime detaindate, ref double finefees, ref int cuid, ref bool isreleased, ref DateTime releasedate, ref int rcuid, ref int rappid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM DETAINEDLICENSES WHERE DETAINID=@DETID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("DETID", detid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) 
                {
                    lid = Convert.ToInt32(reader["LicenseID"]);
                    detaindate = Convert.ToDateTime(reader["DetainDate"]);
                    finefees = Convert.ToDouble(reader["FineFees"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                    isreleased = Convert.ToBoolean(reader["IsReleased"]);
                    releasedate = reader["ReleaseDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["ReleaseDate"]);
                    rcuid = reader["ReleasedByUserID"] ==DBNull.Value ? 0 : (int)reader["ReleasedByUserID"];
                    rappid = reader["ReleaseApplicationID"] == DBNull.Value  ? 0 : (int)reader["ReleaseApplicationID"];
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
        public static bool FindByLicenseID(ref int detid,int lid, ref DateTime detaindate, ref double finefees, ref int cuid, ref bool isreleased, ref DateTime releasedate, ref int rcuid, ref int rappid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM DETAINEDLICENSES WHERE LicenseID=@LID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("LID", lid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) 
                {
                    detid = Convert.ToInt32(reader["DetainID"]);
                    detaindate = Convert.ToDateTime(reader["DetainDate"]);
                    finefees = Convert.ToDouble(reader["FineFees"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                    isreleased = Convert.ToBoolean(reader["IsReleased"]);
                    releasedate = reader["ReleaseDate"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(reader["ReleaseDate"]);
                    rcuid = reader["ReleasedByUserID"] == DBNull.Value ? 0 : (int)reader["ReleasedByUserID"];
                    rappid = reader["ReleaseApplicationID"] == DBNull.Value ? 0 : (int)reader["ReleaseApplicationID"];
                    isfound = true;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static int AddDetainedLicense(int lid, DateTime detaindate,double finefees,int cuid,bool isreleased)
        {
            int detainid=-1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO DETAINEDLICENSES VALUES(@LID,@DETAINDATE,@FINEFEES,@CUID,@ISRELEASED,NULL,NULL,NULL); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand cmd = new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@LID",lid);
            cmd.Parameters.AddWithValue("@DETAINDATE",detaindate);
            cmd.Parameters.AddWithValue("@FINEFEES",finefees);
            cmd.Parameters.AddWithValue("@CUID",cuid);
            cmd.Parameters.AddWithValue("@ISRELEASED",isreleased);
            try
            {
                connection.Open();
                object reader=cmd.ExecuteScalar();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedid))
                {
                    detainid = insertedid;
                }
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return detainid;
        }
        public static bool UpdateDetainedLicense(int DetID,bool isreleased,DateTime releasedate, int rcuid, int rappid)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"UPDATE DETAINEDLICENSES SET ISRELEASED=@ISRELEASED,RELEASEDATE=@RELEASEDATE,RELEASEDBYUSERID=@RCUID,RELEASEAPPLICATIONID=@RAPPID WHERE DETAINID=@DETID;";
            SqlCommand cmd = new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@DETID",DetID);
            cmd.Parameters.AddWithValue("@ISRELEASED",isreleased);
            cmd.Parameters.AddWithValue("@RELEASEDATE",releasedate);
            cmd.Parameters.AddWithValue("@RCUID",rcuid);
            cmd.Parameters.AddWithValue("@RAPPID",rappid);
            try
            {
                connection.Open();
                rowsAffected=cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsAffected>0;
        }
        public static bool DeleteDetainedLicense(int DetID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM DETAINLICENSES WHERE DETAINID=@DETID;";
            SqlCommand cmd = new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@DETID",DetID);
            try
            {
                connection.Open();
                rowsAffected=cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsAffected>0;
        }
        public static bool IsLicenseDetained(int LicenseID)
        {
            bool isdetain=false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT Found=1 FROM DetainedLicenses where LicenseID=@LID And ISRELEASED=0";
            SqlCommand cmd = new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@LID",LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    isdetain = true;
                }
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isdetain;
        }
        public static bool ReleaseDetainedLicense(int DetainID,int ReleasedByUserID,int ReleaseApplicationID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"UPDATE dbo.DetainedLicenses
                              SET IsReleased = 1, 
                              ReleaseDate = @ReleaseDate, 
                              ReleasedByUserID=@ReleasedByUserID,
                              ReleaseApplicationID = @ReleaseApplicationID   
                              WHERE DetainID=@DetainID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DetainID", DetainID);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
        public static DataTable GetAllDetainedLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT DL.DetainID,DL.LicenseID,DL.DetainDate,DL.IsReleased,DL.FineFees,DL.ReleaseDate,P.NationalNo,FullName=p.FirstName+' '+p.SecondName+' '+p.ThirdName+' '+p.LastName,dl.ReleaseApplicationID FROM DetainedLicenses DL JOIN Licenses L ON DL.LicenseID=L.LicenseID JOIN Drivers D ON D.DriverID=L.DriverID JOIN People P ON P.PersonID=D.PersonID";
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
