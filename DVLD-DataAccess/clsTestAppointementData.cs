using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace TestAppointement_DataAccess
{
    public class clsTestAppointementData
    {
        public static bool Find(int tapID, ref int ttID, ref int LDLAppID, ref DateTime appointmentdate, ref double paidfees, ref int cuid, ref bool islocked,ref int RetakeTestApplicationID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM TESTAPPOINTMENTS WHERE TESTAPPOINTMENTID=@TAPID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAPID", tapID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    ttID = (int)reader["TestTypeID"];
                    LDLAppID = (int)reader["LocalDrivingLicenseApplicationID"];
                    appointmentdate = (DateTime)reader["AppointmentDate"];
                    paidfees = Convert.ToDouble(reader["PaidFees"]);
                    cuid = (int)reader["CreatedByUserID"];
                    islocked = Convert.ToBoolean(reader["IsLocked"]);
                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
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
        public static bool FindByLDLIDAndTestTypeID(ref int tapID, int ttID, int LDLAppID, ref DateTime appointmentdate, ref double paidfees, ref int cuid, ref bool islocked, ref int RetakeTestApplicationID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM TestAppointments WHERE TestTypeID=@TTID AND LocalDrivingLicenseApplicationID=@LDLID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLID", LDLAppID);
            cmd.Parameters.AddWithValue("@TTID", ttID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    tapID = (int)reader["TestAppointmentID"];
                    appointmentdate = (DateTime)reader["AppointmentDate"];
                    paidfees = Convert.ToDouble(reader["PaidFees"]);
                    cuid = (int)reader["CreatedByUserID"];
                    islocked = Convert.ToBoolean(reader["IsLocked"]);
                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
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
        public static bool FindLastTestAppointment(ref int tapID, int ttID, int LDLAppID, ref DateTime appointmentdate, ref double paidfees, ref int cuid, ref bool islocked , ref int RetakeTestApplicationID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT       top 1 *
                FROM            TestAppointments
                WHERE        (TestTypeID = @TTID) 
                AND (LocalDrivingLicenseApplicationID = @LDLID) 
                order by TestAppointmentID Desc"; SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLID", LDLAppID);
            cmd.Parameters.AddWithValue("@TTID", ttID);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    tapID = (int)reader["TestAppointmentID"];
                    appointmentdate = (DateTime)reader["AppointmentDate"];
                    paidfees = Convert.ToDouble(reader["PaidFees"]);
                    cuid = (int)reader["CreatedByUserID"];
                    islocked = Convert.ToBoolean(reader["IsLocked"]);
                    if (reader["RetakeTestApplicationID"] == DBNull.Value)
                        RetakeTestApplicationID = -1;
                    else
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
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
        public static bool FindAppointementView(int tapid, ref int ldlid, ref string tttitle, ref string classname, ref DateTime appointmentdate, ref double paidfees, ref string fullname, ref bool islocked)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM TestAppointments_View WHERE TESTAPPOINTMENTID=@TAPID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAPID", tapid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    tttitle = reader["TestTypeTitle"].ToString();
                    ldlid = (int)reader["LocalDrivingLicenseApplicationID"];
                    appointmentdate = (DateTime)reader["AppointmentDate"];
                    paidfees = Convert.ToDouble(reader["PaidFees"]);
                    fullname = reader["FullName"].ToString();
                    islocked = Convert.ToBoolean(reader["IsLocked"]);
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
        public static DataTable GetAllTestAppointmentViewsByLDL(int LDLAPPID,string ttt)
        {
            DataTable dt = new DataTable();
            SqlConnection connection= new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT tav.TestAppointmentID,tav.AppointmentDate,tav.PaidFees,tav.IsLocked FROM TestAppointments_View tav where LocalDrivingLicenseApplicationID=@LDLAPPID and TestTypeTitle like @TTT;";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LDLAPPID",LDLAPPID);
            cmd.Parameters.AddWithValue("@TTT","%"+ttt+"%");
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex) 
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally
            {
                connection.Close ();
            }
            return dt;
        }
        public static DataTable GetApplicationTestAppointmentsPerTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT TestAppointmentID, AppointmentDate,PaidFees, IsLocked
                        FROM TestAppointments
                        WHERE  
                        (TestTypeID = @TestTypeID) 
                        AND (LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID)
                        order by TestAppointmentID desc;";


            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }
        public static int AddAppointment(int ttID,int LDLID,DateTime AppointmentDate,double paidfees,int cuid,bool islocked,int RTAPPID)
        {
            int tapid = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO TESTAPPOINTMENTS VALUES(@TTID,@LDLID,@APPOIDATE,@PAIDFEES,@CUID,@ISLOCKED,@RTAPPID);SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TTID",ttID);
            cmd.Parameters.AddWithValue("@LDLID",LDLID);
            cmd.Parameters.AddWithValue("@APPOIDATE",AppointmentDate);
            cmd.Parameters.AddWithValue("@PAIDFEES",paidfees);
            cmd.Parameters.AddWithValue("@CUID",cuid);
            cmd.Parameters.AddWithValue("@ISLOCKED",islocked);

            if (RTAPPID == -1)

                cmd.Parameters.AddWithValue("@RTAPPID", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@RTAPPID", RTAPPID);
            try
            {
                connection.Open();
                object reader = cmd.ExecuteScalar();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedid))
                {
                    tapid = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return tapid;
        }
        public static bool UpdateAppointment(int TAPID,DateTime newappointmentdate,bool IsLocked)
        {
            int rowsaffected = 0;
            SqlConnection connection =new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Update TESTAPPOINTMENTS SET APPOINTMENTDATE=@NADATE,IsLocked=@islocked WHERE TESTAPPOINTMENTID=@TAPID";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAPID", TAPID);
            cmd.Parameters.AddWithValue("@NADATE", newappointmentdate);
            cmd.Parameters.AddWithValue("@islocked", IsLocked?1:0);
            try
            {
                connection.Open ();
                rowsaffected = cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsaffected > 0;
        }
        public static bool DeleteAppointment(int TAPID)
        {
            int rowsaffected = 0;
            SqlConnection connection =new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM TESTAPPOINTMENTS WHERE TESTAPPOINTMENTID=@TAPID";
            SqlCommand cmd= new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAPID", TAPID);
            try
            {
                connection.Open ();
                rowsaffected = cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return rowsaffected > 0;
        }
        public static int GetTestID(int TestAppointmentID)
        {
            int testid = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT TESTID FROM TESTS WHERE TESTAPPOINTMENTID=@TAID; ";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@TAID", TestAppointmentID);
            try
            {
                connection.Open();
                object res= cmd.ExecuteScalar();

                if (res != null && int.TryParse(res.ToString(), out int insertedID))
                {
                    testid = insertedID;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return testid;
        }
        public static DataTable GetAllTestAppointments()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"select * from TestAppointments_View
                                  order by AppointmentDate Desc";


            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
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

            return dt;

        }
    }
}
