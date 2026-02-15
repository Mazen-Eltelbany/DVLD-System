using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Applications_DataAccessLayer
{
    public class clsApplicationData
    {
        public static bool Find(int appid,ref int personid,ref DateTime appdate,ref int apptypeid,ref int status,ref DateTime laststatusdate,ref double paidfees ,ref int userid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM APPLICATIONS WHERE ApplicationID=@APPID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;

                    personid = reader["ApplicantPersonID"] != DBNull.Value ? Convert.ToInt32(reader["ApplicantPersonID"]) : -1;
                    appdate = reader["ApplicationDate"] != DBNull.Value ? Convert.ToDateTime(reader["ApplicationDate"]) : DateTime.Now;
                    apptypeid = reader["ApplicationTypeID"] != DBNull.Value ? Convert.ToInt32(reader["ApplicationTypeID"]) : -1;
                    status = reader["ApplicationStatus"] != DBNull.Value ? Convert.ToInt32(reader["ApplicationStatus"]) : 0;
                    laststatusdate = reader["LastStatusDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastStatusDate"]) : DateTime.Now;
                    paidfees = reader["PaidFees"] != DBNull.Value ? Convert.ToDouble(reader["PaidFees"]) : 0.0;
                    userid = reader["CreatedByUserID"] != DBNull.Value ? Convert.ToInt32(reader["CreatedByUserID"]) : -1;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in clsAppDataAccess.Find: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return isfound;
        }
        public static DataTable GetAllApps()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM Applications";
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
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return dt;
        }
        public static int Add(int personid,DateTime appdate,int apptypeid,int status,DateTime laststatusdate,double paidfees,int userid)
        {
            int appid = -1;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO APPLICATIONS VALUES(@PERSONID,@APPDATE,@APPTYPEID,@STATUS,@LASTSTATUSDATE,@PAIDFEES,@CUID);SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@APPDATE", appdate);
            cmd.Parameters.AddWithValue("@APPTYPEID", apptypeid);
            cmd.Parameters.AddWithValue("@STATUS",status);
            cmd.Parameters.AddWithValue("@LASTSTATUSDATE",laststatusdate);
            cmd.Parameters.AddWithValue("@PAIDFEES",paidfees);
            cmd.Parameters.AddWithValue("@CUID", userid);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if(res!=null&&int.TryParse(res.ToString(),out int insertedid))
                {
                    appid = insertedid;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message ); }
            finally { connection.Close(); }
            return appid;
        }
        public static bool Update(int appid,int personid, DateTime appdate, int apptypeid, int status, DateTime laststatusdate, double paidfees,int userid)
        {
            int rowsAffected = 0;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"UPDATE APPLICATIONS SET 
                            ApplicantPersonID=@PID,ApplicationDate=@APPDATE,ApplicationTypeID=@APPTYPEID,ApplicationStatus=@APPSTATUS,LastStatusDate=@LSD,PaidFees=@PF,CreatedByUserID=@CUID WHERE APPLICATIONID=@APPID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            cmd.Parameters.AddWithValue("@PID", personid);
            cmd.Parameters.AddWithValue("@APPDATE", appdate);
            cmd.Parameters.AddWithValue("@APPTYPEID", apptypeid);
            cmd.Parameters.AddWithValue("@APPSTATUS", status);
            cmd.Parameters.AddWithValue("@LSD", laststatusdate);
            cmd.Parameters.AddWithValue("@PF", paidfees);
            cmd.Parameters.AddWithValue("@CUID", userid);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message ); 
            }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool Delete(int appid) 
        {
            int rowsAffected = 0;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE APPLICATIONS WHERE APPLICATIONID=@APPID";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            try
            {
                connection.Open();
                rowsAffected= cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message );
            }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool IsApplicationExists(int appid)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT FOUND=1 FROM APPLICATIONS WHERE APPLICATIONID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", appid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return false;
            }
            finally { connection.Close(); }
            return false;
        
        }
        public static bool DoesPersonHasActiveApplication(int personid,int apptypeid)
        {
            return GetActiveApplicationID(personid,apptypeid) != -1;
        }
        public static int GetActiveApplicationID(int personid, int apptypeid)
        {
            int activeappid = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT ACTIVEAPPID=APPLICATIONID FROM APPLICATIONS WHERE APPLICANTPERSONID=@PID AND APPLICATIONTYPEID=@APPTID AND APPLICATIONSTATUS=1 ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PID", personid);
            cmd.Parameters.AddWithValue("@APPTID", apptypeid);
            try
            {
                connection.Open();
                object obj = cmd.ExecuteScalar();
                if (obj != null && int.TryParse(obj.ToString(), out int activeid))
                {
                    activeappid = activeid;
                }
            }
            catch (Exception ex)
            {
                return activeappid;
            }
            finally { connection.Close(); }
            return activeappid;
        }
        public static int GetActiveApplicationIDForLicenseClass(int PersonID, int ApplicationTypeID, int LicenseClassID)
        {
            int ActiveApplicationID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT ActiveApplicationID=Applications.ApplicationID  
                            From
                            Applications INNER JOIN
                            LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                            WHERE ApplicantPersonID = @ApplicantPersonID 
                            and ApplicationTypeID=@ApplicationTypeID 
							and LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                            and ApplicationStatus=1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", PersonID);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();


                if (result != null && int.TryParse(result.ToString(), out int AppID))
                {
                    ActiveApplicationID = AppID;
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return ActiveApplicationID;
            }
            finally
            {
                connection.Close();
            }

            return ActiveApplicationID;
        }
        public static bool UpdateStatus(int ApplicationID, short NewStatus)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"Update  Applications  
                            set 
                                ApplicationStatus = @NewStatus, 
                                LastStatusDate = @LastStatusDate
                            where ApplicationID=@ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@NewStatus", NewStatus);
            command.Parameters.AddWithValue("LastStatusDate", DateTime.Now);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }
    }
}
