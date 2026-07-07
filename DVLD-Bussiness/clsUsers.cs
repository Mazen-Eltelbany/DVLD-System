    using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Bussiness
{
    public class clsUsers
    {

        public enum enMode { Add = 0, Update = 1 };
        enMode mode = enMode.Add;
        public int UserID;
        public int PersonID;
        public clsPeople person;
        public string UserName;
        public string Password;
        public bool isActive;
        public clsUsers()
        {
            UserID = -1;
            PersonID = -1;
            UserName = "";
            Password = "";
            isActive = false;
            mode = enMode.Add;
        }
        private clsUsers(int userid, int personid, string username, string pass, bool isactive)
        {
            this.UserID = userid;
            this.PersonID = personid;
            this.person=clsPeople.Find(personid);
            this.UserName = username;
            this.Password = pass;
            this.isActive = isactive;
            mode = enMode.Update;
        }
        public static clsUsers FindbyID(int id)
        {
            int personid = 0;
            string username = "", password = "";
            bool isActive = false;
            if (clsUsersData.FindbyID(id, ref personid, ref username, ref password, ref isActive))
            {
                return new clsUsers(id, personid, username, password, isActive);
            }
            else
            {
                return null;
            }
        }
        public static clsUsers FindbyUserNameAndPassword(string username, string pass)
        {
            int userid = 0, personid = 0;
            bool isActive = false;
            if (clsUsersData.FindbyUserNameAndPassword(ref userid, ref personid, username, pass, ref isActive))
            {
                return new clsUsers(userid, personid, username, pass, isActive);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewUser()
        {
            this.UserID = clsUsersData.AddNewUser(this.PersonID, this.UserName, this.Password, this.isActive);
            return this.UserID != -1;
        }
        private bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.isActive);
        }
        public static bool DeleteUser(int id)
        {
            return clsUsersData.DeleteUser(id);
        }
        public bool Save()
        {
            switch (mode)
            {
                case enMode.Add:
                    if (_AddNewUser())
                    {
                        mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }
        public static DataTable GetAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }
        public static bool IsUserExist(int id)
        {
            return clsUsersData.IsUserExist(id);
        }
        public static bool IsUserExistwithPersonID(int personid)
        {
            return clsUsersData.IsUserExistwithPersonID(personid);
        }
    }
}
