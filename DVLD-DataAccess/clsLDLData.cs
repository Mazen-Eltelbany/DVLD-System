using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LocalDrivingLicense_DataAccessLayer
{
    public class clsLDLData
    {
        public static bool Find(int ldlid,ref int appid,ref int lcid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID=@LDLID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLID", ldlid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound= true;
                    appid = (int)reader["ApplicationID"];
                    lcid = (int)reader["LicenseClassID"];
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
        public static bool FindByAppID(ref int ldlid,int appid,ref int lcid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications WHERE ApplicationID=@APPID";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound= true;
                    ldlid = (int)reader["LocalDrivingLicenseApplicationID"];
                    lcid = (int)reader["LicenseClassID"];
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
        public static DataTable GetAllLDL()
        {
            DataTable dt = new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT * FROM LocalDrivingLicenseApplications";
            SqlCommand cmd= new SqlCommand(query, connection);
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
        public static bool HasNewApplicationInSameClass(int personid,int classid)
        {
            int count=0;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT Found=COUNT(*) FROM LocalDrivingLicenseApplications LDL INNER JOIN Applications A ON A.ApplicationID=LDL.ApplicationID WHERE A.ApplicantPersonID=@PERSONID AND LDL.LicenseClassID=@CLASSID AND (A.ApplicationStatus=1 or A.ApplicationStatus=3); ";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@CLASSID", classid);
            try
            {
                connection.Open();
                 count = (int)cmd.ExecuteScalar();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return count>0;
        }
        public static int Add(int AppID,int LCID)
        {
            int LDLID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "INSERT INTO LocalDrivingLicenseApplications VALUES(@APPID,@LCID);SELECT SCOPE_IDENTITY(); ";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", AppID);
            cmd.Parameters.AddWithValue("@LCID", LCID);
            try
            {
                connection.Open();
                object res=cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    LDLID = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex) ; }
            finally { connection.Close(); }
            return LDLID;
        }
        public static bool Update(int LDLID, int AppID, int LCID) 
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Update LocalDrivingLicenseApplications SET ApplicationID=@APPID,LicenseClassID=@LCID WHERE LocalDrivingLicenseApplicationID =@LDLID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", AppID);
            cmd.Parameters.AddWithValue("@LCID", LCID);
            cmd.Parameters.AddWithValue("@LDLID",LDLID);
            try
            {
                connection.Open() ;
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); } finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool Delete(int LDLID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID =@LDLID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLID", LDLID);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            bool Result = false;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @" SELECT top 1 TestResult
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && bool.TryParse(result.ToString(), out bool returnedResult))
                {
                    Result = returnedResult;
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

            return Result;

        }

        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            bool IsFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsFound = true;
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

            return IsFound;

        }

        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {


            byte TotalTrialsPerTest = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @" SELECT TotalTrialsPerTest = count(TestID)
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                 Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                            AND(TestAppointments.TestTypeID = @TestTypeID)
                       ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(), out byte Trials))
                {
                    TotalTrialsPerTest = Trials;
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

            return TotalTrialsPerTest;

        }

        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)

        {

            bool Result = false;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @" SELECT top 1 Found=1
                            FROM LocalDrivingLicenseApplications INNER JOIN
                                 TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                            WHERE
                            (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)  
                            AND(TestAppointments.TestTypeID = @TestTypeID) and isLocked=0
                            ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();


                if (result != null)
                {
                    Result = true;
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

            return Result;

        }
    }
}
