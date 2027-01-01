using BankDataAccessLayer;
using BankManagementSystem_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BankBusinessLayer
{
    public class clsUser : clsPerson
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public int Permissions { get; set; }
        public clsUser()
        {
            this.ID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.UserName = "";
            this.Password = "";
            this.Permissions = 0;
            Mode = enMode.AddNew;
        }
        private clsUser(string Username, int UserID,string FirstName, string LastName, string Email, string Phone,
            string password, int Permissions)
        {
            this.ID = UserID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.UserName = Username;
            this.Password = password;
            this.Permissions = Permissions;
            Mode = enMode.Update;
        }
        public static clsUser Find(string UserName)
        {
            string FirstName = "", LastName = "", Email = "", Phone = "", Password = "";
            int Permissions = 0,UserID = 0;

            if (UserData.GetUserByUserName(UserName,ref UserID, ref FirstName, ref LastName,
                        ref Email, ref Phone, ref Password, ref Permissions))
                return new clsUser(UserName, UserID,FirstName, LastName, Email, Phone, Password, Permissions);
            else
                return null;
        }
        private bool _AddNewUser()
        {
            this.ID = UserData.AddNewUser(this.UserName, this.FirstName, this.LastName, this.Email, this.Phone, this.Password,
                this.Permissions);
            return this.ID != -1;
        }
        private bool _UpdateUser()
        {
            return UserData.UpdateUser(this.UserName, this.FirstName, this.LastName, this.Email, this.Phone, this.Password,
                this.Permissions);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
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
        public static bool DeleteUser(string UserName)
        {
            return UserData.DeleteUser(UserName);
        }
        public static DataTable GetAllUsers()
        {
            return UserData.GetAllUsers();
        }
        public static bool IsUserExist(string UserName)
        {
            return UserData.IsUserExist(UserName);
        }
        public bool HasPermission(enPermissions Permission)
        {
            if(Permissions == -1 ) return true;
            return (Permissions & (int)Permission) == (int)Permission;
        }
        public static clsUser Login(string UserName, string Password)
        {
            clsUser user = Find(UserName);
            if (user != null && user.Password == Password)
            {
                clsLogins.Registerlog(user.ID,user.Permissions);
                return user;
            }
            return null;
        }
        public static bool CreateDefaultAdminIfNeeded()
        {
            if (UserData.AnyUserExists())
                return false;

            clsUser admin = new clsUser
            {
                UserName = "admin",
                Password = "admin",
                Email = "admin",
                Phone = "admin",
                FirstName = "System",
                LastName = "Administrator",
                Permissions = -1
            };

            return admin.Save();
        }
    }
}
