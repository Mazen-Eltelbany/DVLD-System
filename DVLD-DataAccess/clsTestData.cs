using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_DataAccessLayer
{
    public class clsTestData
    {
        public static bool Find(int testid, ref int appointmentid, ref bool testresult, ref string Notes, ref int cuid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM TESTS WHERE TESTID=@TID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TID", testid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    appointmentid = Convert.ToInt32(reader["TestAppointmentID"]);
                    testresult = Convert.ToBoolean(reader["TestResult"]);
                    Notes = reader["Notes"].ToString();
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByAppointmentID(ref int testid,  int appointmentid, ref bool testresult, ref string Notes, ref int cuid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM TESTS WHERE TestAppointmentID=@TAID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAID", appointmentid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    testid = Convert.ToInt32(reader["TestID"]);
                    testresult = Convert.ToBoolean(reader["TestResult"]);
                    Notes = reader["Notes"].ToString();
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static int AddTest(int appointmentid, bool testresult, string notes, int cuid) 
        {
            int testid = -1;
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO TESTS VALUES(@APPOINTMENTID,@TESTRESULT,@NOTES,@CUID);
                            UPDATE TESTAPPOINTMENTS SET ISLOCKED=1 WHERE TESTAPPOINTMENTID=@TAID; 
                            SELECT CAST(SCOPE_IDENTITY() AS INT) ;";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPOINTMENTID", appointmentid);
            cmd.Parameters.AddWithValue("@TESTRESULT", testresult);
            cmd.Parameters.AddWithValue("@NOTES", notes);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            cmd.Parameters.AddWithValue("@TAID", appointmentid);
            try
            {
                connection.Open();
                object res=cmd.ExecuteScalar();
                if(res!=null &&int.TryParse(res.ToString(),out int insertedid))
                {
                    testid = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return testid;
        }
        public static bool UpdateTest(int testid,int appointmentid,bool testresult,string notes,int cuid)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"UPDATE TESTS SET TESTAPPOINTMENTID=@TAID,TESTRESULT=@TR,NOTES=@NOTES,CREATEDBYUSERID=@CUID WHERE TESTID=@TID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TR", testresult);
            cmd.Parameters.AddWithValue("@NOTES", notes);
            cmd.Parameters.AddWithValue("@TAID", appointmentid);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            cmd.Parameters.AddWithValue("@TID", testid);
            try
            {
                connection.Open ();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex);}
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool DeleteTest(int testid)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM TESTS WHERE TESTID=@TID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TID", testid);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex);}
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            byte PassedTestCount = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT PassedTestCount = count(TestTypeID)
                         FROM Tests INNER JOIN
                         TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
						 where LocalDrivingLicenseApplicationID =@LocalDrivingLicenseApplicationID and TestResult=1";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(), out byte ptCount))
                {
                    PassedTestCount = ptCount;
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

            return PassedTestCount;



        }
        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass
                    (int PersonID, int LicenseClassID, int TestTypeID, ref int TestID,
                      ref int TestAppointmentID, ref bool TestResult,
                      ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT  top 1 Tests.TestID, 
                Tests.TestAppointmentID, Tests.TestResult, 
			    Tests.Notes, Tests.CreatedByUserID, Applications.ApplicantPersonID
                FROM            LocalDrivingLicenseApplications INNER JOIN
                                         Tests INNER JOIN
                                         TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID INNER JOIN
                                         Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                WHERE        (Applications.ApplicantPersonID = @PersonID) 
                        AND (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID)
                        AND ( TestAppointments.TestTypeID=@TestTypeID)
                ORDER BY Tests.TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    if (reader["Notes"] == DBNull.Value)

                        Notes = "";
                    else
                        Notes = (string)reader["Notes"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }
    }
}
