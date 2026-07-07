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
    public class clsPeopleData
    {
        public static bool GetPersonByID(int id, ref string nationalno, ref string fn, ref string sn, ref string tn, ref string fourthname, ref int gender, ref string email, ref string phone, ref DateTime dob, ref int countryid, ref string address, ref string imgpath)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM PEOPLE WHERE PERSONID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    nationalno = reader["NationalNo"].ToString();
                    fn = reader["FirstName"].ToString();
                    sn = reader["SecondName"].ToString();
                    tn = reader["ThirdName"].ToString();
                    fourthname = reader["LastName"].ToString();
                    address = reader["Address"].ToString();
                    gender = Convert.ToInt32(reader["Gendor"]);
                    email = reader["Email"].ToString();
                    phone = reader["Phone"].ToString();
                    dob = Convert.ToDateTime(reader["DateOfBirth"]);
                    countryid = Convert.ToInt32(reader["NationalityCountryID"]);
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        imgpath = reader["ImagePath"].ToString();
                    }
                    else
                    {
                        imgpath = "";
                    }
                    isfound = true;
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
            return isfound;
        }
        public static bool GetPersonByNNO(ref int id, string nationalno, ref string fn, ref string sn, ref string tn, ref string fourthname, ref int gender, ref string email, ref string phone, ref DateTime dob, ref int countryid, ref string address, ref string imgpath)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"SELECT * FROM PEOPLE WHERE NationalNo=@NNO";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@NNO", nationalno);
            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    id = (int)reader["PersonID"];
                    fn = reader["FirstName"].ToString();
                    sn = reader["SecondName"].ToString();
                    tn = reader["ThirdName"].ToString();
                    fourthname = reader["LastName"].ToString();
                    address = reader["Address"].ToString();
                    gender = Convert.ToInt32(reader["Gendor"]);
                    email = reader["Email"].ToString();
                    phone = reader["Phone"].ToString();
                    dob = Convert.ToDateTime(reader["DateOfBirth"]);
                    countryid = Convert.ToInt32(reader["NationalityCountryID"]);
                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        imgpath = reader["ImagePath"].ToString();
                    }
                    else
                    {
                        imgpath = "";
                    }
                    isfound = true;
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
            return isfound;
        }
        public static DataTable GetAllPersonsWithCountryName()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT PersonID,NationalNo,FirstName,p.SecondName,ThirdName,LastName,P.DateOfBirth,P.Gendor,P.Phone,P.Email,Nationality=C.CountryName FROM People P INNER JOIN Countries C ON C.CountryID=P.NationalityCountryID;";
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
        public static int AddNewPerson(string nationalno, string Fn, string Sn,
            string Tn, string Ln, DateTime DOB
            , int gender, string Address, string Phone, string email, int Countryid, string ImagePath)
        {
            int PersonId = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"INSERT INTO PEOPLE (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
                            VALUES(@NATIONALNO,@FN,@SN,@TN,@LN,@DOB,@GENDER,@ADDRESS,
                            @PHONE,@EMAIL,@COUNTRYID,@IMAGEPATH); SELECT CAST(SCOPE_IDENTITY() AS INT)";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@NATIONALNO", nationalno);
            cmd.Parameters.AddWithValue("@FN", Fn);
            cmd.Parameters.AddWithValue("@SN", Sn);
            cmd.Parameters.AddWithValue("@TN", Tn);
            cmd.Parameters.AddWithValue("@LN", Ln);
            cmd.Parameters.AddWithValue("@DOB", DOB);
            cmd.Parameters.AddWithValue("@GENDER", gender);
            cmd.Parameters.AddWithValue("@ADDRESS", Address);
            cmd.Parameters.AddWithValue("@PHONE", Phone);
            cmd.Parameters.AddWithValue("@EMAIL", email);
            cmd.Parameters.AddWithValue("@COUNTRYID", Countryid);
            if (ImagePath != null)
            {
                cmd.Parameters.AddWithValue("@IMAGEPATH", ImagePath);
            }
            else
            {
                cmd.Parameters.AddWithValue("@IMAGEPATH", DBNull.Value);
            }
            try
            {
                connection.Open();
                object reader = cmd.ExecuteScalar();
                connection.Close();
                if (reader != null && int.TryParse(reader.ToString(), out int insertedid))
                {
                    PersonId = insertedid;
                }
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally { connection.Close(); }
            return PersonId;
        }
        public static bool UpdatePerson(int id, string nationalno, string Fn, string Sn,
            string Tn, string Ln, DateTime DOB
            , int gender, string Address, string Phone, string email, int Countryid, string ImagePath)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"Update People set 
                            NATIONALNO=@NNO,
                            FirstName=@FN,
                            SECONDNAME=@SN,
                            THIRDNAME=@TN,
                            LASTNAME=@LN,
                            DATEOFBIRTH=@DOB,
                            GENDOR=@GENDER,
                            ADDRESS=@ADDRESS,
                            PHONE=@PHONE,
                            EMAIL=@EMAIL,
                            NationalityCountryID=@COUNTRYID,
                            IMAGEPATH=@IMAGEPATH 
                            WHERE PERSONID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@NNO", nationalno);
            cmd.Parameters.AddWithValue("@FN", Fn);
            cmd.Parameters.AddWithValue("@SN", Sn);
            cmd.Parameters.AddWithValue("@TN", Tn);
            cmd.Parameters.AddWithValue("@LN", Ln);
            cmd.Parameters.AddWithValue("@DOB", DOB);
            cmd.Parameters.AddWithValue("@GENDER", gender);
            cmd.Parameters.AddWithValue("@ADDRESS", Address);
            cmd.Parameters.AddWithValue("@PHONE", Phone);
            cmd.Parameters.AddWithValue("@EMAIL", email);
            cmd.Parameters.AddWithValue("@COUNTRYID", Countryid);
            if (ImagePath != null)
            {
                cmd.Parameters.AddWithValue("@IMAGEPATH", ImagePath);
            }
            else
            {
                cmd.Parameters.AddWithValue("@IMAGEPATH", DBNull.Value);
            }
            try
            {
                connection.Open();
                RowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsDataAccessHelper.EnterToEventLog(ex);
            }
            finally
            {
                connection.Close();
            }
            return RowsAffected > 0;
        }
        public static bool DeletePerson(int PersonId)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = @"DELETE FROM PEOPLE WHERE PERSONID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", PersonId);
            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally { connection.Close(); }
            return rowsAffected > 0;
        }
        public static bool IsPersonExist(int id)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT FOUND=1 FROM PEOPLE WHERE PERSONID=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@ID", id);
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
        public static bool IsPersonExistWithNNO(string NNO, int ExcludedID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessHelper.connectionstring);
            string query = "SELECT FOUND=1 FROM PEOPLE WHERE Nationalno=@NNO and PersonID!=@ID";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@NNO", NNO);
            cmd.Parameters.AddWithValue("@ID", ExcludedID);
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
    }
}
