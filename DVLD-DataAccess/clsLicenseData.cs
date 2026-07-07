using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace License_DataAccess
{
    public class clsLicenseData
    {
        public static bool Find(int lid, ref int appid, ref int driverid, ref int licenseclassid, ref DateTime issuedate,ref DateTime expdate, ref string notes, ref double paidfees, ref bool isactive, ref int issuereason, ref int cuid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LICENSES WHERE LICENSEID=@LID";
            SqlCommand cmd= new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@LID", lid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    appid = Convert.ToInt32(reader["ApplicationID"]);
                    driverid = Convert.ToInt32(reader["DriverID"]);
                    licenseclassid = Convert.ToInt32(reader["LicenseClass"]);
                    issuedate = Convert.ToDateTime(reader["IssueDate"]);
                    expdate = Convert.ToDateTime(reader["ExpirationDate"]);
                    notes = reader["Notes"].ToString();
                    paidfees =Convert.ToDouble( reader["PaidFees"]);
                    isactive =Convert.ToBoolean( reader["IsActive"]);
                    issuereason = Convert.ToInt32(reader["IssueReason"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static bool FindByAPPID(ref int lid,  int appid, ref int driverid, ref int licenseclassid, ref DateTime issuedate,ref DateTime expdate, ref string notes, ref double paidfees, ref bool isactive, ref int issuereason, ref int cuid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM LICENSES WHERE ApplicationID=@APPID";
            SqlCommand cmd= new SqlCommand(query,connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    lid = Convert.ToInt32(reader["LicenseID"]);
                    driverid = Convert.ToInt32(reader["DriverID"]);
                    licenseclassid = Convert.ToInt32(reader["LicenseClass"]);
                    issuedate = Convert.ToDateTime(reader["IssueDate"]);
                    expdate = Convert.ToDateTime(reader["ExpirationDate"]);
                    notes = reader["Notes"].ToString();
                    paidfees =Convert.ToDouble( reader["PaidFees"]);
                    isactive =Convert.ToBoolean( reader["IsActive"]);
                    issuereason = Convert.ToInt32(reader["IssueReaseon"]);
                    cuid = Convert.ToInt32(reader["CreatedByUserID"]);
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return isfound;
        }
        public static int AddLicense(int appid, int driverid, int licenseclassid, DateTime issuedate, DateTime expdate, string notes, double paidfees, bool isactive, int issuereason, int cuid)
        {
            int lid = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO LICENSES VALUES(@APPID,@DID,@LCID,@IDATE,@EDATE,@NOTES,@PAIDFEES,@ISACTIVE,@ISSUEREASON,@CUID) ; SELECT CAST(SCOPE_IDENTITY() AS INT);";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            cmd.Parameters.AddWithValue("@DID", driverid);
            cmd.Parameters.AddWithValue("@LCID", licenseclassid);
            cmd.Parameters.AddWithValue("@IDATE", issuedate);
            cmd.Parameters.AddWithValue("@EDATE", expdate);
            cmd.Parameters.AddWithValue("@NOTES", notes);
            cmd.Parameters.AddWithValue("@PAIDFEES", paidfees);
            cmd.Parameters.AddWithValue("@ISACTIVE", isactive);
            cmd.Parameters.AddWithValue("@ISSUEREASON", issuereason);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int inesrtedid))
                {
                    lid = inesrtedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return lid;
        }
        public static bool UpdateLicense(int LID,int appid, int driverid, int licenseclassid, DateTime issuedate, DateTime expdate, string notes, double paidfees, bool isactive, int issuereason, int cuid)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"UPDATE LICENSES SET APPLICATIONID=@APPID,DRIVERID=@DID,LICENSECLASS=@LCID,ISSUEDATE=@IDATE,EXPIRATIONDATE=@EDATE,NOTES=@NOTES,PAIDFEES=@PAIDFEES,ISACTIVE=@ISACTIVE,ISSUEREASON=@ISSUEREASON,CREATEDBYUSERID=@CUID WHERE LICENSEID=@LID ;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@APPID", appid);
            cmd.Parameters.AddWithValue("@LID", LID);
            cmd.Parameters.AddWithValue("@DID", driverid);
            cmd.Parameters.AddWithValue("@LCID", licenseclassid);
            cmd.Parameters.AddWithValue("@IDATE", issuedate);
            cmd.Parameters.AddWithValue("@EDATE", expdate);
            cmd.Parameters.AddWithValue("@NOTES", notes);
            cmd.Parameters.AddWithValue("@PAIDFEES", paidfees);
            cmd.Parameters.AddWithValue("@ISACTIVE", isactive);
            cmd.Parameters.AddWithValue("@ISSUEREASON", issuereason);
            cmd.Parameters.AddWithValue("@CUID", cuid);
            try
            {
                connection.Open();
                rowsAffected= cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected>0;
        }
        public static bool DeleteLicense(int LID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM LICENESES SET WHERE LICENSEID=@LID ;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@LID", LID);
            try
            {
                connection.Open();
                rowsAffected= cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected>0;
        }
        public static DataTable GetLicenseWithClassName(int did)
        {
            DataTable dt=new DataTable();
            SqlConnection connection=new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT l.LicenseID,l.ApplicationID,lc.ClassName,l.IssueDate,l.ExpirationDate,l.IsActive FROM Licenses l inner join LicenseClasses lc on lc.LicenseClassID=l.LicenseClass where l.DriverID=@Did";
            SqlCommand cmd=new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@Did",did);
            try
            {
                connection.Open();
                SqlDataReader reader= cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch(Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return dt;
        }
        public static DataTable GetDriverLicenses(int DriverID)
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT     
                           Licenses.LicenseID,
                           ApplicationID,
		                   LicenseClasses.ClassName, Licenses.IssueDate, 
		                   Licenses.ExpirationDate, Licenses.IsActive
                           FROM Licenses INNER JOIN
                                LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                            where DriverID=@DriverID
                            Order By IsActive Desc, ExpirationDate Desc";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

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
        public static bool IsDriverHasActiveLicenseInThisClass(int did, int classid)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT FOUND=1 FROM Licenses WHERE DriverID=@did and isactive=1 and LicenseClass=@classid;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@did", did);
            cmd.Parameters.AddWithValue("@classid", classid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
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
        public static int GetActiveLicenseIDByPersonID(int personid,int classid)
        {
            int LicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"SELECT        Licenses.LicenseID
                            FROM Licenses INNER JOIN
                                                     Drivers ON Licenses.DriverID = Drivers.DriverID
                            WHERE  
                             
                             Licenses.LicenseClass = @LicenseClass 
                              AND Drivers.PersonID = @PersonID
                              And IsActive=1;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", personid);
            command.Parameters.AddWithValue("@LicenseClass",classid);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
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


            return LicenseID;
        }
        public static bool DeactivateLicense(int LicenseID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);

            string query = @"UPDATE Licenses
                           SET 
                              IsActive = 0
                             
                         WHERE LicenseID=@LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);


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
    }
}
