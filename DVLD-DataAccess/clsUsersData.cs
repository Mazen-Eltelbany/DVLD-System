using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace DVLD_DataAccess
{
    public class clsUsersData
    {
        private static string ComputeHashing(string input)
        {
            using (SHA256 sha256 = SHA256.Create()) 
            {
                byte[]HashBytes=sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(HashBytes).Replace("-", "").ToLower();
            }
        }
        public static bool FindbyID(int id, ref int personid, ref string username, ref string password, ref bool isactive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Select * from Users where UserID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    personid = (int)reader["PersonID"];
                    username = (string)reader["UserName"];
                    password = (string)reader["Password"];
                    isactive = (bool)reader["IsActive"];
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isFound;
        }
        public static bool FindbyUserNameAndPassword(ref int id, ref int personid, string username, string password, ref bool isactive)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Select * from Users where UserName=@UN and Password=@pass";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UN", username);
            password = ComputeHashing(password);
            cmd.Parameters.AddWithValue("@Pass", password);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                    id = (int)reader["UserID"];
                    personid = (int)reader["PersonID"];
                    isactive = (bool)reader["IsActive"];
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isFound;
        }
        public static int AddNewUser(int personid, string username, string password, bool isActive)
        {
            int userid = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO USERS VALUES(@PERSONID,@USERNAME,@PASSWORD,@ISACTIVE); SELECT CAST(SCOPE_IDENTITY() AS INT)";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@USERNAME", username);
            password= ComputeHashing(password);
            cmd.Parameters.AddWithValue("@PASSWORD", password);
            cmd.Parameters.AddWithValue("@ISACTIVE", isActive);
            try
            {
                connection.Open();
                object res = cmd.ExecuteScalar();
                if (res != null && int.TryParse(res.ToString(), out int insertedid))
                {
                    userid = insertedid;
                }
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return userid;
        }
        public static bool UpdateUser(int userid, int personid, string username, string password, bool isActive)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"UPDATE USERS SET PERSONID=@PERSONID,USERNAME=@USERNAME,PASSWORD=@PASS,ISACTIVE=@ISA WHERE USERID=@UID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@PERSONID", personid);
            cmd.Parameters.AddWithValue("@USERNAME", username);
            password = ComputeHashing(password);
            cmd.Parameters.AddWithValue("@PASS", password);
            cmd.Parameters.AddWithValue("@ISA", isActive);
            cmd.Parameters.AddWithValue("@UID", userid);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected > 0;

        }
        public static bool DeleteUser(int userid)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM USERS WHERE USERID=@USERID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@USERID", userid);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool IsUserExist(int userid)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT FOUND=1 FROM Users WHERE UserID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", userid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isFound;
        }
        public static bool IsUserExistwithPersonID(int Personid)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT FOUND=1 FROM Users WHERE PersonID=@ID AND ISACTIVE=1";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", Personid);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return isFound;
        }
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT u.UserID,u.PersonID,FullName=p.FirstName+' '+p.SecondName+' '+p.ThirdName +' '+p.LastName,u.UserName,u.IsActive FROM Users u inner join People p on u.PersonID=p.PersonID ";
            SqlCommand cmd = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { clsDataAccessHelper.EnterToEventLog(ex); }
            finally { connection.Close(); }
            return dt;
        }
    }
}
